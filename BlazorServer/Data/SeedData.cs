using BlazorServer.Models;
using Microsoft.EntityFrameworkCore;

namespace BlazorServer.Data;

public static class SeedData
{
    public static async Task InitializeAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ShopDbContext>();

        await db.Database.EnsureCreatedAsync();

        var seedProducts = new[]
        {
            new Product
            {
                Name = "Ноутбук Atlas 14",
                Category = "Электроника",
                Price = 79990,
                Stock = 12,
                Description = "Компактный ноутбук для учебы и работы."
            },
            new Product
            {
                Name = "Беспроводная мышь",
                Category = "Аксессуары",
                Price = 2490,
                Stock = 38,
                Description = "Тихие клавиши, Bluetooth и USB-приемник."
            },
            new Product
            {
                Name = "Рюкзак Urban",
                Category = "Сумки",
                Price = 5490,
                Stock = 20,
                Description = "Отделение для ноутбука до 15 дюймов."
            },
            new Product
            {
                Name = "Смартфон Nova X",
                Category = "Электроника",
                Price = 52990,
                Stock = 16,
                Description = "AMOLED-экран, 256 ГБ памяти и быстрая зарядка."
            },
            new Product
            {
                Name = "Наушники Pulse Pro",
                Category = "Аудио",
                Price = 12990,
                Stock = 24,
                Description = "Активное шумоподавление и до 30 часов работы."
            },
            new Product
            {
                Name = "Клавиатура Mechanic K2",
                Category = "Аксессуары",
                Price = 8990,
                Stock = 18,
                Description = "Механические переключатели и подсветка клавиш."
            },
            new Product
            {
                Name = "Монитор ViewLine 27",
                Category = "Электроника",
                Price = 34990,
                Stock = 9,
                Description = "27 дюймов, QHD, высокая частота обновления."
            },
            new Product
            {
                Name = "Док-станция USB-C",
                Category = "Аксессуары",
                Price = 6990,
                Stock = 27,
                Description = "HDMI, Ethernet, USB и зарядка ноутбука одним кабелем."
            },
            new Product
            {
                Name = "Умные часы FitTime",
                Category = "Гаджеты",
                Price = 15990,
                Stock = 14,
                Description = "Пульс, сон, тренировки и уведомления со смартфона."
            },
            new Product
            {
                Name = "Кресло ErgoSeat",
                Category = "Офис",
                Price = 22990,
                Stock = 8,
                Description = "Регулируемая спинка, подлокотники и поясничная поддержка."
            },
            new Product
            {
                Name = "Внешний SSD 1 ТБ",
                Category = "Накопители",
                Price = 10990,
                Stock = 31,
                Description = "Высокая скорость передачи данных в компактном корпусе."
            },
            new Product
            {
                Name = "Камера StreamCam",
                Category = "Видео",
                Price = 7490,
                Stock = 19,
                Description = "Full HD изображение для звонков и трансляций."
            }
        };

        var existingNames = await db.Products
            .Select(product => product.Name)
            .ToListAsync();

        db.Products.AddRange(seedProducts.Where(product =>
            !existingNames.Contains(product.Name, StringComparer.CurrentCultureIgnoreCase)));

        await db.SaveChangesAsync();
    }
}
