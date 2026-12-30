using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using YemekSiparis.Business.AI;
using YemekSiparis.Business.Services;
using YemekSiparis.Data;
using YemekSiparis.Data.Repositories;
using YemekSiparis.Data.Storage;
using YemekSiparis.Domain.Entities;
using YemekSiparis.Domain.Interfaces;

namespace YemekSiparis.Business
{
    public static class ServiceFactory
    {
        public static AuthService CreateAuthService()
        {
            var db = AppDbContextFactory.Create();
            return new AuthService(new UserRepository(db));
        }

        public static OrderService CreateOrderService()
        {
            var db = AppDbContextFactory.Create();
            return new OrderService(new OrderRepository(db), new Repository<MenuItem>(db), new Repository<Address>(db), new Repository<Payment>(db),new UserRepository(db));
        }

        public static CatalogService CreateCatalogService()
        {
            var db = AppDbContextFactory.Create();
            return new CatalogService(new Repository<Restaurant>(db), new MenuItemRepository(db));
        }

        public static AddressService CreateAddressService()
        {
            var db = AppDbContextFactory.Create();
            return new AddressService(new AddressRepository(db));
        }

        public static MenuManagementService CreateMenuManagementService()
        {
            var db = AppDbContextFactory.Create();
            return new MenuManagementService(
                new MenuItemRepository(db),
                new Repository<Restaurant>(db),
                new Repository<Category>(db),
                Images);
        }

        public static AdminService CreateAdminService()
        {
            var db = AppDbContextFactory.Create();
            return new AdminService(new OrderRepository(db), new UserRepository(db), new Repository<Restaurant>(db));
        }

        public static AiSearchService CreateAiSearchService(string? apiKey, string model)
        {
            var db = AppDbContextFactory.Create();
            IQueryInterpreter yedek = new KeywordQueryInterpreter();
            IQueryInterpreter birincil = string.IsNullOrWhiteSpace(apiKey) ? yedek : new GeminiQueryInterpreter(new GeminiClient(apiKey, model));
            return new AiSearchService(birincil, yedek, new MenuItemRepository(db), new Repository<Category>(db));
        }

        public static ReviewService CreateReviewService(string? apiKey = null, string? model = null)
        {
            var db = AppDbContextFactory.Create();
            IReviewSummarizer? ozetleyici = string.IsNullOrWhiteSpace(apiKey) ? null : new GeminiReviewSummarizer(new GeminiClient(apiKey, model ?? "gemini-3.5-flash-lite"));
            return new ReviewService(new ReviewRepository(db), new OrderRepository(db), new Repository<Restaurant>(db), ozetleyici);
        }

        public static IImageStorage Images { get; } = new ImageStorage();

        public static CampaignService CreateCampaignService()
        {
            var db = AppDbContextFactory.Create();
            return new CampaignService(new Repository<Campaign>(db));
        }
    }
}
