using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Maui.Platform;
using MileLogger.Database;
using MileLogger.DataModel;
using MileLogger.Service;
using NUnit.Framework;

namespace MileLoggerTests;

[TestFixture]
public sealed class RefuelingServiceTests
{
    private MileDatabase MileDatabase { get; set; }
    private RefuelingService RefuelingService { get; set; }
    
    [SetUp]
    public void SetupService()
    {
        MileDatabase = new MileDatabase(":memory:");
        RefuelingService = new RefuelingService(MileDatabase);
    }

    [Test]
    public void InsertRefuelingsChronologically()
    {
        Assert.That(RefuelingService.Save(new Refueling 
            {  Date = new DateTime(2025, 12, 4), Mileage = 550 }).Success);
        Assert.That(RefuelingService.Save(new Refueling 
            {  Date = new DateTime(2025, 12, 5), Mileage = 600 }).Success);
        Assert.That(RefuelingService.Save(new Refueling 
            {  Date = new DateTime(2025, 12, 6), Mileage = 640 }).Success);
        
        var refuelings = MileDatabase.GetLatestRefueling(10);
        Assert.That(refuelings.Count, Is.EqualTo(3));
        
        Assert.That(refuelings[0].Date, Is.EqualTo(new DateTime(2025, 12, 6)));
        Assert.That(refuelings[1].Date, Is.EqualTo(new DateTime(2025, 12, 5)));
        Assert.That(refuelings[2].Date, Is.EqualTo(new DateTime(2025, 12, 4)));
        
        Assert.That(refuelings[0].DistanceSinceLast, Is.EqualTo(40));
        Assert.That(refuelings[1].DistanceSinceLast, Is.EqualTo(50));
        Assert.That(refuelings[2].DistanceSinceLast, Is.EqualTo(0));
    }

