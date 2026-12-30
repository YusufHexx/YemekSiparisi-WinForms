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
        private readonly IUserRepository _users;

        public OrderService(IOrderRepository orders, IRepository<MenuItem> menu, IRepository<Address> addresses, IRepository<Payment> payments, IUserRepository users)
        {
            _orders = orders;
            _menu = menu;
            _addresses = addresses;
            _payments = payments;
            _users = users;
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

            var toplam = siparis.ToplamTutar;
            var odenecek = indirim?.IndirimUygula(toplam) ?? toplam;
            if (indirim != null && odenecek < toplam) siparis.IndirimUygula(indirim.Ad, toplam - odenecek);

            if (!odeme.Ode(odenecek)) throw new OdemeHatasiException("Ödeme alınamadı.");

            await _orders.AddAsync(siparis);
            await _payments.AddAsync(new Payment { Order = siparis, Tutar = odenecek, Tip = odeme.Tip });
            await _orders.SaveChangesAsync();

            sepet.Clear();
            return siparis;
        }

        private async Task<Order> GetOrderAsync(int orderId) => await _orders.GetByIdAsync(orderId) ?? throw new DogrulamaHatasiException("Sipariş bulunamadı.");
        
        private async Task<Order> GetOwnedOrderAsync(int ownerId, int orderId)
        {
            var siparis = await GetOrderAsync(orderId);
            if (siparis.Restaurant.OwnerId != ownerId) throw new UnauthorizedAccessException("Bu sipariş restoranınıza ait değil.");
            return siparis;
        }

        private async Task AssignAsync(Order siparis, int courierId)
        {
            if (siparis.Durum is not (OrderStatus.Alindi or OrderStatus.Hazirlaniyor)) throw new DogrulamaHatasiException("Kurye yalnızca 'Alındı' veya 'Hazırlanıyor' durumundaki siparişe atanabilir.");
            if (await _users.GetByIdAsync(courierId) is not Courier) throw new DogrulamaHatasiException("Geçerli bir kurye seçin.");

            siparis.CourierId = courierId;
            await _orders.SaveChangesAsync();
        }
        
        private async Task ApplyStatusAsync(Order siparis, OrderStatus yeni)
        {
            if (yeni == OrderStatus.Yolda && siparis.CourierId == null) throw new DogrulamaHatasiException("Yola çıkarmadan önce bir kurye atanmalıdır.");

            siparis.ChangeStatus(yeni);
            await _orders.SaveChangesAsync();
        }
        public async Task AssignCourierAsync(int orderId, int courierId) => await AssignAsync(await GetOrderAsync(orderId), courierId);

        public async Task ChangeStatusAsync(int orderId, OrderStatus yeni) => await ApplyStatusAsync(await GetOrderAsync(orderId), yeni);

        public async Task OwnerAssignCourierAsync(int ownerId, int orderId, int courierId) => await AssignAsync(await GetOwnedOrderAsync(ownerId, orderId), courierId);
        public async Task OwnerChangeStatusAsync(int ownerId, int orderId, OrderStatus yeni)
        {
            if (yeni is not (OrderStatus.Hazirlaniyor or OrderStatus.Iptal)) throw new DogrulamaHatasiException("Restoran sahibi siparişi yalnızca 'Hazırlanıyor' veya 'İptal' yapabilir.");
            await ApplyStatusAsync(await GetOwnedOrderAsync(ownerId, orderId), yeni);
        }
        public async Task CourierChangeStatusAsync(int courierId, int orderId, OrderStatus yeni)
        {
            var siparis = await GetOrderAsync(orderId);
            if (siparis.CourierId != courierId) throw new UnauthorizedAccessException("Bu sipariş size atanmamış.");
            if (yeni is not (OrderStatus.Yolda or OrderStatus.TeslimEdildi)) throw new DogrulamaHatasiException("Kurye yalnızca 'Yolda' veya 'Teslim Edildi' işaretleyebilir.");
            await ApplyStatusAsync(siparis, yeni);
        }
        public Task<List<Courier>> GetCouriersAsync() => _users.GetCouriersAsync();
        public Task<List<Order>> GetByCustomerAsync(int customerId) => _orders.GetByCustomerAsync(customerId);
        public Task<List<Order>> GetByRestaurantAsync(int restaurantId) => _orders.GetByRestaurantAsync(restaurantId);
        public Task<List<Order>> GetByOwnerAsync(int ownerId) => _orders.GetByOwnerAsync(ownerId);
        public Task<List<Order>> GetByCourierAsync(int courierId) => _orders.GetByCourierAsync(courierId);
        public Task<List<Order>> GetAllAsync() => _orders.GetAllAsync();
    }
}
