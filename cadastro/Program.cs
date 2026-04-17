// Cria um objeto responsável por configurar a aplicação ASP.NET
using System.Reflection.Metadata.Ecma335;
using cadastro.Models;

var builder = WebApplication.CreateBuilder(args);

// Define o endereço e a porta em que a aplicação irá escutar requisições HTTP
builder.WebHost.UseUrls("http://localhost:8000");

// Constrói a aplicação web a partir das configurações definidas no builder
var app = builder.Build();

// Definição de rotas HTTP do tipo GET 
app.MapGet("/", () =>
{
    return Results.Ok("API funcionando com ASP.NET!");
});
app.MapGet("/for", () => {
for (int i = 0; i < 5; i++)
{
    Console.WriteLine(i);
}});
app.MapGet("/while", () =>
{
    int i = 0;
    while(i < 5)
    {
        Console.WriteLine(i++);
    }
});
app.MapGet("/objeto", () =>
{
    Funcionario funcionario = new Funcionario();

    funcionario.Nome = "Pedro";

    Console.WriteLine("Nome: " + funcionario.Nome);
});
app.MapGet("/objeto/{nome1}", ( string nome1) =>{
   string resultado = nome1;
     return Results.Ok(new
    {
        resultado
    });
    });
// Inicia o servidor web é iniciado e passa a aguardar requisições HTTP dos clientes
app.Run();