using System.Collections.Generic;
using Xunit;

namespace StudentGradeManagementSystem.Tests;

public class GradeCalculationTests
{
    [Fact]
    public void CalculateAverage_EmptyList_ReturnsZero()
    {
        var grades = new List<double>();
        double result = Program.CalculateAverage(grades);
        Assert.Equal(0, result);
    }

    [Fact]
    public void CalculateAverage_MultipleGrades_ReturnsCorrectAverage()
    {
        var grades = new List<double> { 80, 90, 100 };
        double result = Program.CalculateAverage(grades);
        Assert.Equal(90, result, 2);
    }

    [Fact]
    public void CalculateAverage_SingleGrade_ReturnsThatGrade()
    {
        var grades = new List<double> { 75.5 };
        double result = Program.CalculateAverage(grades);
        Assert.Equal(75.5, result, 2);
    }

    [Theory]
    [InlineData(100, "A")]
    [InlineData(90, "A")]
    [InlineData(89.9, "B")]
    [InlineData(80, "B")]
    [InlineData(79.9, "C")]
    [InlineData(70, "C")]
    [InlineData(69.9, "D")]
    [InlineData(60, "D")]
    [InlineData(59.9, "F")]
    [InlineData(0, "F")]
    public void GetLetterGrade_ReturnsExpectedLetter(double average, string expected)
    {
        string result = Program.GetLetterGrade(average);
        Assert.Equal(expected, result);
    }
}
