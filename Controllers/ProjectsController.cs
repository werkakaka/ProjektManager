
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProjektManager.Models;
using ProjektManager.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Rendering;

public class ProjectsController : Controller
{
    private readonly ApplicationDbContext _context;

    public ProjectsController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: PROJECTS
    public async Task<IActionResult> Index()    
    {
        return View(await _context.Projects.Include(p => p.Category).ToListAsync());
    }

    // GET: PROJECTS/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var project = await _context.Projects
            .Include(p => p.Category)
            .Include(p => p.Tasks) // zadania tego projektu
            .FirstOrDefaultAsync(m => m.Id == id);
        if (project == null)
        {
            return NotFound();
        }

        return View(project);
    }

    // GET: PROJECTS/Create - tylko admin
    [Authorize(Roles = "Admin")]
    public IActionResult Create()
    {
        // lista kategorii do wyboru
        ViewData["CategoryId"] = new SelectList(_context.Categories, "Id", "Name");
        return View(new Project());
    }

    // POST: PROJECTS/Create - tylko admin
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create([Bind("Id,Name,Description,StartDate,Deadline,CategoryId")] Project project)
    {
        if (ModelState.IsValid)
        {
            _context.Add(project);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        // jak sa bledy to trzeba jeszcze raz dac liste kategorii
        ViewData["CategoryId"] = new SelectList(_context.Categories, "Id", "Name", project.CategoryId);
        return View(project);
    }

    // GET: PROJECTS/Edit/5 - tylko admin
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var project = await _context.Projects.FindAsync(id);
        if (project == null)
        {
            return NotFound();
        }
        // lista kategorii, zaznaczona ta ktora ma projekt
        ViewData["CategoryId"] = new SelectList(_context.Categories, "Id", "Name", project.CategoryId);
        return View(project);
    }

    // POST: PROJECTS/Edit/5 - tylko admin
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Edit(int? id, [Bind("Id,Name,Description,StartDate,Deadline,CategoryId")] Project project)
    {
        if (id != project.Id)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(project);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ProjectExists(project.Id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }
            return RedirectToAction(nameof(Index));
        }
        // przy bledach znowu lista kategorii
        ViewData["CategoryId"] = new SelectList(_context.Categories, "Id", "Name", project.CategoryId);
        return View(project);
    }

    // GET: PROJECTS/Delete/5
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var project = await _context.Projects
            .Include(p => p.Category)
            .FirstOrDefaultAsync(m => m.Id == id);
        if (project == null)
        {
            return NotFound();
        }

        return View(project);
    }

    // POST: PROJECTS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var project = await _context.Projects.FindAsync(id);
        if (project != null)
        {
            _context.Projects.Remove(project);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool ProjectExists(int? id)
    {
        return _context.Projects.Any(e => e.Id == id);
    }
}
