using Microsoft.EntityFrameworkCore;
using YemekSiparis.Domain.Entities;
using YemekSiparis.Domain.Exceptions;
using YemekSiparis.Domain.Interfaces;

namespace YemekSiparis.Business.Services;

public class AddressService
{
    private readonly IAddressRepository _addresses;
    public AddressService(IAddressRepository addresses) => _addresses = addresses;

    public Task<List<Address>> GetByCustomerAsync(int customerId) => _addresses.GetByCustomerAsync(customerId);

    private static void Dogrula(string baslik, string acikAdres)
    {
        if (string.IsNullOrWhiteSpace(baslik)) throw new DogrulamaHatasiException("Adres başlığı boş olamaz.");
        if (string.IsNullOrWhiteSpace(acikAdres) || acikAdres.Trim().Length < 10) throw new DogrulamaHatasiException("Açık adres en az 10 karakter olmalıdır.");
    }

    private async Task<Address> GetOwnedAsync(int customerId, int addressId)
    {
        var adres = await _addresses.GetByIdAsync(addressId);
        if (adres == null || adres.CustomerId != customerId)
            throw new DogrulamaHatasiException("Adres bulunamadı.");
        return adres;
    }

    public async Task<Address> AddAsync(int customerId, string baslik, string acikAdres)
    {
        Dogrula(baslik, acikAdres);
        var adres = new Address { CustomerId = customerId, Baslik = baslik.Trim(), AcikAdres = acikAdres.Trim() };
        await _addresses.AddAsync(adres);
        await _addresses.SaveChangesAsync();
        return adres;
    }

    public async Task UpdateAsync(int customerId, int addressId, string baslik, string acikAdres)
    {
        var adres = await GetOwnedAsync(customerId, addressId);
        Dogrula(baslik, acikAdres);
        adres.Baslik = baslik.Trim();
        adres.AcikAdres = acikAdres.Trim();
        await _addresses.SaveChangesAsync();
    }

    public async Task DeleteAsync(int customerId, int addressId)
    {
        var adres = await GetOwnedAsync(customerId, addressId);
        try
        {
            _addresses.Delete(adres);
            await _addresses.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            throw new DogrulamaHatasiException("Bu adres geçmiş siparişlerde kullanıldığı için silinemez.");
        }
    }
}