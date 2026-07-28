
using LensCart.Data;
using LensCart.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

public class SanPhamsController : Controller
{
    private readonly ApplicationDbContext _context;

    public SanPhamsController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: SANPHAMS
    public async Task<IActionResult> Index()    
    {
        return View(await _context.SanPhams.ToListAsync());
    }

    // GET: SANPHAMS/Details/5
    public async Task<IActionResult> Details(int? masanpham)
    {
        if (masanpham == null)
        {
            return NotFound();
        }

        var sanpham = await _context.SanPhams
            .FirstOrDefaultAsync(m => m.maSanPham == masanpham);
        if (sanpham == null)
        {
            return NotFound();
        }

        return View(sanpham);
    }

    // GET: SANPHAMS/Create
    public IActionResult Create()
    {
        ViewData["maThuongHieu"] = new SelectList(_context.ThuongHieus, "maThuongHieu", "tenThuongHieu");
        ViewData["maDanhMuc"] = new SelectList(_context.DanhMucs, "maDanhMuc", "tenDanhMuc");
        return View();
    }


    // POST: SANPHAMS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    //[HttpPost]
    //[ValidateAntiForgeryToken]
    //public async Task<IActionResult> Create([Bind("maSanPham,maThuongHieu,maDanhMuc,tenSanPham,soLuong,gia,moTa,hinhAnh,trangThai")] SanPham sanpham)
    //{
    //    if (ModelState.IsValid)
    //    {
    //        _context.Add(sanpham);
    //        await _context.SaveChangesAsync();
    //        return RedirectToAction(nameof(Index));
    //    }
    //    return View(sanpham);
    //}
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("maSanPham,maThuongHieu,maDanhMuc,tenSanPham,soLuong,gia,moTa,hinhAnh,trangThai")] SanPham sanpham, IFormFile imageFile)
    {
        // Kiểm tra thủ công người dùng đã chọn ảnh chưa
        if (imageFile == null || imageFile.Length == 0)
        {
            ModelState.AddModelError("hinhAnh", "Chọn hình ảnh của sản phẩm. Lưu ý: Chọn hình ảnh đúng định dạng!");
        }
        if (ModelState.IsValid)
        {
            // Upload ảnh nếu có
            if (imageFile != null && imageFile.Length > 0)
            {
                var fileName = Path.GetFileName(imageFile.FileName);
                var filePath = Path.Combine("wwwroot/images", fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await imageFile.CopyToAsync(stream);
                }

                sanpham.hinhAnh = "/images/" + fileName;
            }

            _context.Add(sanpham);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(sanpham);
    }


    // GET: SANPHAMS/Edit/5
    //public async Task<IActionResult> Edit(int? masanpham)
    //{
    //    if (masanpham == null)
    //    {
    //        return NotFound();
    //    }

    //    var sanpham = await _context.SanPhams.FindAsync(masanpham);
    //    if (sanpham == null)
    //    {
    //        return NotFound();
    //    }
    //    return View(sanpham);
    //}

    // POST: SANPHAMS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.

    //[HttpPost]
    //[ValidateAntiForgeryToken]
    //public async Task<IActionResult> Edit(int? masanpham, [Bind("maSanPham,maThuongHieu,maDanhMuc,tenSanPham,soLuong,gia,moTa,hinhAnh,trangThai")] SanPham sanpham)
    //{
    //    if (masanpham != sanpham.maSanPham)
    //    {
    //        return NotFound();
    //    }

    //    if (ModelState.IsValid)
    //    {
    //        try
    //        {
    //            _context.Update(sanpham);
    //            await _context.SaveChangesAsync();
    //        }
    //        catch (DbUpdateConcurrencyException)
    //        {
    //            if (!SanPhamExists(sanpham.maSanPham))
    //            {
    //                return NotFound();
    //            }
    //            else
    //            {
    //                throw;
    //            }
    //        }
    //        return RedirectToAction(nameof(Index));
    //    }
    //    return View(sanpham);
    //}
    // GET: SANPHAMS/Edit/5
    public async Task<IActionResult> Edit(int? masanpham)
    {
        if (masanpham == null)
        {
            return NotFound();
        }

        var sanpham = await _context.SanPhams.FindAsync(masanpham);
        if (sanpham == null)
        {
            return NotFound();
        }

        // Gán SelectList cho Dropdown khi mở form Edit
        ViewData["maThuongHieu"] = new SelectList(_context.ThuongHieus, "maThuongHieu", "tenThuongHieu", sanpham.maThuongHieu);
        ViewData["maDanhMuc"] = new SelectList(_context.DanhMucs, "maDanhMuc", "tenDanhMuc", sanpham.maDanhMuc);
        return View(sanpham);
    }
    // POST: SANPHAMS/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? masanpham, [Bind("maSanPham,maThuongHieu,maDanhMuc,tenSanPham,soLuong,gia,moTa,hinhAnh,trangThai")] SanPham sanpham, IFormFile? imageFile)
    {
        if (masanpham != sanpham.maSanPham)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                // Nếu người dùng chọn ảnh mới -> Lưu ảnh mới
                if (imageFile != null && imageFile.Length > 0)
                {
                    var fileName = Path.GetFileName(imageFile.FileName);
                    var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images", fileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await imageFile.CopyToAsync(stream);
                    }

                    sanpham.hinhAnh = "/images/" + fileName;
                }
                // Nếu không chọn ảnh mới, sanpham.hinhAnh tự động lấy theo giá trị input hidden ở View

                _context.Update(sanpham);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!SanPhamExists(sanpham.maSanPham))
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

        // Load lại Dropdown nếu validate lỗi
        ViewData["maThuongHieu"] = new SelectList(_context.ThuongHieus, "maThuongHieu", "tenThuongHieu", sanpham.maThuongHieu);
        ViewData["maDanhMuc"] = new SelectList(_context.DanhMucs, "maDanhMuc", "tenDanhMuc", sanpham.maDanhMuc);
        return View(sanpham);
    }
    // GET: SANPHAMS/Delete/5
    public async Task<IActionResult> Delete(int? masanpham)
    {
        if (masanpham == null)
        {
            return NotFound();
        }

        var sanpham = await _context.SanPhams
            .FirstOrDefaultAsync(m => m.maSanPham == masanpham);
        if (sanpham == null)
        {
            return NotFound();
        }

        return View(sanpham);
    }

    // POST: SANPHAMS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? masanpham)
    {
        var sanpham = await _context.SanPhams.FindAsync(masanpham);
        if (sanpham != null)
        {
            _context.SanPhams.Remove(sanpham);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool SanPhamExists(int? masanpham)
    {
        return _context.SanPhams.Any(e => e.maSanPham == masanpham);
    }
}
