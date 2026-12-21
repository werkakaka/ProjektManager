
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProjektManager.Models;
using ProjektManager.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Rendering;

public class ProjectTasksController : Controller
{
    private readonly ApplicationDbContext _context;

    public ProjectTasksController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: PROJECTTASKS
    public async Task<IActionResult> Index()    
    {
        return View(await _context.ProjectTasks.Include(t => t.Project).ToListAsync());
    }

    // GET: PROJECTTASKS/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var projecttask = await _context.ProjectTasks
            .Include(t => t.Project)
            .Include(t => t.Comments) // komentarze do zadania
            .FirstOrDefaultAsync(m => m.Id == id);
        if (projecttask == null)
        {
            return NotFound();
        }

        return View(projecttask);
    }

    // POST: dodanie komentarza - kazdy zalogowany
    [HttpPost]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddComment([Bind("Content,ProjectTaskId")] Comment comment)
    {
        // autor i data ustawiane w kodzie, nie z formularza
        comment.Author = User.Identity?.Name;
        comment.CreatedAt = DateTime.Now;

        if (ModelState.IsValid)
        {
            _context.Comments.Add(comment);
            await _context.SaveChangesAsync();
        }
        else
        {
            TempData["Blad"] = "Komentarz musi mieć od 2 do 300 znaków";
        }

        // wracamy do szczegolow zadania
        return RedirectToAction(nameof(Details), new { id = comment.ProjectTaskId });
    }

    // GET: PROJECTTASKS/Create

    [Authorize(Roles = "Admin")]
    public IActionResult Create()
    {
        // lista projektow do wyboru
        ViewData["ProjectId"] = new SelectList(_context.Projects, "Id", "Name");
        return View(new ProjectTask());
    }

    // POST: PROJECTTASKS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]

    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create([Bind("Id,Title,Description,Status,Priority,ProjectId")] ProjectTask projecttask)
    {
        if (ModelState.IsValid)
        {
            _context.Add(projecttask);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        ViewData["ProjectId"] = new SelectList(_context.Projects, "Id", "Name", projecttask.ProjectId);
        return View(projecttask);
    }

    // GET: PROJECTTASKS/Edit/5

    [Authorize(Roles = "Admin")]

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var projecttask = await _context.ProjectTasks.FindAsync(id);
        if (projecttask == null)
        {
            return NotFound();
        }
        ViewData["ProjectId"] = new SelectList(_context.Projects, "Id", "Name", projecttask.ProjectId);
        return View(projecttask);
    }

    // POST: PROJECTTASKS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]

    [Authorize(Roles = "Admin")]

    public async Task<IActionResult> Edit(int? id, [Bind("Id,Title,Description,Status,Priority,ProjectId")] ProjectTask projecttask)
    {
        if (id != projecttask.Id)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(projecttask);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ProjectTaskExists(projecttask.Id))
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
        ViewData["ProjectId"] = new SelectList(_context.Projects, "Id", "Name", projecttask.ProjectId);
        return View(projecttask);
    }

    // GET: PROJECTTASKS/Delete/5

    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var projecttask = await _context.ProjectTasks
            .Include(t => t.Project)
            .FirstOrDefaultAsync(m => m.Id == id);
        if (projecttask == null)
        {
            return NotFound();
        }

        return View(projecttask);
    }

    // POST: PROJECTTASKS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]

    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var projecttask = await _context.ProjectTasks.FindAsync(id);
        if (projecttask != null)
        {
            _context.ProjectTasks.Remove(projecttask);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool ProjectTaskExists(int? id)
    {
        return _context.ProjectTasks.Any(e => e.Id == id);
    }
}
