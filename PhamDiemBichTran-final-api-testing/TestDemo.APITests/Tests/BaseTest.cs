using AventStack.ExtentReports;
using NUnit.Framework.Interfaces;
using Newtonsoft.Json;
using Test.Core.Reports;
using Test.Core.Utilities;
using Test.Services.Models.Requests;
using Test.Services.Models.Responses;
using Test.Services.Services;

namespace TestDemo.APITests.Tests;

public class BaseTest
{
    protected AccountService AccountService = null!;
    protected BookStoreService BookStoreService = null!;
    protected ExtentTest TestNode = null!;

    [OneTimeSetUp]
    public void OneTimeSetUp()
    {
        string reportPath = Path.Combine(Directory.GetCurrentDirectory(),"Reports","TestExecutionReport.html");

        ReportManager.InitializeReport(reportPath);
    }

    [SetUp]
    public void SetUp()
    {
        AccountService = new AccountService();
        BookStoreService = new BookStoreService();

        string testName = TestContext.CurrentContext.Test.Name;

        TestNode = ReportManager.CreateTest(testName);

        ReportManager.LogInfo($"Start Test: {testName}");
    }

    protected async Task<string> GetAccessToken()
    {
        var generateTokenRequest =JsonHelper.ReadFromJsonFile<GenerateTokenRequest>(@"Resources\TestData\GenerateToken.json");

        var response =await AccountService.GenerateTokenAsync(generateTokenRequest);

        var generateTokenResponse =JsonConvert.DeserializeObject<GenerateTokenResponse>( response.Content!);

        return generateTokenResponse!.Token;
    }

    [TearDown]
    public void TearDown()
    {
        var outcome = TestContext.CurrentContext.Result.Outcome.Status;

        switch (outcome)
        {
            case TestStatus.Passed:
                TestNode.Pass("TEST PASSED");
                break;

            case TestStatus.Failed:TestNode.Fail($"Error: {TestContext.CurrentContext.Result.Message}");

                TestNode.Fail($"<pre>{TestContext.CurrentContext.Result.StackTrace}</pre>");

                break;

            case TestStatus.Skipped:TestNode.Skip("TEST SKIPPED");
                break;
        }
    }

    [OneTimeTearDown]
    public void OneTimeTearDown()
    {
        ReportManager.FlushReport();
    }
}