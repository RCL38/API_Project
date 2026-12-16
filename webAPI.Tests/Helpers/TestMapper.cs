using AutoMapper;
using Service;

namespace webAPI.Tests.Helpers;

public static class TestMapper
{
    public static IMapper Create() =>
        new MapperConfiguration(cfg => cfg.AddProfile<Mapping>()).CreateMapper();
}
