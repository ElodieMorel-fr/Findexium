using Microsoft.AspNetCore.Identity;
using P7CreateRestApi.Constants;
using P7CreateRestApi.Domain;

namespace P7CreateRestApi.Data
{
    public static class DataSeeder
    {
        public static async Task SeedAsync(RoleManager<IdentityRole<int>> roleManager, UserManager<User> userManager, IConfiguration configuration)
        {
           if (!roleManager.Roles.Any())
           {                
                await roleManager.CreateAsync(new IdentityRole<int> { Name = Roles.Admin});
                await roleManager.CreateAsync(new IdentityRole<int> { Name = Roles.User});
           }

           if(!userManager.Users.Any())
            {
                string? password = configuration["InitialAdminPassword"];               
                User admin = new User() { UserName = "admin",FullName= $"{Roles.Admin} initial" };
                if (string.IsNullOrWhiteSpace(password))
                    throw new InvalidOperationException("Le secret 'InitialAdminPassword' doit être configuré avant le démarrage de l'application");
                
                IdentityResult result =  await userManager.CreateAsync(admin, password);                
                if (!result.Succeeded)
                    throw new InvalidOperationException($"Création de l'utilisateur {admin.UserName} impossible : {string.Join(" ; " ,result.Errors.Select(err => err.Description))}");

                string? error = null;
                try
                {
                    result = await userManager.AddToRoleAsync(admin, Roles.Admin);
                    if (!result.Succeeded)
                        error = string.Join(" ; ", result.Errors.Select(err => err.Description));
                }
                catch (Exception ex)
                {
                    error = ex.Message;
                    
                }               

                if(error is not null)
                {
                    await userManager.DeleteAsync(admin);
                    throw new InvalidOperationException($"Création de l'utilisateur {admin.UserName} annulée : impossible de lui attribuer le rôle {Roles.Admin} ({error})");
                }                    

            }
        }
    }
}