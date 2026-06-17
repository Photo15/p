using FirebaseAdmin;
using Google.Apis.Auth.OAuth2;
using System.IO;

var builder = WebApplication.CreateBuilder(args);

//
// 🔥 FIREBASE INITIALIZATION
//
var firebaseCredentialPath = builder.Configuration["Firebase:ServiceAccountPath"]
    ?? Environment.GetEnvironmentVariable("GOOGLE_APPLICATION_CREDENTIALS")
    ?? "serviceAccountKey.json";

var resolvedCredentialPath = Path.IsPathRooted(firebaseCredentialPath)
    ? firebaseCredentialPath
    : Path.Combine(builder.Environment.ContentRootPath, firebaseCredentialPath);

if (!File.Exists(resolvedCredentialPath))
{
    Console.WriteLine($"Firebase service account file not found: {resolvedCredentialPath}");
    Console.WriteLine("Add the service account JSON file to the project root or set Firebase:ServiceAccountPath.");
}
else if (FirebaseApp.DefaultInstance == null)
{
    FirebaseApp.Create(new AppOptions()
    {
        Credential = GoogleCredential.FromFile(resolvedCredentialPath)
    });
}

//
// 🔥 SERVICES
//
builder.Services.AddControllersWithViews();
builder.Services.AddHttpClient();
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSingleton<TaxiConnectAssociation.Services.FirestoreService>();

// 🔐 SESSION (LOGIN SYSTEM)
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(60);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

var app = builder.Build();

//
// 🔥 MIDDLEWARE PIPELINE
//
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseStaticFiles();

app.UseRouting();

app.UseSession();        // 👈 MUST be before Authorization
app.UseAuthorization();

//
// 🔥 ROUTES
//
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Auth}/{action=Login}/{id?}");

app.Run();