
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LensCart.Models;
using LensCart.Data;

public class DanhGiasController : Controller
{
    private readonly ApplicationDbContext _context;

    public DanhGiasController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: DANHGIAS
    public async Task<IActionResult> Index()    
    {
        return View(await _context.DanhGias.ToListAsync());
    }

    // GET: DANHGIAS/Details/5
    public async Task<IActionResult> Details(int? madanhgia)
    {
        if (madanhgia == null)
        {
            return NotFound();
        }

        var danhgia = await _context.DanhGias
            .FirstOrDefaultAsync(m => m.maDanhGia == madanhgia);
        if (danhgia == null)
        {
            return NotFound();
        }

        return View(danhgia);
    }

    // GET: DANHGIAS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: DANHGIAS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("maDanhGia,maSanPham,maNguoiDung,soSao,noiDung,ngayDanhGia")] DanhGia danhgia)
    {
        if (ModelState.IsValid)
        {
            _context.Add(danhgia);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(danhgia);
    }

    // GET: DANHGIAS/Edit/5
    public async Task<IActionResult> Edit(int? madanhgia)
    {
        if (madanhgia == null)
        {
            return NotFound();
        }

        var danhgia = await _context.DanhGias.FindAsync(madanhgia);
        if (danhgia == null)
        {
            return NotFound();
        }
        return View(danhgia);
    }

    // POST: DANHGIAS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? madanhgia, [Bind("maDanhGia,maSanPham,maNguoiDung,soSao,noiDung,ngayDanhGia")] DanhGia danhgia)
    {
        if (madanhgia != danhgia.maDanhGia)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(danhgia);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!DanhGiaExists(danhgia.maDanhGia))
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
        return View(danhgia);
    }

    // GET: DANHGIAS/Delete/5
    public async Task<IActionResult> Delete(int? madanhgia)
    {
        if (madanhgia == null)
        {
            return NotFound();
        }

        var danhgia = await _context.DanhGias
            .FirstOrDefaultAsync(m => m.maDanhGia == madanhgia);
        if (danhgia == null)
        {
            return NotFound();
        }

        return View(danhgia);
    }

    // POST: DANHGIAS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? madanhgia)
    {
        var danhgia = await _context.DanhGias.FindAsync(madanhgia);
        if (danhgia != null)
        {
            _context.DanhGias.Remove(danhgia);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool DanhGiaExists(int? madanhgia)
    {
        return _context.DanhGias.Any(e => e.maDanhGia == madanhgia);
    }
}
