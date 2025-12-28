using System.Linq;
using MileLogger.Database;
using MileLogger.DataModel;
using MileLogger.Service;
using NUnit.Framework;

namespace MileLoggerTests;

[TestFixture]
public class VehicleServiceTests
{
    private MileDatabase MileDatabase { get; set; }
    private VehicleService VehicleService { get; set; }
    private RefuelingService RefuelingService { get; set; }
    
    [SetUp]
    public void SetupService()
    {
        MileDatabase = new MileDatabase(":memory:");
        VehicleService = new VehicleService(MileDatabase);
        RefuelingService = new RefuelingService(MileDatabase);
    }
    
    [Test]
    public void BasicVehicleOperations()
    {
        var vehicle = new Vehicle { LicensePlate = "1234567890", Nickname = "Test" };

        Assert.That(vehicle.Id, Is.EqualTo(0));
        Assert.That(VehicleService.Save(vehicle).Success);
        Assert.That(vehicle.Id, Is.EqualTo(1));
        Assert.That(VehicleService.Get(vehicle.Id)!.Nickname, Is.EqualTo("Test"));

        vehicle.Nickname = "Testing";
        Assert.That(VehicleService.Save(vehicle).Success);
        Assert.That(vehicle.Id, Is.EqualTo(1));
        Assert.That(VehicleService.Get(vehicle.Id)!.Nickname, Is.EqualTo("Testing"));
        
        Assert.That(VehicleService.Delete(vehicle).Success);
        Assert.That(VehicleService.Get(vehicle.Id), Is.Null);
    }

    [Test]
    public void DeleteInvalidVehicle()
    {
        var vehicle = new Vehicle { LicensePlate = "1234567890", Nickname = "Test" };
        Assume.That(VehicleService.Save(vehicle).Success);
        
        Assert.That(VehicleService.Delete(new Vehicle(){Id = 0}), Is.EqualTo(ServiceResult.Fail("Unable to update vehicle, id must be positive.")));
        Assert.That(VehicleService.Delete(new Vehicle(){Id = 2}), Is.EqualTo(ServiceResult.Fail("Unable to delete vehicle, result: 0")));
        Assert.That(VehicleService.Delete(new Vehicle(){Id = 1}), Is.EqualTo(ServiceResult.SuccessResult()));
        
    }

    [Test]
    public void AddRefuelingsForVehicle()
    {
        var vehicle1 = new Vehicle { LicensePlate = "1234567890", Nickname = "Test" };
        var vehicle2 = new Vehicle { LicensePlate = "1234567890", Nickname = "Test2" };
        Assert.That(VehicleService.Save(vehicle1).Success);
        Assert.That(VehicleService.Save(vehicle2).Success);
        
        Assert.That(VehicleService.GetAllVehicles().Select(v => v.Nickname), Is.EquivalentTo(["Test", "Test2"]));
    
        Assert.That(RefuelingService.Save(new Refueling(){ VehicleId = vehicle1.Id, Mileage = 1}).Success);
        Assert.That(RefuelingService.Save(new Refueling(){ VehicleId = vehicle1.Id, Mileage = 2}).Success);
        Assert.That(RefuelingService.Save(new Refueling(){ VehicleId = vehicle1.Id, Mileage = 3}).Success);
        
        Assert.That(RefuelingService.Save(new Refueling(){ VehicleId = vehicle2.Id, Mileage = 1}).Success);
        Assert.That(RefuelingService.Save(new Refueling(){ VehicleId = vehicle2.Id, Mileage = 2}).Success);
        
        Assert.That(VehicleService.CountRefuelingFor(vehicle1), Is.EqualTo(3));
        Assert.That(VehicleService.CountRefuelingFor(vehicle2), Is.EqualTo(2));
        
        Assert.That(VehicleService.Delete(vehicle1).Success);
        
        Assert.That(VehicleService.CountRefuelingFor(vehicle1), Is.EqualTo(0));
        Assert.That(VehicleService.CountRefuelingFor(vehicle2), Is.EqualTo(2));
        
        Assert.That(VehicleService.GetAllVehicles().Select(v => v.Nickname), Is.EquivalentTo(["Test2"]));
        
        
    }
}