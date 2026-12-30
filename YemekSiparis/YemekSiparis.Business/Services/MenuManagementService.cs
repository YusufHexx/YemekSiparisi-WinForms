using Microsoft.EntityFrameworkCore;
using YemekSiparis.Domain.Entities;
using YemekSiparis.Domain.Exceptions;
using YemekSiparis.Domain.Interfaces;

namespace YemekSiparis.Business.Services;

public class MenuManagementService
{
    private readonly IMenuItemRepository _menu;
    private readonly IRepository<Restaurant> _restaurants;
    private readonly IRepository<Category> _categories;
    private readonly IImageStorage _images;

    public MenuManagementService(IMenuItemRepository menu, IRepository<Restaurant> restaurants, IRepository<Category> categories, IImageStorage images)
    {
        _menu = menu;
        _restaurants = restaurants;
        _categories = categories;
        _images = images;
    }

    public Task<List<MenuItem>> GetByOwnerAsync(int ownerId) => _menu.GetByOwnerAsync(ownerId);
    public Task<List<Category>> GetCategoriesAsync() => _categories.GetAllAsync();

    public async Task<List<Restaurant>> GetOwnerRestaurantsAsync(int ownerId) => (await _restaurants.GetAllAsync()).Where(r => r.OwnerId == ownerId).ToList();

    private static void Dogrula(string ad, decimal fiyat)
    {
        if (string.IsNullOrWhiteSpace(ad)) throw new DogrulamaHatasiException("Ürün adı boş olamaz.");
        if (fiyat <= 0) throw new DogrulamaHatasiException("Fiyat 0'dan büyük olmalıdır.");
    }

    private async Task<Restaurant> SahipRestoraniAsync(int ownerId, int restaurantId)
    {
        var restoran = await _restaurants.GetByIdAsync(restaurantId);
        if (restoran == null || restoran.OwnerId != ownerId) throw new UnauthorizedAccessException("Bu restoran üzerinde yetkiniz yok.");
        return restoran;
    }

    public async Task<MenuItem> AddAsync(int ownerId, int restaurantId, int categoryId, string ad, decimal fiyat, string? aciklama, bool stokta, string? resimKaynak = null)
    {
        await SahipRestoraniAsync(ownerId, restaurantId);
        Dogrula(ad, fiyat);
        if (await _categories.GetByIdAsync(categoryId) == null)
            throw new DogrulamaHatasiException("Geçerli bir kategori seçin.");

        string? resim = resimKaynak == null ? null : _images.Kaydet(resimKaynak);
        try
        {
            var urun = new MenuItem
            {
                RestaurantId = restaurantId,
                CategoryId = categoryId,
                Ad = ad.Trim(),
                Fiyat = fiyat,
                Aciklama = aciklama?.Trim(),
                Stokta = stokta,
                ResimDosyasi = resim
            };
            await _menu.AddAsync(urun);
            await _menu.SaveChangesAsync();
            return urun;
        }
        catch
        {
            _images.Sil(resim); 
            throw;
        }
    }

    public async Task UpdateAsync(int ownerId, int menuItemId, int categoryId,
        string ad, decimal fiyat, string? aciklama, bool stokta,
        string? yeniResimKaynak = null, bool resmiKaldir = false)
    {
        var urun = await _menu.GetByIdAsync(menuItemId) ?? throw new DogrulamaHatasiException("Ürün bulunamadı.");
        await SahipRestoraniAsync(ownerId, urun.RestaurantId);
        Dogrula(ad, fiyat);
        if (await _categories.GetByIdAsync(categoryId) == null) throw new DogrulamaHatasiException("Geçerli bir kategori seçin.");

        var eskiResim = urun.ResimDosyasi;
        string? yeniResim = yeniResimKaynak == null ? null : _images.Kaydet(yeniResimKaynak);
        try
        {
            urun.CategoryId = categoryId;
            urun.Ad = ad.Trim();
            urun.Fiyat = fiyat;
            urun.Aciklama = aciklama?.Trim();
            urun.Stokta = stokta;
            if (yeniResim != null) urun.ResimDosyasi = yeniResim;
            else if (resmiKaldir) urun.ResimDosyasi = null;
            await _menu.SaveChangesAsync();
        }
        catch
        {
            _images.Sil(yeniResim);
            throw;
        }

        if (urun.ResimDosyasi != eskiResim)
            _images.Sil(eskiResim);  
    }

    public async Task DeleteAsync(int ownerId, int menuItemId)
    {
        var urun = await _menu.GetByIdAsync(menuItemId) ?? throw new DogrulamaHatasiException("Ürün bulunamadı.");
        await SahipRestoraniAsync(ownerId, urun.RestaurantId);
        var resim = urun.ResimDosyasi;

        try
        {
            _menu.Delete(urun);
            await _menu.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            throw new DogrulamaHatasiException( "Bu ürün geçmiş siparişlerde kullanıldığı için silinemez. Bunun yerine 'Stokta' işaretini kaldırın.");
        }
        _images.Sil(resim);
    }
}