    public static IEnumerable<TestCaseData> GetSameDayRefuelings()
    {
        var refueling = new Refueling { Date = new DateTime(2025, 12, 4), Mileage = 300};
        var expectedResult = ServiceResult.SuccessResult();
        var expectedList = new DateMileageDistance[]
        {
            (new DateTime(2025, 12, 4), 300, 0),
            (new DateTime(2025, 12, 4), 530, 230),
            (new DateTime(2025, 12, 4), 550, 20),
            (new DateTime(2025, 12, 5), 600, 50),
            (new DateTime(2025, 12, 5), 615, 15),
            (new DateTime(2025, 12, 6), 640, 25),
            (new DateTime(2025, 12, 6), 680, 40),
        };
        yield return new TestCaseData(refueling, expectedResult, expectedList) 
            { TestName = "InsertSameDayRefuelings_BeforeFirst"};
        
        refueling = new Refueling { Date = new DateTime(2025, 12, 4), Mileage = 545};
        expectedResult = ServiceResult.SuccessResult();
        expectedList = new DateMileageDistance[]
        {
            (new DateTime(2025, 12, 4), 530, 0),
            (new DateTime(2025, 12, 4), 545, 15),
            (new DateTime(2025, 12, 4), 550, 5),
            (new DateTime(2025, 12, 5), 600, 50),
            (new DateTime(2025, 12, 5), 615, 15),
            (new DateTime(2025, 12, 6), 640, 25),
            (new DateTime(2025, 12, 6), 680, 40),
        };
        yield return new TestCaseData(refueling, expectedResult, expectedList) 
            { TestName = "InsertSameDayRefuelings_BetweenFirst"};
        
        refueling = new Refueling { Date = new DateTime(2025, 12, 4), Mileage = 570};
        expectedResult = ServiceResult.SuccessResult();
        expectedList = new DateMileageDistance[]
        {
            (new DateTime(2025, 12, 4), 530, 0),
            (new DateTime(2025, 12, 4), 550, 20),
            (new DateTime(2025, 12, 4), 570, 20),
            (new DateTime(2025, 12, 5), 600, 30),
            (new DateTime(2025, 12, 5), 615, 15),
            (new DateTime(2025, 12, 6), 640, 25),
            (new DateTime(2025, 12, 6), 680, 40),
        };
        yield return new TestCaseData(refueling, expectedResult, expectedList) 
            { TestName = "InsertSameDayRefuelings_NextOtherDate"};
        
        refueling = new Refueling { Date = new DateTime(2025, 12, 5), Mileage = 570};
        expectedResult = ServiceResult.SuccessResult();
        expectedList = new DateMileageDistance[]
        {
            (new DateTime(2025, 12, 4), 530, 0),
            (new DateTime(2025, 12, 4), 550, 20),
            (new DateTime(2025, 12, 5), 570, 20),
            (new DateTime(2025, 12, 5), 600, 30),
            (new DateTime(2025, 12, 5), 615, 15),
            (new DateTime(2025, 12, 6), 640, 25),
            (new DateTime(2025, 12, 6), 680, 40),
        };
        yield return new TestCaseData(refueling, expectedResult, expectedList) 
            { TestName = "InsertSameDayRefuelings_PreviousOtherDate"};
        
        refueling = new Refueling { Date = new DateTime(2025, 12, 5), Mileage = 605};
        expectedResult = ServiceResult.SuccessResult();
        expectedList = new DateMileageDistance[]
        {
            (new DateTime(2025, 12, 4), 530, 0),
            (new DateTime(2025, 12, 4), 550, 20),
            (new DateTime(2025, 12, 5), 600, 50),
            (new DateTime(2025, 12, 5), 605, 5),
            (new DateTime(2025, 12, 5), 615, 10),
            (new DateTime(2025, 12, 6), 640, 25),
            (new DateTime(2025, 12, 6), 680, 40),
        };
        yield return new TestCaseData(refueling, expectedResult, expectedList) 
            { TestName = "InsertSameDayRefuelings_InteriorBetween"};
        
        refueling = new Refueling { Date = new DateTime(2025, 12, 5), Mileage = 620};
        expectedResult = ServiceResult.SuccessResult();
        expectedList = new DateMileageDistance[]
        {
            (new DateTime(2025, 12, 4), 530, 0),
            (new DateTime(2025, 12, 4), 550, 20),
            (new DateTime(2025, 12, 5), 600, 50),
            (new DateTime(2025, 12, 5), 615, 15),
            (new DateTime(2025, 12, 5), 620, 5),
            (new DateTime(2025, 12, 6), 640, 20),
            (new DateTime(2025, 12, 6), 680, 40),
        };
        yield return new TestCaseData(refueling, expectedResult, expectedList) 
            { TestName = "InsertSameDayRefuelings_InteriorNextOther"};
        
        refueling = new Refueling { Date = new DateTime(2025, 12, 6), Mileage = 620};
        expectedResult = ServiceResult.SuccessResult();
        expectedList = new DateMileageDistance[]
        {
            (new DateTime(2025, 12, 4), 530, 0),
            (new DateTime(2025, 12, 4), 550, 20),
            (new DateTime(2025, 12, 5), 600, 50),
            (new DateTime(2025, 12, 5), 615, 15),
            (new DateTime(2025, 12, 6), 620, 5),
            (new DateTime(2025, 12, 6), 640, 20),
            (new DateTime(2025, 12, 6), 680, 40),
        };
        yield return new TestCaseData(refueling, expectedResult, expectedList) 
            { TestName = "InsertSameDayRefuelings_InteriorPreviousOther"};
        
        refueling = new Refueling { Date = new DateTime(2025, 12, 6), Mileage = 650};
        expectedResult = ServiceResult.SuccessResult();
        expectedList = new DateMileageDistance[]
        {
            (new DateTime(2025, 12, 4), 530, 0),
            (new DateTime(2025, 12, 4), 550, 20),
            (new DateTime(2025, 12, 5), 600, 50),
            (new DateTime(2025, 12, 5), 615, 15),
            (new DateTime(2025, 12, 6), 640, 25),
            (new DateTime(2025, 12, 6), 650, 10),
            (new DateTime(2025, 12, 6), 680, 30),
        };
        yield return new TestCaseData(refueling, expectedResult, expectedList) 
            { TestName = "InsertSameDayRefuelings_NextPreviousOther"};
        
        
        refueling = new Refueling { Date = new DateTime(2025, 12, 6), Mileage = 690};
        expectedResult = ServiceResult.SuccessResult();
        expectedList = new DateMileageDistance[]
        {
            (new DateTime(2025, 12, 4), 530, 0),
            (new DateTime(2025, 12, 4), 550, 20),
            (new DateTime(2025, 12, 5), 600, 50),
            (new DateTime(2025, 12, 5), 615, 15),
            (new DateTime(2025, 12, 6), 640, 25),
            (new DateTime(2025, 12, 6), 680, 40),
            (new DateTime(2025, 12, 6), 690, 10),
        };
        yield return new TestCaseData(refueling, expectedResult, expectedList) 
            { TestName = "InsertSameDayRefuelings_Largest"};
    }
    
