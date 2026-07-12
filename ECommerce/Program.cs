using ECommerce.Authorization.Handlers;
using ECommerce.Authorization.Requirements;
using ECommerce.Data;
using ECommerce.Model.Entity;
using ECommerce.Model.Enum;
using ECommerce.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

// Registering AutoMapper and scanning the assembly for profiles
builder.Services.AddAutoMapper(cfg =>
{
    cfg.AddMaps(typeof(Program).Assembly);
});

// Registering the DbContext with PostgreSQL provider (Supabase)
builder.Services.AddDbContext<ApplicationDbContext>(options =>
{
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection"));
});

// Supabase JWT Authentication
var supabaseProjectUrl = builder.Configuration["Supabase:ProjectUrl"] ?? "";
var issuer = $"{supabaseProjectUrl}/auth/v1";

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.Authority = issuer;
        options.TokenValidationParameters = new Microsoft.IdentityModel.Tokens.TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = issuer,
            ValidateAudience = true,
            ValidAudience = "authenticated",
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true
        };
        options.MapInboundClaims = false;
    });

builder.Services.AddAuthorization(options =>
{
    // Role-based policies
    options.AddPolicy("AdminOrCustomerSupport", p => p.Requirements.Add(new RoleRequirement(UserRole.Admin, UserRole.CustomerSupport)));
    options.AddPolicy("CustomerOnly", p =>
        p.Requirements.Add(new RoleRequirement(UserRole.Customer)));

    options.AddPolicy("SellerOnly", p =>
        p.Requirements.Add(new RoleRequirement(UserRole.Seller)));

    options.AddPolicy("AdminOnly", p =>
        p.Requirements.Add(new RoleRequirement(UserRole.Admin)));

    options.AddPolicy("OrderManagerOnly", p =>
        p.Requirements.Add(new RoleRequirement(UserRole.OrderManager)));

    options.AddPolicy("CustomerSupportOnly", p =>
        p.Requirements.Add(new RoleRequirement(UserRole.CustomerSupport)));

    options.AddPolicy("SellerOrAdmin", p =>
        p.Requirements.Add(new RoleRequirement(UserRole.Seller, UserRole.Admin)));

    options.AddPolicy("OrderManagerOrAdmin", p =>
        p.Requirements.Add(new RoleRequirement(UserRole.OrderManager, UserRole.Admin)));

    options.AddPolicy("SellerOrOrderManagerOrAdmin", p =>
        p.Requirements.Add(new RoleRequirement(UserRole.Seller, UserRole.OrderManager, UserRole.Admin)));

    options.AddPolicy("StaffOnly", p =>
        p.Requirements.Add(new RoleRequirement(
            UserRole.Admin, UserRole.OrderManager, UserRole.CustomerSupport)));

    // Resource-based policies
    options.AddPolicy("AddressOwner", p =>
        p.Requirements.Add(new AddressOwnerRequirement()));
    options.AddPolicy("OrderOwner", p =>
        p.Requirements.Add(new OrderOwnerRequirement()));
    options.AddPolicy("ProductOwner", p =>
        p.Requirements.Add(new ProductOwnerRequirement()));
});

// Register authorization handlers
builder.Services.AddTransient<IAuthorizationHandler, RoleAuthorizationHandler>();
builder.Services.AddTransient<IAuthorizationHandler, AddressAuthorizationHandler>();
builder.Services.AddTransient<IAuthorizationHandler, OrderAuthorizationHandler>();
builder.Services.AddTransient<IAuthorizationHandler, ProductAuthorizationHandler>();

// Register services
builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddScoped<ICategoryService, CategoryService>();
builder.Services.AddScoped<IOrderService, OrderService>();
builder.Services.AddScoped<ICartService, CartService>();
builder.Services.AddScoped<ICartItemService, CartItemService>();
builder.Services.AddScoped<IAddressService, AddressService>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IProfileService, ProfileService>();
builder.Services.AddScoped<IOrderItemService, OrderItemService>();

builder.Services.AddCors(options =>
{
    options.AddPolicy("Frontend", policy =>
    {
        policy.SetIsOriginAllowed(origin =>
            new Uri(origin).Host == "localhost")
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials();
    });
});

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
    });
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "ECommerce API",
        Version = "v1",
        Description = "ASP.NET Core Web API for ECommerce System with Supabase Authentication"
    });

    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Enter your Supabase JWT access token"
    });

    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

var app = builder.Build();

app.UseCors("Frontend");

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "ECommerce API v1");
        options.RoutePrefix = string.Empty; // Serve Swagger UI at root
    });
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    if (!db.Categories.Any())
    {
        SeedCategories(db);
    }
}

app.Run();

static void SeedCategories(ApplicationDbContext db)
{
    var categories = new List<Category>
    {
        new() { Name = "Mobile & Tablets", Slug = "mobile-tablets", Description = "Smartphones, tablets, and accessories", SortOrder = 1 },
        new() { Name = "Computers & Laptops", Slug = "computers-laptops", Description = "Laptops, desktops, and computer peripherals", SortOrder = 2 },
        new() { Name = "Electronics", Slug = "electronics", Description = "Audio, video, and electronic gadgets", SortOrder = 3 },
        new() { Name = "TV & Home Appliances", Slug = "tv-home-appliances", Description = "Televisions and major home appliances", SortOrder = 4 },
        new() { Name = "Home & Living", Slug = "home-living", Description = "Furniture, decor, and household essentials", SortOrder = 5 },
        new() { Name = "Men's Fashion", Slug = "mens-fashion", Description = "Men's clothing, shoes, and accessories", SortOrder = 6 },
        new() { Name = "Women's Fashion", Slug = "womens-fashion", Description = "Women's clothing, shoes, and accessories", SortOrder = 7 },
        new() { Name = "Beauty & Health", Slug = "beauty-health", Description = "Skincare, makeup, and personal care", SortOrder = 8 },
        new() { Name = "Sports & Outdoors", Slug = "sports-outdoors", Description = "Sports equipment, activewear, and outdoor gear", SortOrder = 9 },
        new() { Name = "Baby & Toys", Slug = "baby-toys", Description = "Baby products, toys, and kids items", SortOrder = 10 },
        new() { Name = "Automotive", Slug = "automotive", Description = "Car and motorcycle parts and accessories", SortOrder = 11 },
        new() { Name = "Books & Stationery", Slug = "books-stationery", Description = "Books, office supplies, and stationery", SortOrder = 12 },
        new() { Name = "Groceries", Slug = "groceries", Description = "Food, beverages, and household essentials", SortOrder = 13 },
        new() { Name = "Pet Supplies", Slug = "pet-supplies", Description = "Pet food, accessories, and care products", SortOrder = 14 },
        new() { Name = "Watches", Slug = "watches", Description = "Luxury, casual, and smartwatches", SortOrder = 15 },
        new() { Name = "Jewelry & Accessories", Slug = "jewelry-accessories", Description = "Rings, necklaces, earrings, and fashion accessories", SortOrder = 16 },
        new() { Name = "Cameras", Slug = "cameras", Description = "DSLR, mirrorless, and camera accessories", SortOrder = 17 },
        new() { Name = "Musical Instruments", Slug = "musical-instruments", Description = "Instruments, audio gear, and accessories", SortOrder = 18 },
    };

    var now = DateTime.UtcNow;
    foreach (var c in categories)
    {
        c.CreatedAt = now;
        c.UpdatedAt = now;
    }

    db.Categories.AddRange(categories);
    db.SaveChanges();
}