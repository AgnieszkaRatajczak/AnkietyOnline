using AnkietyOnline.Data;
using AnkietyOnline.Models;
using AnkietyOnline.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AnkietyOnline.Controllers
{
    [Authorize]
    public class SurveysController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;
        private readonly SignInManager<IdentityUser> _signInManager;

        public SurveysController(
            ApplicationDbContext context,
            UserManager<IdentityUser> userManager,SignInManager<IdentityUser> signInManager)
        {
            _context = context;
            _userManager = userManager;
            _signInManager = signInManager;
        }

        public async Task<IActionResult> Index()
        {
            await EnsureRespondentRoleAsync();
            var surveys = await _context.Surveys
                .Include(s => s.Options)
                .OrderByDescending(s => s.CreatedAt)
                .ToListAsync();

            return View(surveys);
        }

        [Authorize(Roles = "Ankieter")]
        public IActionResult Create()
        {
            return View(new CreateSurveyViewModels());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Ankieter")]
        public async Task<IActionResult> Create(CreateSurveyViewModels model)
        {
            var optionTexts = model.OptionTexts
                .Where(o => !string.IsNullOrWhiteSpace(o))
                .Select(o => o.Trim())
                .Distinct()
                .ToList();

            if (optionTexts.Count < 2)
            {
                ModelState.AddModelError("", "Ankieta musi mieć co najmniej dwie opcje odpowiedzi.");
            }

            if (!ModelState.IsValid)
            {
                while (model.OptionTexts.Count < 2)
                {
                    model.OptionTexts.Add("");
                }

                return View(model);
            }

            var survey = new Survey
            {
                Title = model.Title.Trim(),
                CreatorId = _userManager.GetUserId(User) ?? "",
                Options = optionTexts.Select(text => new Option
                {
                    Text = text
                }).ToList()
            };

            _context.Surveys.Add(survey);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        [Authorize(Roles = "Respondent")]
        public async Task<IActionResult> Vote(int id)
        {
            var survey = await _context.Surveys
                .Include(s => s.Options)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (survey == null)
            {
                return NotFound();
            }

            var userId = _userManager.GetUserId(User);

            var alreadyVoted = await _context.Votes
                .AnyAsync(v => v.SurveyId == id && v.RespondentId == userId);

            if (alreadyVoted)
            {
                return RedirectToAction(nameof(Results), new { id });
            }

            var model = new VoteViewModel
            {
                SurveyId = survey.Id,
                SurveyTitle = survey.Title,
                Options = survey.Options.Select(o => new OptionItemViewModel
                {
                    Id = o.Id,
                    Text = o.Text
                }).ToList()
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Respondent")]
        public async Task<IActionResult> Vote(VoteViewModel model)
        {
            if (!ModelState.IsValid)
            {
                var survey = await _context.Surveys
                    .Include(s => s.Options)
                    .FirstOrDefaultAsync(s => s.Id == model.SurveyId);

                if (survey == null)
                {
                    return NotFound();
                }

                model.SurveyTitle = survey.Title;
                model.Options = survey.Options.Select(o => new OptionItemViewModel
                {
                    Id = o.Id,
                    Text = o.Text
                }).ToList();

                return View(model);
            }

            var userId = _userManager.GetUserId(User);

            if (userId == null)
            {
                return Unauthorized();
            }

            var option = await _context.Options
                .FirstOrDefaultAsync(o =>
                    o.Id == model.SelectedOptionId &&
                    o.SurveyId == model.SurveyId);

            if (option == null)
            {
                return NotFound();
            }

            var alreadyVoted = await _context.Votes
                .AnyAsync(v => v.SurveyId == model.SurveyId && v.RespondentId == userId);

            if (alreadyVoted)
            {
                return RedirectToAction(nameof(Results), new { id = model.SurveyId });
            }

            var vote = new Vote
            {
                OptionId = option.Id,
                SurveyId = model.SurveyId,
                RespondentId = userId
            };

            _context.Votes.Add(vote);

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
               
            }

            return RedirectToAction(nameof(Results), new { id = model.SurveyId });
        }

        [Authorize(Roles = "Respondent,Ankieter")]
        public async Task<IActionResult> Results(int id)
        {
            var survey = await _context.Surveys
                .Include(s => s.Options)
                .ThenInclude(o => o.Votes)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (survey == null)
            {
                return NotFound();
            }

            var model = new ResultsViewModel
            {
                SurveyId = survey.Id,
                SurveyTitle = survey.Title,
                Options = survey.Options.Select(o => new ResultOptionViewModel
                {
                    Text = o.Text,
                    VoteCount = o.Votes.Count
                }).ToList()
            };

            return View(model);
        }

        [Authorize(Roles = "Ankieter")]
        public async Task<IActionResult> AdminVotes(int id)
        {
            var votes = await _context.Votes
                .Include(v => v.Option)
                .ThenInclude(o => o!.Survey)
                .Where(v => v.SurveyId == id)
                .OrderByDescending(v => v.CreatedAt)
                .ToListAsync();

            return View(votes);
        }
        private async Task EnsureRespondentRoleAsync()
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
            {
                return;
            }

            var isAnkieter = await _userManager.IsInRoleAsync(user, "Ankieter");
            var isRespondent = await _userManager.IsInRoleAsync(user, "Respondent");

            if (!isAnkieter && !isRespondent)
            {
                await _userManager.AddToRoleAsync(user, "Respondent");
                await _signInManager.RefreshSignInAsync(user);
            }
        }
    }
}
