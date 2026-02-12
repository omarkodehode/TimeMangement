using Microsoft.EntityFrameworkCore;
using TimeTrackingApi.Data;
using TimeTrackingApi.Models;
using TimeTrackingApi.Services;
using TimeTrackingApiTests;
using Xunit;

namespace TimeTrackingApi.Tests.Services;

public class ReportServiceTest1 : IDisposable
{
    private readonly AppDbContext _context;
    private readonly ReportService _reportService;

    public ReportServiceTest1()
    {
        // Setup In-Memory Database
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString()) // Unique name per test run
            .Options;

        _context = new AppDbContext(options);
        _reportService = new ReportService(_context);
    }

    [Fact]
    public async Task GenerateTimeEntryReport_WithValidData_ReturnsFormattedCsv()
    {
        // Arrange
        var departmentId = 1;
        var startDate = new DateTime(2024, 1, 1);
        var endDate = new DateTime(2024, 1, 31);

        _context.TimeEntries.Add(new TimeEntry 
        { 
            ClockIn = new DateTime(2024, 1, 15, 0, 0, 0), 
            ClockOut = new DateTime(2024, 1, 15, 8, 0, 0), 
            IsApproved = true, 
            Employee = new Employee { FullName = "John Doe", DepartmentId = departmentId } 
        });
        await _context.SaveChangesAsync();

        // Act
        var result = await _reportService.GenerateTimeEntryReport(departmentId, startDate, endDate);

        // Assert
        Assert.Contains("EmployeeName,Date,HoursWorked,IsApproved", result);
        Assert.Contains("John Doe,2024-01-15,8,True", result);
    }

    [Fact]
    public async Task GenerateTimeEntryReport_WithNoEntries_ReturnsHeaderOnly()
    {
        // Arrange
        var departmentId = 1;
        var startDate = new DateTime(2024, 1, 1);
        var endDate = new DateTime(2024, 1, 31);

        // Act
        var result = await _reportService.GenerateTimeEntryReport(departmentId, startDate, endDate);

        // Assert
        Assert.Equal("EmployeeName,Date,HoursWorked,IsApproved", result);
    }

    public void Dispose()
    {
        _context.Database.EnsureDeleted();
        _context.Dispose();
    }
}