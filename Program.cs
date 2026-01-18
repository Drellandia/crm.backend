using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;



// код WebApplication
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
        policy.AllowAnyOrigin()   // разрешаем любой источник
              .AllowAnyHeader()   // разрешаем любые заголовки
              .AllowAnyMethod()); // разрешаем любые методы (GET, POST, PUT, DELETE)
});
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite("Data Source=crm.db"));

    
var app = builder.Build();

app.UseCors();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.MapGet("/", () => "СРМ АРИ РАБОТАЕТ");

app.MapGet("/info", () => new
{
    Name = "CRM",
    Version = "0.1",
    Status = "Development"
});


app.MapGet("/customers", async (AppDbContext db) =>
{
    return await db.Customers.ToListAsync();
});

app.MapGet("/customers/{id}", async (int id, AppDbContext db) =>
{
    var customer = await db.Customers.FindAsync(id);
    return customer is null ? Results.NotFound() : Results.Ok(customer);
});

app.MapPost("/customers", async (Customer newCustomer, AppDbContext db) =>
{
    db.Customers.Add(newCustomer);       // добавляем нового клиента в контекст базы
    await db.SaveChangesAsync();         // сохраняем изменения в SQLite
    return Results.Created($"/customers/{newCustomer.Id}", newCustomer); // возвращаем ответ 201 Created
});

app.MapPut("/customers/{id}", async (int id, Customer updatedCustomer, AppDbContext db) =>
{
    var customer = await db.Customers.FindAsync(id); // ищем клиента по Id
    if (customer == null) return Results.NotFound(); // если не нашли, возвращаем 404

    // обновляем свойства
    customer.Name = updatedCustomer.Name;
    customer.Email = updatedCustomer.Email;
    customer.NetWorth = updatedCustomer.NetWorth;

    await db.SaveChangesAsync(); // сохраняем изменения
    return Results.Ok(customer); // возвращаем обновленного клиента
});

app.MapDelete("/customers/{id}", async (int id, AppDbContext db) =>
{
    var customer = await db.Customers.FindAsync(id); // ищем клиента по Id
    if (customer == null) return Results.NotFound(); // если не найден, возвращаем 404

    db.Customers.Remove(customer);     // удаляем клиента из базы
    await db.SaveChangesAsync();       // сохраняем изменения
    return Results.Ok();               // возвращаем 200 OK
});

app.Run();
