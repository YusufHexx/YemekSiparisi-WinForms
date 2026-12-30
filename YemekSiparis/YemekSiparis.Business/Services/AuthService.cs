using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;
using YemekSiparis.Data.Security;
using YemekSiparis.Domain.Entities;
using YemekSiparis.Domain.Exceptions;
using YemekSiparis.Domain.Interfaces;

namespace YemekSiparis.Business.Services
{
    public class AuthService
    {
        private readonly IUserRepository _users;

        public AuthService(IUserRepository users) => _users = users;

        public async Task<User> LoginAsync(string email, string parola)
        {
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(parola)) throw new DogrulamaHatasiException("E-posta ve parola boş olamaz.");

            var user = await _users.GetByEmailAsync(email);
            if (user == null || !PasswordHasher.Verify(parola, user.ParolaHash)) throw new UnauthorizedAccessException("E-posta veya parola hatalı");

            return user;
        }

        public async Task<Customer> RegisterCustomerAsync(string ad, string email, string parola)
        {
            if (string.IsNullOrWhiteSpace(ad)) throw new DogrulamaHatasiException("Ad boş olamaz.");
            if (!MailAddress.TryCreate(email, out _)) throw new DogrulamaHatasiException("Geçerli bir e-posta adresi girin.");
            if (parola is null || parola.Length < 6) throw new DogrulamaHatasiException("Parola en az 6 karakter olmalıdır.");

            email = email.Trim().ToLowerInvariant();
            if (await _users.GetByEmailAsync(email) != null) throw new DogrulamaHatasiException("Bu e-posta ile kayıtlı bir kullanıcı var.");

            var musteri = new Customer { Ad = ad, Email = email , ParolaHash = PasswordHasher.Hash(parola)};
            await _users.AddAsync(musteri);
            await _users.SaveChangesAsync();
            return musteri;
        }

        public async Task<User> UpdateProfileAsync(int userId, string ad, string email, string? mevcutParola)
        {
            var user = await _users.GetByIdAsync(userId)
                ?? throw new DogrulamaHatasiException("Kullanıcı bulunamadı.");
            if (string.IsNullOrWhiteSpace(ad))
                throw new DogrulamaHatasiException("Ad boş olamaz.");
            if (!MailAddress.TryCreate(email, out _))
                throw new DogrulamaHatasiException("Geçerli bir e-posta adresi girin.");

            var yeniEmail = email.Trim().ToLowerInvariant();
            if (yeniEmail != user.Email)
            {
                if (string.IsNullOrEmpty(mevcutParola) || !PasswordHasher.Verify(mevcutParola, user.ParolaHash)) throw new DogrulamaHatasiException("E-posta adresini değiştirmek için mevcut parolanızı doğru girin.");
                var baska = await _users.GetByEmailAsync(yeniEmail);
                if (baska != null && baska.Id != userId) throw new DogrulamaHatasiException("Bu e-posta adresi başka bir kullanıcıya ait.");
                user.Email = yeniEmail;
            }

            user.Ad = ad;
            await _users.SaveChangesAsync();
            return user;
        }

        public async Task ChangePasswordAsync(int userId, string? mevcut, string? yeni)
        {
            var user = await _users.GetByIdAsync(userId) ?? throw new DogrulamaHatasiException("Kullanıcı bulunamadı.");
            if (string.IsNullOrEmpty(mevcut) || !PasswordHasher.Verify(mevcut, user.ParolaHash)) throw new DogrulamaHatasiException("Mevcut parola hatalı.");
            if (yeni is null || yeni.Length < 6) throw new DogrulamaHatasiException("Yeni parola en az 6 karakter olmalıdır.");
            if (yeni == mevcut) throw new DogrulamaHatasiException("Yeni parola mevcut parolayla aynı olamaz.");

            user.ParolaHash = PasswordHasher.Hash(yeni);
            await _users.SaveChangesAsync();
        }
    }
}