    [TestCaseSource(nameof(GetSameDayRefuelings))]
    public void InsertSameDayRefuelings(Refueling insert, ServiceResult expectedResult, DateMileageDistance[] expectedList)
    {
        Assume.That(RefuelingService.Save(new Refueling 
            {  Date = new DateTime(2025, 12, 4), Mileage = 530 }).Success);
        Assume.That(RefuelingService.Save(new Refueling 
            {  Date = new DateTime(2025, 12, 4), Mileage = 550 }).Success);
        Assume.That(RefuelingService.Save(new Refueling 
            {  Date = new DateTime(2025, 12, 5), Mileage = 600 }).Success);
        Assume.That(RefuelingService.Save(new Refueling 
            {  Date = new DateTime(2025, 12, 5), Mileage = 615 }).Success);
        Assume.That(RefuelingService.Save(new Refueling 
            {  Date = new DateTime(2025, 12, 6), Mileage = 640 }).Success);
        Assume.That(RefuelingService.Save(new Refueling 
            {  Date = new DateTime(2025, 12, 6), Mileage = 680 }).Success);
        
        var result = RefuelingService.Save(insert);
        Assert.That(result, Is.EqualTo(expectedResult));

        var refuelings = MileDatabase.GetLatestRefueling(10)
            .Select(r => new DateMileageDistance(r.Date, r.Mileage, r.DistanceSinceLast));
        
        Assert.That(refuelings, Is.EquivalentTo(expectedList));
    }


