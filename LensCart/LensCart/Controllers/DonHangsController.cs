
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LensCart.Models;
using LensCart.Data;

public class DonHangsController : Controller
{
    private readonly ApplicationDbContext _context;

    public DonHangsController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: DONHANGS
    public async Task<IActionResult> Index()    
    {
        return View(await _context.DonHangs.ToListAsync());
    }

    // GET: DONHANGS/Details/5
    public async Task<IActionResult> Details(int? madonhang)
    {
        if (madonhang == null)
        {
            return NotFound();
        }

        var donhang = await _context.DonHangs
            .FirstOrDefaultAsync(m => m.maDonHang == madonhang);
        if (donhang == null)
        {
            return NotFound();
        }

        return View(donhang);
    }

    // GET: DONHANGS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: DONHANGS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("maDonHang,maNguoiDung,tongTien,diaChi,soDienThoai,trangThai,ngayDat")] DonHang donhang)
    {
        if (ModelState.IsValid)
        {
            _context.Add(donhang);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(donhang);
    }

    // GET: DONHANGS/Edit/5
    public async Task<IActionResult> Edit(int? madonhang)
    {
        if (madonhang == null)
        {
            return NotFound();
        }

        var donhang = await _context.DonHangs.FindAsync(madonhang);
        if (donhang == null)
        {
            return NotFound();
        }
        return View(donhang);
    }

    // POST: DONHANGS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? madonhang, [Bind("maDonHang,maNguoiDung,tongTien,diaChi,soDienThoai,trangThai,ngayDat")] DonHang donhang)
    {
        if (madonhang != donhang.maDonHang)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(donhang);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!DonHangExists(donhang.maDonHang))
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
        return View(donhang);
    }

    // GET: DONHANGS/Delete/5
    public async Task<IActionResult> Delete(int? madonhang)
    {
        if (madonhang == null)
        {
            return NotFound();
        }

        var donhang = await _context.DonHangs
            .FirstOrDefaultAsync(m => m.maDonHang == madonhang);
        if (donhang == null)
        {
            return NotFound();
        }

        return View(donhang);
    }

    // POST: DONHANGS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? madonhang)
    {
        var donhang = await _context.DonHangs.FindAsync(madonhang);
        if (donhang != null)
        {
            _context.DonHangs.Remove(donhang);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool DonHangExists(int? madonhang)
    {
        return _context.DonHangs.Any(e => e.maDonHang == madonhang);
    }
}
