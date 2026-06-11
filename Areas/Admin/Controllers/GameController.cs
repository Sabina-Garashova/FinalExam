using FinalExam.Areas.Admin.ViewModel;
using FinalExam.DAL.Context;
using FinalExam.Model;
using FinalExam.Utilities.Enum;
using FinalExam.Utilities.Extentions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FinalExam.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles ="Admin,Moderator")]
    public class GameController : Controller
    {
        public readonly AppDbContext _context;
        public readonly IWebHostEnvironment _env;

        public GameController(AppDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        public async Task<IActionResult> Index()
        {
            List<Game> games = await _context.games.ToListAsync();
            return View(games);
        }
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(CreateVM createVM)
        {
            if (!ModelState.IsValid)
            {
                return View(createVM);
            }
            if (!createVM.Photo.ValidateType("image/"))
            {
                ModelState.AddModelError("Photo", "Format duzgun deyil");
                return View();
            }
            if (createVM.Photo.ValidateSize(3, FileSize.MB))
            {
                ModelState.AddModelError("Photo", "Olcu Agirdir");
                return View();
            }
            Game game = new Game
            {
                Name = createVM.Name,
                Definiton = createVM.Definiton,
                Price = createVM.Price,
                Image = await createVM.Photo.CreateFile(_env.WebRootPath, "assets", "images"),
                IsDeleted =false,
                CreatedAt= DateTime.Now
            };
            await _context.games.AddAsync(game);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        public async Task<IActionResult> Detail(int? id)
        {
            if (id == null || id < 1) return BadRequest();
            Game game = _context.games.FirstOrDefault(g => g.Id == id);
            if (game == null) return NotFound();
            return View(game);
        }
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null || id < 1) return BadRequest();
            Game game = _context.games.FirstOrDefault(g => g.Id == id);
            if (game == null) return NotFound();
            game.Image.DeleteFile(_env.WebRootPath, "assets", "images");
            _context.games.Remove(game);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));


        }
        public async Task<IActionResult> Update(int? id)
        {
            if (id == null || id < 1) return BadRequest();
            Game game = _context.games.FirstOrDefault(g => g.Id == id);
            if (game == null) return NotFound();
            UpdateVM updateVM = new UpdateVM
            {
                Name = game.Name,
                Price = game.Price,
                Definiton = game.Definiton,
                Image = game.Image

            };
            await _context.SaveChangesAsync();
            return View(updateVM);

        }
        [HttpPost]
        public async Task<IActionResult> Update(int? id, UpdateVM updateVM)
        {
            if (id == null || id < 1) return BadRequest();
            Game game = _context.games.FirstOrDefault(g => g.Id == id);
            if (game == null) return NotFound();
            if (updateVM.Photo != null)
            {
                if (!updateVM.Photo.ValidateType("image/"))
                {
                    ModelState.AddModelError("Photo", "Format duzgun deyil");
                    return View();
                }
                if (updateVM.Photo.ValidateSize(3, FileSize.MB))
                {
                    ModelState.AddModelError("Photo", "Olcu Agirdir");
                    return View();
                }
                updateVM.Image.DeleteFile(_env.WebRootPath, "assets", "images");
                game.Image = await updateVM.Photo.CreateFile(_env.WebRootPath, "assets", "images");


            }
            game.Price = updateVM.Price;
            game.Definiton = updateVM.Definiton;
            game.Name = updateVM.Name;
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));


        }




    }
}