    public static IEnumerable<TestCaseData> GetInsertRefuelings()
    {
        var errorList = new DateMileageDistance[]
        {
            (new DateTime(2025, 12, 4), 530, 0),
            (new DateTime(2025, 12, 10), 600, 70),
            (new DateTime(2025, 12, 15), 680, 80),
        };
        
        var refueling = new Refueling() { Date = new DateTime(2025, 12, 3), Mileage = 500 };
        var expectedResult = ServiceResult.SuccessResult();
        var expectedList = new DateMileageDistance[]
        {
            (new DateTime(2025, 12, 3), 500, 0),
            (new DateTime(2025, 12, 4), 530, 30),
            (new DateTime(2025, 12, 10), 600, 70),
            (new DateTime(2025, 12, 15), 680, 80),
        };
        yield return new TestCaseData(refueling, expectedResult, expectedList)
            { TestName = "InsertRefuelings_BeforeAny" };
        
        refueling = new Refueling() { Date = new DateTime(2025, 12, 5), Mileage = 500 };
        expectedResult = ServiceResult.Fail("The mileage of 530 on 04-12-2025 was already higher.");
        yield return new TestCaseData(refueling, expectedResult, errorList)
            { TestName = "InsertRefuelings_ErrorEarlierDateHigherMileage" }; 
        
        refueling = new Refueling() { Date = new DateTime(2025, 12, 9), Mileage = 550 };
        expectedResult = ServiceResult.SuccessResult();
        expectedList = new DateMileageDistance[]
        {
            (new DateTime(2025, 12, 4), 530, 0),
            (new DateTime(2025, 12, 9), 550, 20),
            (new DateTime(2025, 12, 10), 600, 50),
            (new DateTime(2025, 12, 15), 680, 80),
        };
        yield return new TestCaseData(refueling, expectedResult, expectedList)
            { TestName = "InsertRefuelings_InsertInterior" };
        
        refueling = new Refueling() { Date = new DateTime(2025, 12, 9), Mileage = 615 };
        expectedResult = ServiceResult.Fail("The mileage of 600 on 10-12-2025 was still lower.");
        yield return new TestCaseData(refueling, expectedResult, errorList)
            { TestName = "InsertRefuelings_ErrorLaterDateLowerMileage" };
        
        refueling = new Refueling() { Date = new DateTime(2025, 12, 10), Mileage = 615 };
        expectedResult = ServiceResult.SuccessResult();
        expectedList = new DateMileageDistance[]
        {
            (new DateTime(2025, 12, 4), 530, 0),
            (new DateTime(2025, 12, 10), 600, 70),
            (new DateTime(2025, 12, 10), 615, 15),
            (new DateTime(2025, 12, 15), 680, 65),
        };
        yield return new TestCaseData(refueling, expectedResult, expectedList)
            { TestName = "InsertRefuelings_BetweenSameDay" };
        
                
        refueling = new Refueling() { Date = new DateTime(2025, 12, 12), Mileage = 615 };
        expectedResult = ServiceResult.SuccessResult();
        expectedList = new DateMileageDistance[]
        {
            (new DateTime(2025, 12, 4), 530, 0),
            (new DateTime(2025, 12, 10), 600, 70),
            (new DateTime(2025, 12, 12), 615, 15),
            (new DateTime(2025, 12, 15), 680, 65),
        };
        yield return new TestCaseData(refueling, expectedResult, expectedList)
            { TestName = "InsertRefuelings_BetweenDays" };
                
        refueling = new Refueling() { Date = new DateTime(2025, 12, 15), Mileage = 615 };
        expectedResult = ServiceResult.SuccessResult();
        expectedList = new DateMileageDistance[]
        {
            (new DateTime(2025, 12, 4), 530, 0),
            (new DateTime(2025, 12, 10), 600, 70),
            (new DateTime(2025, 12, 15), 615, 15),
            (new DateTime(2025, 12, 15), 680, 65),
        };
        yield return new TestCaseData(refueling, expectedResult, expectedList)
            { TestName = "InsertRefuelings_BetweenDaysNextSameDay" };
        
        refueling = new Refueling() { Date = new DateTime(2025, 12, 20), Mileage = 700 };
        expectedResult = ServiceResult.SuccessResult();
        expectedList = new DateMileageDistance[]
        {
            (new DateTime(2025, 12, 4), 530, 0),
            (new DateTime(2025, 12, 10), 600, 70),
            (new DateTime(2025, 12, 15), 680, 80),
            (new DateTime(2025, 12, 20), 700, 20),
        };
        yield return new TestCaseData(refueling, expectedResult, expectedList)
            { TestName = "InsertRefuelings_After" };
        
        refueling = new Refueling() { Date = new DateTime(2025, 12, 14), Mileage = 700 };
        expectedResult = ServiceResult.Fail("The mileage of 680 on 15-12-2025 was still lower.");
        yield return new TestCaseData(refueling, expectedResult, errorList)
            { TestName = "InsertRefuelings_ErrorLowerMileageLater" };
        
        refueling = new Refueling() { Date = new DateTime(2025, 12, 20), Mileage = 600 };
        expectedResult = ServiceResult.Fail("Unable to insert refueling, mileage already exists.");
        yield return new TestCaseData(refueling, expectedResult, errorList)
            { TestName = "InsertRefuelings_ErrorHigherMileageEarlier" };
    }
    
    [TestCaseSource(nameof(GetInsertRefuelings))]
    public void InsertRefuelings(Refueling insert, ServiceResult expectedResult, DateMileageDistance[] expectedList)
    {
        Assume.That(RefuelingService.Save(new Refueling 
            {  Date = new DateTime(2025, 12, 4), Mileage = 530 }).Success);
        Assume.That(RefuelingService.Save(new Refueling 
            {  Date = new DateTime(2025, 12, 10), Mileage = 600 }).Success);
        Assume.That(RefuelingService.Save(new Refueling 
            {  Date = new DateTime(2025, 12, 15), Mileage = 680 }).Success);
        
        var result = RefuelingService.Save(insert);
        Assert.That(result, Is.EqualTo(expectedResult));

        var refuelings = MileDatabase.GetLatestRefueling(10)
            .Select(r => new DateMileageDistance(r.Date, r.Mileage, r.DistanceSinceLast));
        
        Assert.That(refuelings, Is.EquivalentTo(expectedList));
        
    }
    
