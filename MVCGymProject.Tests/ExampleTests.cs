using MVCGymProject.BLL.Common;
using MVCGymProject.BLL.Services.Classes;
using MVCGymProject.BLL.ViewModels;
using MVCGymProject.DAL.Models;
using MVCGymProject.Tests.Infrastructure;

namespace MVCGymProject.Tests;

/// <summary>
/// Two examples of the pattern, so the rest of the tests can be copied from them.
///
/// The services take an IUnitOfWork, so a test can pass the in-memory
/// FakeUnitOfWork instead of a real database: seed the rows the rule needs, call
/// the service, then look at the result and at what is left in the fake tables.
/// No SQL Server, no web server, and the whole suite runs in milliseconds.
/// </summary>
public class ExampleTests
{
    /// <summary>
    /// Example 1: a plain unit test. PagedResult is the piece every list page uses
    /// to cut a filtered list into pages, and it keeps the page number in range.
    /// </summary>
    [Fact]
    public void PagedResult_keeps_the_page_number_inside_the_list()
    {
        var rows = Enumerable.Range(1, 25).ToList();

        var page = PagedResult<int>.Create(rows, page: 99, pageSize: 10);

        Assert.Equal(3, page.TotalPages);
        Assert.Equal(3, page.Page);
        Assert.Equal(5, page.Items.Count);
        Assert.False(page.HasNext);
    }

    /// <summary>
    /// Example 2: a service rule tested without a database. The membership service
    /// refuses to put a member on a plan that has been deactivated. The fake unit of
    /// work holds the member and the plan; the assertion checks the failure message
    /// and that nothing was written.
    /// </summary>
    [Fact]
    public async Task Membership_cannot_start_on_a_deactivated_plan()
    {
        var unitOfWork = new FakeUnitOfWork();
        await unitOfWork.Rows<Member>().AddAsync(TestData.Member(1));
        await unitOfWork.Rows<Plan>().AddAsync(TestData.Plan(1, isActive: false));

        var service = new MembershipService(unitOfWork, TestData.Mapper);

        var result = await service.CreateAsync(new MembershipCreateViewModel { MemberId = 1, PlanId = 1 });

        Assert.False(result.IsSuccess);
        Assert.Contains("deactivated", result.Error);
        Assert.Empty(unitOfWork.Rows<Membership>().Rows);
        Assert.Equal(0, unitOfWork.SaveCount);
    }
}
