using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.InMemory;


namespace TimeTrackingApiTests;

public class MockDBTest
{
    public class InMemorySpinPostContextFactory : IDbContextFactory<SpinPostContext>
    {
        private readonly TestSpinPostContext _dbContext;

        public InMemorySpinPostContextFactory(string databaseName = "InMemoryTest")
        {
            DbContextOptions options = new DbContextOptionsBuilder<SpinPostContext>()
                .UseInMemoryDatabase(databaseName)
                .Options;
            _dbContext = new TestSpinPostContext(options);
        }

        public SpinPostContext CreateDbContext()
        {
            return _dbContext;
        }
    }

    public class TestSpinPostContext : SpinPostContext, IDisposable
    {
        public TestSpinPostContext(DbContextOptions options) : base(options)
        {
        }

        public new void Dispose()
        {
        }
    }
}

public class SpinPostContext : DbContext
{
    public SpinPostContext(DbContextOptions options) : base(options)
    {
    }
}