    [Test]
    public void InsertRefueling()
    {
        var refueling = new Refueling
        {
            Date = new DateTime(2025, 12, 5),
            Mileage = 555,
            Price = 12.34M,
            Volume = 34.45M,
            VehicleId = 0
        };
        RefuelingService.Save(refueling);

        var retrieve = MileDatabase.GetLatestRefueling(10);
        using (Assert.EnterMultipleScope())
        {
            Assert.That(retrieve, Has.Count.EqualTo(1));
            Assert.That(retrieve.Single().Date, Is.EqualTo(refueling.Date));
            Assert.That(retrieve.Single().Mileage, Is.EqualTo(refueling.Mileage));
            Assert.That(retrieve.Single().Price, Is.EqualTo(refueling.Price));
            Assert.That(retrieve.Single().VehicleId, Is.EqualTo(refueling.VehicleId));
            Assert.That(retrieve.Single().Volume, Is.EqualTo(refueling.Volume));
            Assert.That(retrieve.Single().DistanceSinceLast, Is.Zero);
        }
    }

    [Test]
    public void CrudExistingRefueling()
    {
        var newRefueling = new Refueling { Id = 0 };
        Assert.That(RefuelingService.Insert(new Refueling() { Id = 1 }).Success, Is.False);
        Assert.That(RefuelingService.Insert(newRefueling).Success, Is.True);
        Assert.That(newRefueling.Id, Is.EqualTo(1));
        
        Assert.That(RefuelingService.Update(new Refueling() { Id = 0 }).Success, Is.False);
        Assert.That(RefuelingService.Update(new Refueling() { Id = 1 }).Success, Is.True);
        
        Assert.That(RefuelingService.Delete(new Refueling() { Id = 0 }).Success, Is.False);
        Assert.That(RefuelingService.Delete(new Refueling() { Id = 1 }).Success, Is.True);
    }

    public static IEnumerable<TestCaseData> DeleteSource()
    {
        yield return new TestCaseData(0, new DateMileageDistance[]
        {
            (new DateTime(2025, 12, 4), 520, 0),
            (new DateTime(2025, 12, 5), 535, 15),
            (new DateTime(2025, 12, 6), 539, 4),
            (new DateTime(2025, 12, 6), 546, 7),
            (new DateTime(2025, 12, 6), 582, 36),
            (new DateTime(2025, 12, 7), 600, 18),
            (new DateTime(2025, 12, 7), 630, 30),
        });
        
        yield return new TestCaseData(1, new DateMileageDistance[]
        {
            (new DateTime(2025, 12, 4), 500, 0),
            (new DateTime(2025, 12, 5), 535, 35),
            (new DateTime(2025, 12, 6), 539, 4),
            (new DateTime(2025, 12, 6), 546, 7),
            (new DateTime(2025, 12, 6), 582, 36),
            (new DateTime(2025, 12, 7), 600, 18),
            (new DateTime(2025, 12, 7), 630, 30),
        });
        
        yield return new TestCaseData(2, new DateMileageDistance[]
        {
            (new DateTime(2025, 12, 4), 500, 0),
            (new DateTime(2025, 12, 4), 520, 20),
            (new DateTime(2025, 12, 6), 539, 19),
            (new DateTime(2025, 12, 6), 546, 7),
            (new DateTime(2025, 12, 6), 582, 36),
            (new DateTime(2025, 12, 7), 600, 18),
            (new DateTime(2025, 12, 7), 630, 30),
        });
        
        yield return new TestCaseData(3, new DateMileageDistance[]
        {
            (new DateTime(2025, 12, 4), 500, 0),
            (new DateTime(2025, 12, 4), 520, 20),
            (new DateTime(2025, 12, 5), 535, 15),
            (new DateTime(2025, 12, 6), 546, 11),
            (new DateTime(2025, 12, 6), 582, 36),
            (new DateTime(2025, 12, 7), 600, 18),
            (new DateTime(2025, 12, 7), 630, 30),
        });
        
        yield return new TestCaseData(4, new DateMileageDistance[]
        {
            (new DateTime(2025, 12, 4), 500, 0),
            (new DateTime(2025, 12, 4), 520, 20),
            (new DateTime(2025, 12, 5), 535, 15),
            (new DateTime(2025, 12, 6), 539, 4),
            (new DateTime(2025, 12, 6), 582, 43),
            (new DateTime(2025, 12, 7), 600, 18),
            (new DateTime(2025, 12, 7), 630, 30),
        });
        
        yield return new TestCaseData(5, new DateMileageDistance[]
        {
            (new DateTime(2025, 12, 4), 500, 0),
            (new DateTime(2025, 12, 4), 520, 20),
            (new DateTime(2025, 12, 5), 535, 15),
            (new DateTime(2025, 12, 6), 539, 4),
            (new DateTime(2025, 12, 6), 546, 7),
            (new DateTime(2025, 12, 7), 600, 54),
            (new DateTime(2025, 12, 7), 630, 30),
        });
        
        yield return new TestCaseData(6, new DateMileageDistance[]
        {
            (new DateTime(2025, 12, 4), 500, 0),
            (new DateTime(2025, 12, 4), 520, 20),
            (new DateTime(2025, 12, 5), 535, 15),
            (new DateTime(2025, 12, 6), 539, 4),
            (new DateTime(2025, 12, 6), 546, 7),
            (new DateTime(2025, 12, 6), 582, 36),
            (new DateTime(2025, 12, 7), 630, 48),
        });
        
        yield return new TestCaseData(7, new DateMileageDistance[]
        {
            (new DateTime(2025, 12, 4), 500, 0),
            (new DateTime(2025, 12, 4), 520, 20),
            (new DateTime(2025, 12, 5), 535, 15),
            (new DateTime(2025, 12, 6), 539, 4),
            (new DateTime(2025, 12, 6), 546, 7),
            (new DateTime(2025, 12, 6), 582, 36),
            (new DateTime(2025, 12, 7), 600, 18),
        });
    }
    
