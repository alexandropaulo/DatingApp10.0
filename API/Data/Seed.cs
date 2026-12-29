using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using API.DTOs;
using API.Entities;
using Microsoft.EntityFrameworkCore;

namespace API.Data
{
    public class Seed
    {
        public static async Task SeedUsers(AppDbContext context)
        {
            //Testa se há dados na tabela, se tiver sai sem executar
            if(await context.Users.AnyAsync()) return;
            //Lê o arquivo de inicialização de dados como um texto
            var memberData = await File.ReadAllTextAsync("Data/UserSeedData.json");
            //Formata o json pegando os campos e seus dados
            //SeedUserDto criada pois a classe Members não tem o email
            var members = JsonSerializer.Deserialize<List<SeedUserDto>>(memberData);
            if (members == null)
            {
                Console.WriteLine("No members in seed data");
                return;
            }

            
            foreach (var member in members)
            {
                //criando a senha
                using var hmac = new HMACSHA512();
                var user = new AppUser
                {
                    Id = member.Id,
                    Email = member.Email,
                    DisplayName = member.DisplayName,
                    ImageUrl = member.ImageUrl,
                    PasswordHash = hmac.ComputeHash(Encoding.UTF8.GetBytes("Pa$$w0rd")),
                    PasswordSalt = hmac.Key,
                    Member = new Member
                    {
                        Id = member.Id,
                        DisplayName = member.DisplayName,
                        Description = member.Description,
                        DateOfBirth = member.DateOfBirth,
                        ImageUrl = member.ImageUrl,
                        Gender = member.Gender,
                        City = member.City,
                        Country = member.Country,
                        LastActive = member.LastActive,
                        Created = member.Created
                    }
                };
                user.Member.Photos.Add(new Photo
                {
                    Url = member.ImageUrl!,
                    MemberId = member.Id
                });

                context.Users.Add(user);

            }

            await context.SaveChangesAsync();
        }
    }
}