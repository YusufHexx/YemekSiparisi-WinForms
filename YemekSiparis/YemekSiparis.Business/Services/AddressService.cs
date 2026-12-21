using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using YemekSiparis.Domain.Entities;
using YemekSiparis.Domain.Exceptions;
using YemekSiparis.Domain.Interfaces;

namespace YemekSiparis.Business.Services
{
    public class AddressService
    {
        private readonly IAddressRepository _addresses;
        public AddressService(IAddressRepository addresses) => _addresses = addresses;

        public Task<List<Address>> GetByCustomerAsync(int customerId) => _addresses.GetByCustomerAsync(customerId);

        public async Task<Address> AddAsync(int customerId, string baslik, string acikAdres)
        {
            if (string.IsNullOrWhiteSpace(baslik)) throw new DogrulamaHatasiException("Adres başlığı boş olamaz.");
            if (string.IsNullOrWhiteSpace(acikAdres) || acikAdres.Trim().Length < 10) throw new DogrulamaHatasiException("Açık adres en az 10 karakter olmalıdır.");
            
            var adres = new Address { CustomerId = customerId, Baslik = baslik.Trim(), AcikAdres = acikAdres.Trim() };
            await _addresses.AddAsync(adres);
            await _addresses.SaveChangesAsync();
            return adres;
        } 
    }
}