    [TestCaseSource(nameof(DeleteSource))]
    public void DeleteRefueling(int index, DateMileageDistance[] expectedRemaining)
    {
        var refuelings = new Refueling[]
        {
            new() { Date = new DateTime(2025, 12, 4), Mileage = 500 },
            new() { Date = new DateTime(2025, 12, 4), Mileage = 520 },
            new() { Date = new DateTime(2025, 12, 5), Mileage = 535 },
            new() { Date = new DateTime(2025, 12, 6), Mileage = 539 },
            new() { Date = new DateTime(2025, 12, 6), Mileage = 546 },
            new() { Date = new DateTime(2025, 12, 6), Mileage = 582 },
            new() { Date = new DateTime(2025, 12, 7), Mileage = 600 },
            new() { Date = new DateTime(2025, 12, 7), Mileage = 630 }
        };
        foreach (var refueling in refuelings)
        {
            Assume.That(RefuelingService.Save(refueling).Success, Is.True);
        }

        RefuelingService.Delete(refuelings[index]);
        
        Assert.That(MileDatabase.GetLatestRefueling(10).Select(r 
            => new DateMileageDistance(r.Date, r.Mileage, r.DistanceSinceLast)), Is.EquivalentTo(expectedRemaining));
    }



    public static IEnumerable<TestCaseData> UpdateRefuelingSource()
    {
        var originalList = new DateMileageDistance[]
        {
            new(new DateTime(2025, 12, 4), 500, 0),
            new(new DateTime(2025, 12, 4), 520, 20),
            new(new DateTime(2025, 12, 5), 535, 15),
            new(new DateTime(2025, 12, 6), 539, 4),
            new(new DateTime(2025, 12, 6), 546, 7),
            new(new DateTime(2025, 12, 6), 582, 36),
            new(new DateTime(2025, 12, 7), 600, 18),
            new(new DateTime(2025, 12, 7), 630, 30)
        };
        
        yield return new TestCaseData(0, 450, new DateTime(2025, 12, 4), ServiceResult.SuccessResult(), new DateMileageDistance[]
        {
            new(new DateTime(2025, 12, 4), 450, 0),
            new(new DateTime(2025, 12, 4), 520, 70),
            new(new DateTime(2025, 12, 5), 535, 15),
            new(new DateTime(2025, 12, 6), 539, 4),
            new(new DateTime(2025, 12, 6), 546, 7),
            new(new DateTime(2025, 12, 6), 582, 36),
            new(new DateTime(2025, 12, 7), 600, 18),
            new(new DateTime(2025, 12, 7), 630, 30)
        });

        yield return new TestCaseData(0, 530, new DateTime(2025, 12, 4), ServiceResult.SuccessResult(), new DateMileageDistance[]
        {
            new(new DateTime(2025, 12, 4), 520, 0),
            new(new DateTime(2025, 12, 4), 530, 10),
            new(new DateTime(2025, 12, 5), 535, 5),
            new(new DateTime(2025, 12, 6), 539, 4),
            new(new DateTime(2025, 12, 6), 546, 7),
            new(new DateTime(2025, 12, 6), 582, 36),
            new(new DateTime(2025, 12, 7), 600, 18),
            new(new DateTime(2025, 12, 7), 630, 30)
        });
        
        yield return new TestCaseData(0, 536, new DateTime(2025, 12, 4), ServiceResult.Fail("The mileage of 535 on 05-12-2025 was still lower."), originalList);
        
        yield return new TestCaseData(0, 536, new DateTime(2025, 12, 5), ServiceResult.SuccessResult(), new DateMileageDistance[]
        {
            new(new DateTime(2025, 12, 4), 520, 0),
            new(new DateTime(2025, 12, 5), 535, 15),
            new(new DateTime(2025, 12, 5), 536, 1),
            new(new DateTime(2025, 12, 6), 539, 3),
            new(new DateTime(2025, 12, 6), 546, 7),
            new(new DateTime(2025, 12, 6), 582, 36),
            new(new DateTime(2025, 12, 7), 600, 18),
            new(new DateTime(2025, 12, 7), 630, 30)
        });
        
        yield return new TestCaseData(1, 530, new DateTime(2025, 12, 4), ServiceResult.SuccessResult(), new DateMileageDistance[]
        {
            new(new DateTime(2025, 12, 4), 500, 0),
            new(new DateTime(2025, 12, 4), 530, 30),
            new(new DateTime(2025, 12, 5), 535, 5),
            new(new DateTime(2025, 12, 6), 539, 4),
            new(new DateTime(2025, 12, 6), 546, 7),
            new(new DateTime(2025, 12, 6), 582, 36),
            new(new DateTime(2025, 12, 7), 600, 18),
            new(new DateTime(2025, 12, 7), 630, 30)
        });
        
        yield return new TestCaseData(1, 480, new DateTime(2025, 12, 4), ServiceResult.SuccessResult(), new DateMileageDistance[]
        {
            new(new DateTime(2025, 12, 4), 480, 0),
            new(new DateTime(2025, 12, 4), 500, 20),
            new(new DateTime(2025, 12, 5), 535, 35),
            new(new DateTime(2025, 12, 6), 539, 4),
            new(new DateTime(2025, 12, 6), 546, 7),
            new(new DateTime(2025, 12, 6), 582, 36),
            new(new DateTime(2025, 12, 7), 600, 18),
            new(new DateTime(2025, 12, 7), 630, 30)
        });
        
        yield return new TestCaseData(1, 480, new DateTime(2025, 12, 4), ServiceResult.SuccessResult(), new DateMileageDistance[]
        {
            new(new DateTime(2025, 12, 4), 480, 0),
            new(new DateTime(2025, 12, 4), 500, 20),
            new(new DateTime(2025, 12, 5), 535, 35),
            new(new DateTime(2025, 12, 6), 539, 4),
            new(new DateTime(2025, 12, 6), 546, 7),
            new(new DateTime(2025, 12, 6), 582, 36),
            new(new DateTime(2025, 12, 7), 600, 18),
            new(new DateTime(2025, 12, 7), 630, 30)
        });
        
        yield return new TestCaseData(2, 510, new DateTime(2025, 12, 5), ServiceResult.Fail("The mileage of 520 on 04-12-2025 was already higher."), originalList);
        
        
        yield return new TestCaseData(2, 536, new DateTime(2025, 12, 5), ServiceResult.SuccessResult(), new DateMileageDistance[]
        {
            new(new DateTime(2025, 12, 4), 500, 0),
            new(new DateTime(2025, 12, 4), 520, 20),
            new(new DateTime(2025, 12, 5), 536, 16),
            new(new DateTime(2025, 12, 6), 539, 3),
            new(new DateTime(2025, 12, 6), 546, 7),
            new(new DateTime(2025, 12, 6), 582, 36),
            new(new DateTime(2025, 12, 7), 600, 18),
            new(new DateTime(2025, 12, 7), 630, 30)
        });
        
        yield return new TestCaseData(2, 590, new DateTime(2025, 12, 7), ServiceResult.SuccessResult(), new DateMileageDistance[]
        {
            new(new DateTime(2025, 12, 4), 500, 0),
            new(new DateTime(2025, 12, 4), 520, 20),
            new(new DateTime(2025, 12, 6), 539, 19),
            new(new DateTime(2025, 12, 6), 546, 7),
            new(new DateTime(2025, 12, 6), 582, 36),
            new(new DateTime(2025, 12, 7), 590, 8),
            new(new DateTime(2025, 12, 7), 600, 10),
            new(new DateTime(2025, 12, 7), 630, 30)
        });
        
        yield return new TestCaseData(7, 680, new DateTime(2025, 12, 7), ServiceResult.SuccessResult(), new DateMileageDistance[]
        {
            new(new DateTime(2025, 12, 4), 500, 0),
            new(new DateTime(2025, 12, 4), 520, 20),
            new(new DateTime(2025, 12, 5), 535, 15),
            new(new DateTime(2025, 12, 6), 539, 4),
            new(new DateTime(2025, 12, 6), 546, 7),
            new(new DateTime(2025, 12, 6), 582, 36),
            new(new DateTime(2025, 12, 7), 600, 18),
            new(new DateTime(2025, 12, 7), 680, 80)
        });
        
        yield return new TestCaseData(7, 600, new DateTime(2025, 12, 7), ServiceResult.Fail("Unable to insert refueling, mileage already exists."), originalList);
    }
    
    
    [TestCaseSource(nameof(UpdateRefuelingSource))]
    public void UpdateRefuelings(int index, int newMileage, DateTime newDate, ServiceResult expectedResult, DateMileageDistance[] expectedList)
    {
        var refuelings = new Refueling[]
        {
            new() { Date = new DateTime(2025, 12, 4), Mileage = 500 },
            new() { Date = new DateTime(2025, 12, 4), Mileage = 520 },
            new() { Date = new DateTime(2025, 12, 5), Mileage = 535 },
            new() { Date = new DateTime(2025, 12, 6), Mileage = 539 },
            new() { Date = new DateTime(2025, 12, 6), Mileage = 546 },
            new() { Date = new DateTime(2025, 12, 6), Mileage = 582 },
            new() { Date = new DateTime(2025, 12, 7), Mileage = 600 },
            new() { Date = new DateTime(2025, 12, 7), Mileage = 630 }
        };
        foreach (var refueling in refuelings)
        {
            Assume.That(RefuelingService.Save(refueling).Success, Is.True);
        }

        var originalMileage = refuelings[index].Mileage;
        var originalDate = refuelings[index].Date;
        refuelings[index].Mileage = newMileage;
        refuelings[index].Date = newDate;
        var result = RefuelingService.Update(refuelings[index]);

        Assert.That(RefuelingService.Get(refuelings[index].Id)!.Mileage, Is.EqualTo(
            expectedResult.Success ? newMileage : originalMileage));
        
        Assert.That(RefuelingService.Get(refuelings[index].Id)!.Date, Is.EqualTo(
            expectedResult.Success ? newDate : originalDate));

        Assert.That(result, Is.EqualTo(expectedResult));
        Assert.That(MileDatabase.GetLatestRefueling(10).Select(r =>
            new DateMileageDistance(r.Date, r.Mileage, r.DistanceSinceLast)), Is.EquivalentTo(expectedList));
    }

    [Test]
    public void TryUpdatingNonExistingRefueling()
    {
        var refuelings = new Refueling[]
        {
            new() { Date = new DateTime(2025, 12, 4), Mileage = 520 },
            new() { Date = new DateTime(2025, 12, 5), Mileage = 535 },
            new() { Date = new DateTime(2025, 12, 6), Mileage = 539 },
        };
        foreach (var refueling in refuelings)
        {
            Assume.That(RefuelingService.Save(refueling).Success, Is.True);
        }

        var result = RefuelingService.Save(new Refueling { Id = 5, Mileage = 580, Date = new DateTime(2025, 12, 8) });
        Assert.That(result.Success, Is.False);
        Assert.That(result.Error, Is.EqualTo("Unable to update refueling 5. Refueling does not exist."));
    }
    
}