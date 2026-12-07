using Microsoft.AspNetCore.Identity;
using P7CreateRestApi.Constants;
using P7CreateRestApi.Domain;
using System.Data;

namespace P7CreateRestApi.Data
{
    public static class DataSeeder
    {
        public static async Task SeedAsync(RoleManager<IdentityRole<int>> roleManager, UserManager<User> userManager, string initialAdminPassword, ILogger logger)
        {
           if (!roleManager.Roles.Any())
           {                
                await roleManager.CreateAsync(new IdentityRole<int> { Name = Roles.Admin});
                logger.LogInformation("Création du rôle '{Role}'", Roles.Admin);
                await roleManager.CreateAsync(new IdentityRole<int> { Name = Roles.User});
                logger.LogInformation("Création du rôle '{Role}'", Roles.User);
            }

            string? error = null;            
            if (!userManager.Users.Any())
            {                
                User admin = new User() { UserName = "admin",FullName= $"{Roles.Admin} initial" };                
                if (string.IsNullOrWhiteSpace(initialAdminPassword))
                {
                    error = "Le secret 'InitialAdminPassword' doit être configuré avant le démarrage de l'application";
                    logger.LogError("Echec de la création du User '{UserName}' : {Error}", admin.UserName, error);
                    throw new InvalidOperationException(error);
                }

                IdentityResult result =  await userManager.CreateAsync(admin, initialAdminPassword);                                
                if (!result.Succeeded)
                {
                    error = $"{string.Join(" ; ", result.Errors.Select(err => err.Description))}";
                    logger.LogError("Echec de la création du User '{UserName}' : {Error}", admin.UserName, error);
                    throw new InvalidOperationException($"Création de l'utilisateur '{admin.UserName}' impossible : {error}");
                }
               
                try
                {
                    result = await userManager.AddToRoleAsync(admin, Roles.Admin);
                    if (!result.Succeeded)                    
                    {
                        error = string.Join(" ; ", result.Errors.Select(err => err.Description));
                        if(string.IsNullOrWhiteSpace(error))
                            error = $"impossible de lui attribuer le rôle { Roles.Admin}";                                              
                        throw new InvalidOperationException($"Création de l'utilisateur '{admin.UserName}' impossible : {error}");
                    }
                    logger.LogInformation("Création du User '{UserName}'", admin.UserName);

                }
                catch (Exception ex)
                {
                    logger.LogError(ex, "Echec de la création du User '{UserName}' : {Error}", admin.UserName, ex.Message);
                    await userManager.DeleteAsync(admin);
                    throw new InvalidOperationException($"Création de l'utilisateur '{admin.UserName}' annulée : impossible de lui attribuer le rôle {Roles.Admin} ({error})");
                }                
            }
        }
    }
}