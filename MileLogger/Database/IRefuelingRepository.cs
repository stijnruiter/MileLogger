using MileLogger.DataModel;

namespace MileLogger.Database;

public interface IRefuelingRepository : IGetEntity<Refueling>
{
    void BeginTransaction();
    bool MileageExists(Refueling refueling);
    Refueling? GetNextRefueling(Refueling oldRefueling);
    Refueling? GetPreviousRefueling(Refueling oldRefueling);
    ServiceResult InsertRefueling(Refueling refueling);
    ServiceResult UpdateRefueling(Refueling oldNext);
    ServiceResult DeleteRefueling(Refueling refueling);
    void Commit();
    void Rollback();
}