// Parcel pickup check. Forwards the selfie to the recognition service on 8092.
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.FileProviders;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

var web = new PhysicalFileProvider(Path.Combine(app.Environment.ContentRootPath, "frontend"));
app.UseDefaultFiles(new DefaultFilesOptions { FileProvider = web });
app.UseStaticFiles(new StaticFileOptions { FileProvider = web });

var http = new HttpClient
{
    BaseAddress = new Uri(builder.Configuration["SdkService:BaseUrl"] ?? "http://127.0.0.1:8092")
};

app.MapPost("/api/verify", async (IFormFile image) =>
{
    var refPath = builder.Configuration["Reference:ImagePath"];
    if (refPath is null)
        return Results.Problem("Set Reference:ImagePath first.", statusCode: 501);

    using var form = new MultipartFormDataContent();
    form.Add(new ByteArrayContent(await File.ReadAllBytesAsync(refPath)), "image1", "ref.jpg");

    using var buffer = new MemoryStream();
    await image.CopyToAsync(buffer);
    form.Add(new ByteArrayContent(buffer.ToArray()), "image2", "probe.jpg");

    using var resp = await http.PostAsync("/api/v1/faces/compare", form);
    var body = await resp.Content.ReadFromJsonAsync<JsonElement>();
    return Results.Ok(new { passed = body.GetProperty("success").GetBoolean(), sdk = body });
});

app.Run();
