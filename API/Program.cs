using API.Middlewares;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDataService();
builder.Services.AddAplicacionServices(builder.Configuration);
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll",
        policy => policy
        //pruebas
            .AllowAnyOrigin() //produccion
            //.WithOrigins("http://entregasdomicilio.fonix.com.mx/EntregasADomicilioCN")
            .AllowAnyMethod()
            .AllowAnyHeader()
            );
});
var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("AllowAll");
app.UseMiddleware<ErrorHandlerMiddleware>();

app.UseAuthentication();
app.UseAuthorization();

//app.UseHttpsRedirection();


app.MapControllers();

app.Run();
