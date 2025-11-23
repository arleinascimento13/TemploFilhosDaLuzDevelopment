using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using TemploFilhosDaLuzDevelopment.Application.Interfaces;
using TemploFilhosDaLuzDevelopment.Application.Profiles;
using TemploFilhosDaLuzDevelopment.Application.UseCases;
using TemploFilhosDaLuzDevelopment.Core.Interfaces;
using TemploFilhosDaLuzDevelopment.Core.UseCases;
using TemploFilhosDaLuzDevelopment.Infrastructure;
using TemploFilhosDaLuzDevelopment.Infrastructure.Interfaces;
using TemploFilhosDaLuzDevelopment.Infrastructure.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddDbContext<AppDbContext>
    (options => options.UseInMemoryDatabase("Db"));
builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// AutoMapper
builder.Services.AddAutoMapper(cfg =>
{
    cfg.AddProfile<MovimentacaoProfile>();
});

// Repositórios
builder.Services.AddScoped<IMovimentacaoRepository, MovimentacaoRepository>();
builder.Services.AddScoped<IClassificacaoRepository, ClassificacaoRepository>();

// UseCases (Aplicação)
builder.Services.AddScoped<IRealizarMovimentacaoUseCase, RealizarMovimentacaoUseCase>();
builder.Services.AddScoped<IBuscarTodasMovimentacoes, BuscarTodasMovimentacoes>();

// UseCases (Domínio)
builder.Services.AddScoped<IMovimentacaoUseCase, MovimentacaoUseCase>();


var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
