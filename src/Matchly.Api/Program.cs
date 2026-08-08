var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();
// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
  // you can add you api view for Development mode here
}

app.UseHttpsRedirection();
app.Run();
