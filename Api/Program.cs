using Microsoft.AspNetCore.Builder;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();


builder.Services.AddScoped<AddTwoNumberService>();
builder.Services.AddScoped<ReverseItService>();
builder.Services.AddScoped<SayHelloService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwagger();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();

internal class SayHelloService
{
    internal string GetGreeting(string userName)
    {
        throw new NotImplementedException();
    }
}

internal class ReverseItService
{
}

internal class AddTwoNumberService
{
    internal string GetNumber(int userNum1, int userNum2)
    {
        throw new NotImplementedException();
    }
}