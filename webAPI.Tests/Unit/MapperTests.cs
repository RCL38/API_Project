using AutoMapper;
using DTO;
using Entity;
using Service;

namespace webAPI.Tests.Unit;

[Trait("Category", "Unit")]
public class MapperTests
{
    private readonly MapperConfiguration _configuration;
    private readonly IMapper _mapper;

    public MapperTests()
    {
        _configuration = new MapperConfiguration(cfg => cfg.AddProfile<Mapping>());
        _mapper = _configuration.CreateMapper();
    }

    [Fact]
    public void Configuration_IsValid()
    {
        var exception = Record.Exception(() => _configuration.AssertConfigurationIsValid());

        Assert.Null(exception);
    }

    [Fact]
    public void Product_ToProductDTOFrom_MapsAllFields()
    {
        var product = new Product
        {
            Id = 3,
            ProductName = "Ball",
            Price = 25.5m,
            Description = "Red ball",
            ImageName = "ball.png",
            Category = new Category { Id = 1, CategoryName = "Toys" }
        };

        var dto = _mapper.Map<ProductDTOFrom>(product);

        Assert.Equal(new ProductDTOFrom(3, "Ball", "Toys", 25.5m, "Red ball", "ball.png"), dto);
    }

    [Fact]
    public void Product_WithoutCategory_ToProductDTOFrom_CategoryNameIsNull()
    {
        var product = new Product { Id = 3, ProductName = "Ball", Category = null };

        var dto = _mapper.Map<ProductDTOFrom>(product);

        Assert.Null(dto.CategoryName);
    }

    [Fact]
    public void EmptyProductList_ToProductDTOFromList_ReturnsEmptyList()
    {
        var dtos = _mapper.Map<IEnumerable<ProductDTOFrom>>(new List<Product>());

        Assert.Empty(dtos);
    }

    [Fact]
    public void Category_ToCategoryDTO_MapsName()
    {
        var category = new Category { Id = 1, CategoryName = "Toys" };

        var dto = _mapper.Map<CategoryDTO>(category);

        Assert.Equal(new CategoryDTO("Toys"), dto);
    }

    [Fact]
    public void UserDtoRegister_ToUser_MapsAllFields()
    {
        var request = new UserDtoRegister("Dana", "Levi", "dana@test.com", "Gx7!pLq9#vR2zT");

        var user = _mapper.Map<User>(request);

        Assert.Equal(0, user.Id);
        Assert.Equal("dana@test.com", user.Email);
        Assert.Equal("Gx7!pLq9#vR2zT", user.Password);
        Assert.Equal("Dana", user.FirstName);
        Assert.Equal("Levi", user.LastName);
    }

    [Fact]
    public void User_ToUserDto_MapsAllFields()
    {
        var user = new User { Id = 7, Email = "dana@test.com", Password = "secret", FirstName = "Dana", LastName = "Levi" };

        var dto = _mapper.Map<UserDto>(user);

        Assert.Equal(new UserDto("Dana", "Levi", "dana@test.com", 7), dto);
    }

    [Fact]
    public void UserDto_DoesNotExposePassword()
    {
        var passwordProperty = typeof(UserDto).GetProperty("Password");

        Assert.Null(passwordProperty);
    }

    [Fact]
    public void OrderDTOGet_ToOrder_MapsOrderItems()
    {
        var request = new OrderDTOGet(0, new DateOnly(2026, 12, 6), 75m, new List<OrderItemDto>
        {
            new(ProductName: "Ball", Quantity: 2),
            new(ProductName: "Book", Quantity: 1)
        });

        var order = _mapper.Map<Order>(request);

        Assert.Collection(order.OrderItems,
            item => Assert.Equal(2, item.Quantity),
            item => Assert.Equal(1, item.Quantity));
    }

    [Fact]
    public void OrderDTOGet_EmptyItems_ToOrder_HasNoItems()
    {
        var request = new OrderDTOGet(0, new DateOnly(2026, 12, 6), 0m, new List<OrderItemDto>());

        var order = _mapper.Map<Order>(request);

        Assert.Empty(order.OrderItems);
    }

    [Fact]
    public void OrderDTOGet_NullItems_ToOrder_HasEmptyItemList()
    {
        var request = new OrderDTOGet(0, new DateOnly(2026, 12, 6), 0m, null!);

        var order = _mapper.Map<Order>(request);

        Assert.NotNull(order.OrderItems);
        Assert.Empty(order.OrderItems);
    }

    [Fact]
    public void UserDtoLogin_ToUserLogIn_MapsEmailAndPassword()
    {
        var logInUser = new UserDtoLogin("dana@test.com", "Gx7!pLq9#vR2zT");

        var userLogIn = _mapper.Map<UserLogIn>(logInUser);

        Assert.Equal("dana@test.com", userLogIn.Email);
        Assert.Equal("Gx7!pLq9#vR2zT", userLogIn.Password);
    }

    [Fact]
    public void Order_ToOrderDTOGet_MapsIdAndProductNames()
    {
        var order = new Order
        {
            Id = 10,
            UserId = 1,
            OrderSum = 75m,
            OrderItems = new List<OrderItem>
            {
                new() { ProductId = 4, Quantity = 2, Product = new Product { ProductName = "Ball" } },
                new() { ProductId = 5, Quantity = 1, Product = new Product { ProductName = "Book" } }
            }
        };

        var dto = _mapper.Map<OrderDTOGet>(order);

        Assert.Equal(10, dto.Id);
        Assert.Equal(new[] { "Ball", "Book" }, dto.OrderItems.Select(item => item.ProductName));
    }

    [Fact]
    public void OrderItem_WithoutProduct_ToOrderItemDto_ProductNameIsNull()
    {
        var orderItem = new OrderItem { ProductId = 4, Quantity = 2, Product = null };

        var dto = _mapper.Map<OrderItemDto>(orderItem);

        Assert.Null(dto.ProductName);
    }

    [Fact]
    public void NullOrder_ToOrderDTOGet_ReturnsNull()
    {
        var dto = _mapper.Map<Order, OrderDTOGet>(null!);

        Assert.Null(dto);
    }
}
