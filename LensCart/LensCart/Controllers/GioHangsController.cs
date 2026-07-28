
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LensCart.Models;
using LensCart.Data;

public class GioHangsController : Controller
{
    private readonly ApplicationDbContext _context;

    public GioHangsController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: GIOHANGS
    public async Task<IActionResult> Index()    
    {
        return View(await _context.GioHangs.ToListAsync());
    }

    // GET: GIOHANGS/Details/5
    public async Task<IActionResult> Details(int? magiohang)
    {
        if (magiohang == null)
        {
            return NotFound();
        }

        var giohang = await _context.GioHangs
            .FirstOrDefaultAsync(m => m.maGioHang == magiohang);
        if (giohang == null)
        {
            return NotFound();
        }

        return View(giohang);
    }

    // GET: GIOHANGS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: GIOHANGS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("maGioHang,maNguoiDung,ngayTao")] GioHang giohang)
    {
        if (ModelState.IsValid)
        {
            _context.Add(giohang);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(giohang);
    }

    // GET: GIOHANGS/Edit/5
    public async Task<IActionResult> Edit(int? magiohang)
    {
        if (magiohang == null)
        {
            return NotFound();
        }

        var giohang = await _context.GioHangs.FindAsync(magiohang);
        if (giohang == null)
        {
            return NotFound();
        }
        return View(giohang);
    }

    // POST: GIOHANGS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? magiohang, [Bind("maGioHang,maNguoiDung,ngayTao")] GioHang giohang)
    {
        if (magiohang != giohang.maGioHang)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(giohang);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!GioHangExists(giohang.maGioHang))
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
        return View(giohang);
    }

    // GET: GIOHANGS/Delete/5
    public async Task<IActionResult> Delete(int? magiohang)
    {
        if (magiohang == null)
        {
            return NotFound();
        }

        var giohang = await _context.GioHangs
            .FirstOrDefaultAsync(m => m.maGioHang == magiohang);
        if (giohang == null)
        {
            return NotFound();
        }

        return View(giohang);
    }

    // POST: GIOHANGS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? magiohang)
    {
        var giohang = await _context.GioHangs.FindAsync(magiohang);
        if (giohang != null)
        {
            _context.GioHangs.Remove(giohang);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool GioHangExists(int? magiohang)
    {
        return _context.GioHangs.Any(e => e.maGioHang == magiohang);
    }
}
