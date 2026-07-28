
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LensCart.Models;
using LensCart.Data;

public class YeuThichesController : Controller
{
    private readonly ApplicationDbContext _context;

    public YeuThichesController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: YEUTHICHS
    public async Task<IActionResult> Index()    
    {
        return View(await _context.YeuThiches.ToListAsync());
    }

    // GET: YEUTHICHS/Details/5
    public async Task<IActionResult> Details(int? mayeuthich)
    {
        if (mayeuthich == null)
        {
            return NotFound();
        }

        var yeuthich = await _context.YeuThiches
            .FirstOrDefaultAsync(m => m.maYeuThich == mayeuthich);
        if (yeuthich == null)
        {
            return NotFound();
        }

        return View(yeuthich);
    }

    // GET: YEUTHICHS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: YEUTHICHS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("maYeuThich,maSanPham,maNguoiDung,ngayThem")] YeuThich yeuthich)
    {
        if (ModelState.IsValid)
        {
            _context.Add(yeuthich);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(yeuthich);
    }

    // GET: YEUTHICHS/Edit/5
    public async Task<IActionResult> Edit(int? mayeuthich)
    {
        if (mayeuthich == null)
        {
            return NotFound();
        }

        var yeuthich = await _context.YeuThiches.FindAsync(mayeuthich);
        if (yeuthich == null)
        {
            return NotFound();
        }
        return View(yeuthich);
    }

    // POST: YEUTHICHS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? mayeuthich, [Bind("maYeuThich,maSanPham,maNguoiDung,ngayThem")] YeuThich yeuthich)
    {
        if (mayeuthich != yeuthich.maYeuThich)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(yeuthich);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!YeuThichExists(yeuthich.maYeuThich))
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
        return View(yeuthich);
    }

    // GET: YEUTHICHS/Delete/5
    public async Task<IActionResult> Delete(int? mayeuthich)
    {
        if (mayeuthich == null)
        {
            return NotFound();
        }

        var yeuthich = await _context.YeuThiches
            .FirstOrDefaultAsync(m => m.maYeuThich == mayeuthich);
        if (yeuthich == null)
        {
            return NotFound();
        }

        return View(yeuthich);
    }

    // POST: YEUTHICHS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? mayeuthich)
    {
        var yeuthich = await _context.YeuThiches.FindAsync(mayeuthich);
        if (yeuthich != null)
        {
            _context.YeuThiches.Remove(yeuthich);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool YeuThichExists(int? mayeuthich)
    {
        return _context.YeuThiches.Any(e => e.maYeuThich == mayeuthich);
    }
}
