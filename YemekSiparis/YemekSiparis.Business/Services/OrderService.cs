using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using YemekSiparis.Domain.Entities;
using YemekSiparis.Domain.Enums;
using YemekSiparis.Domain.Exceptions;
using YemekSiparis.Domain.Interfaces;

namespace YemekSiparis.Business.Services
{
    public class OrderService
    {
        private readonly IOrderRepository _orders;
        private readonly IRepository<MenuItem> _menu;
        private readonly IRepository<Address> _addresses;
        private readonly IRepository<Payment> _payments;

        public OrderService(IOrderRepository orders, IRepository<MenuItem> menu, IRepository<Address> addresses, IRepository<Payment> payments)
        {
            _orders = orders;
            _menu = menu;
            _addresses = addresses;
            _payments = payments;
        }

        public async Task<Order> SiparisVerAsync(int customerId, int addressId, CartService sepet, IPaymentMethod odeme, IDiscountStrategy? indirim = null)
        {
            if (sepet.IsEmpty) throw new DogrulamaHatasiException("Sepet boş.");

            var adres = await _addresses.GetByIdAsync(addressId);
            if (adres == null || adres.CustomerId != customerId) throw new DogrulamaHatasiException("Geçerli bir teslimat adresi seçin.");

            var siparis = new Order { CustomerId = customerId, RestaurantId = sepet.RestaurantId!.Value, AddressId = addressId };

            foreach (var (urun, adet) in sepet.Items)
            {
                var guncel = await _menu.GetByIdAsync(urun.Id) ?? throw new DogrulamaHatasiException($"'{urun.Ad}' artık menüde yok.");
                siparis.AddItem(guncel, adet);
            }
                var odenecek = indirim?.IndirimUygula(siparis.ToplamTutar) ?? siparis.ToplamTutar;
                if (!odeme.Ode(odenecek)) throw new OdemeHatasiException("Ödeme alınamadı.");

                await _orders.AddAsync(siparis);
                await _payments.AddAsync(new Payment { Order = siparis, Tutar = odenecek, Tip = odeme.Tip });
                await _orders.SaveChangesAsync();

            sepet.Clear();
            return siparis;
        }

        public async Task AssignCourierAsync(int orderId, int courierId)
        {
            var siparis = await _orders.GetByIdAsync(orderId) ?? throw new DogrulamaHatasiException("Sipariş bulunamadı.");
            siparis.CourierId = courierId;
            await _orders.SaveChangesAsync();
        }

        public async Task ChangeStatusAsync(int orderId, OrderStatus yeni)
        {
            var siparis = await _orders.GetByIdAsync(orderId) ?? throw new DogrulamaHatasiException("Sipariş bulunamadı.");

            if (yeni == OrderStatus.Yolda && siparis.CourierId == null) throw new DogrulamaHatasiException("Yola çıkarmadan önce bir kurye atanmalıdır.");

            siparis.ChangeStatus(yeni);
            await _orders.SaveChangesAsync();
        }

        public Task<List<Order>> GetByCustomerAsync(int customerId) => _orders.GetByCustomerAsync(customerId);
        public Task<List<Order>> GetByRestaurantAsync(int restaurantId) => _orders.GetByRestaurantAsync(restaurantId);
        public Task<List<Order>> GetAllAsync() => _orders.GetAllAsync();
    }
}
