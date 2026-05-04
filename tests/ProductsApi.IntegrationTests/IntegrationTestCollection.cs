using Xunit;

namespace ProductsApi.IntegrationTests;

/// <summary>
/// Collection definition that shares a single CustomWebApplicationFactory
/// across all test classes. This prevents Serilog's static Log.Logger from
/// being initialized multiple times (which causes "The logger is already frozen").
/// </summary>
[CollectionDefinition("Integration")]
public class IntegrationTestCollection : ICollectionFixture<CustomWebApplicationFactory>
{
    // This class has no code; it is only used to apply
    // [CollectionDefinition] and bind the fixture type.
}
