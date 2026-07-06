using AventStack.ExtentReports;
using AventStack.ExtentReports.Reporter;
using System;
using System.IO;
using System.Threading; 

namespace Test.Core.Reports;

public static class ReportManager
{
    private static ExtentReports? _extent;

    private static readonly AsyncLocal<ExtentTest?> _nodeContainer = new AsyncLocal<ExtentTest?>();

    private static ExtentTest? _node
    {
        get => _nodeContainer.Value;
        set => _nodeContainer.Value = value;
    }

    public static ExtentReports Extent => _extent ?? throw new InvalidOperationException("ExtentReports not initialize!");

    public static void InitializeReport(string reportPath)
    {
        if (_extent != null) return;

        string? reportFolder = Path.GetDirectoryName(reportPath);

        if (!string.IsNullOrEmpty(reportFolder))
        {
            if (!Directory.Exists(reportFolder))
            {
                Directory.CreateDirectory(reportFolder);
            }
        }
        else
        {
            throw new ArgumentException("Invalid report path: " + reportPath);
        }

        var spark = new ExtentSparkReporter(reportPath);
        _extent = new ExtentReports();
        _extent.AttachReporter(spark);
    }

    public static ExtentTest CreateTest(string testName)
    {
        _node = Extent.CreateTest(testName);
        return _node;
    }

    public static void FlushReport()
    {
        _extent?.Flush();
    }

    public static void LogInfo(string message)
    {
        _node?.Info(message);
    }

    public static void LogJson(string json)
    {
        _node?.Info($"<b>[RESPONSE JSON]:</b><pre>{json}</pre>");
    }
}