using Microsoft.AspNetCore.Cors.Infrastructure;
using Microsoft.Extensions.Azure;

namespace CLDV_Activity1._2_
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();

           

            var azureStorageConnectionString = builder.Configuration.GetValue<string>("AzureStorage:ConnectionString");

            // initialize the azure table and Queue clients using the connetion string
            builder.Services.AddAzureClients(clientBuilder =>
            {
                // https://learn.microsoft.com/en-us/dotnet/api/overview/azure/storage.queues-readme?utm
                
                clientBuilder.AddTableServiceClient(azureStorageConnectionString);
                clientBuilder.AddQueueServiceClient(azureStorageConnectionString);
              
            });

     
            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseRouting();

            app.UseAuthorization();

            app.MapStaticAssets();
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}")
                .WithStaticAssets();

            app.Run();
        }
    }
}
