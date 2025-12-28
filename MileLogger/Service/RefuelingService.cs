using System;
using System.Diagnostics;
using MileLogger.Database;
using MileLogger.DataModel;

namespace MileLogger.Service;

public class RefuelingService(IRefuelingRepository mileDatabase) : IGetEntity<Refueling>
{
    public ServiceResult Save(Refueling refueling)
    {
        if (refueling.Id == 0)
            return Insert(refueling);

        return Update(refueling);
    }

    public ServiceResult Insert(Refueling refueling)
    {
        try
        {
            mileDatabase.BeginTransaction();

            if (refueling.Id > 0)
                return ServiceResult.Fail("Unable to insert refueling with non-zero id.");

            if (mileDatabase.MileageExists(refueling))
                return ServiceResult.Fail("Unable to insert refueling, mileage already exists.");

            var next = mileDatabase.GetNextRefueling(refueling);
            var prev = mileDatabase.GetPreviousRefueling(refueling);

            if (prev is null)
            {
                refueling.DistanceSinceLast = 0;
            }
            else
            {
                if (prev.Mileage >= refueling.Mileage)
                    return ServiceResult.Fail(
                        $"The mileage of {prev.Mileage} on {prev.Date.Date:dd-MM-yyyy} was already higher.");
                
                refueling.DistanceSinceLast = refueling.Mileage - prev.Mileage;
            }
            
            var insertResult = mileDatabase.InsertRefueling(refueling);
            if (!insertResult.Success)
                return insertResult;

            if (next is not null)
            {
                if (next.Mileage <= refueling.Mileage)
                    return ServiceResult.Fail(
                        $"The mileage of {next.Mileage} on {next.Date.Date:dd-MM-yyyy} was still lower.");
                next.DistanceSinceLast = next.Mileage - refueling.Mileage;
                mileDatabase.UpdateRefueling(next);
            }

            mileDatabase.Commit();
            return ServiceResult.SuccessResult();
        }
        catch (Exception e)
        {
            return ServiceResult.Fail(e.ToString());
        }
        finally
        {
            mileDatabase.Rollback();
        }
    }

    
    public ServiceResult Update(Refueling refueling)
    {
        try
        {
            mileDatabase.BeginTransaction();
            if (refueling.Id <= 0)
                return ServiceResult.Fail(
                    $"Unable to insert refueling, refueling must be non-zero, but was {refueling.Id}");

            if (mileDatabase.MileageExists(refueling))
                return ServiceResult.Fail($"Unable to insert refueling, mileage already exists.");

            if (mileDatabase.Get(refueling.Id) is not { } oldRefueling)
                return ServiceResult.Fail($"Unable to update refueling {refueling.Id}. Refueling does not exist.");

            if (mileDatabase.GetNextRefueling(oldRefueling) is { } oldNext)
            {
                var oldPrev = mileDatabase.GetPreviousRefueling(oldRefueling);
                oldNext.DistanceSinceLast = oldPrev is null ? 0 : oldNext.Mileage - oldPrev.Mileage;
                var updateResult = mileDatabase.UpdateRefueling(oldNext);
                if (!updateResult.Success)
                    return updateResult;
            }


            var newPrev = mileDatabase.GetPreviousRefueling(refueling);
            if (newPrev is null)
            {
                refueling.DistanceSinceLast = 0;
            }
            else
            {
                if (newPrev.Mileage >= refueling.Mileage)
                    return ServiceResult.Fail(
                        $"The mileage of {newPrev.Mileage} on {newPrev.Date.Date:dd-MM-yyyy} was already higher.");
                refueling.DistanceSinceLast = refueling.Mileage - newPrev.Mileage;
            }

            refueling.DistanceSinceLast = newPrev == null ? 0 : refueling.Mileage - newPrev.Mileage;
            var updateRefueling = mileDatabase.UpdateRefueling(refueling);
            if (!updateRefueling.Success)
                return updateRefueling;

            if (mileDatabase.GetNextRefueling(refueling) is { } newNext)
            {
                if (newNext.Mileage <= refueling.Mileage)
                    return ServiceResult.Fail(
                        $"The mileage of {newNext.Mileage} on {newNext.Date.Date:dd-MM-yyyy} was still lower.");

                newNext.DistanceSinceLast = newNext.Mileage - refueling.Mileage;
                newNext.Updated = DateTime.Now;
                var result = mileDatabase.UpdateRefueling(newNext);
                if (!result.Success)
                    return result;
            }

            mileDatabase.Commit();
            return ServiceResult.SuccessResult();
        }
        catch (Exception e)
        {
            Trace.TraceError(e.ToString());
            mileDatabase.Rollback();
            return ServiceResult.Fail(e.ToString());
        }
        finally
        {
            mileDatabase.Rollback();
        }
    }

    public ServiceResult Delete(Refueling refueling)
    {
        try
        {
            mileDatabase.BeginTransaction();

            var saveResult = mileDatabase.DeleteRefueling(refueling);
            if (!saveResult.Success)
                return saveResult;
            
            if (mileDatabase.GetNextRefueling(refueling) is {} next)
            {
                var prev = mileDatabase.GetPreviousRefueling(refueling);
                next.DistanceSinceLast = prev is null ? 0 : next.Mileage - prev.Mileage;
                
                var updateResult = mileDatabase.UpdateRefueling(next);
                if (!updateResult.Success)
                    return updateResult;
            }
            mileDatabase.Commit();
            return ServiceResult.SuccessResult();
        }
        catch (Exception e)
        {
            Trace.TraceError(e.ToString());
            mileDatabase.Rollback();
            return ServiceResult.Fail(e.ToString());
        }
        finally
        {
            mileDatabase.Rollback();
        }
    }

    public Refueling? Get(int id) => mileDatabase.Get(id);
}

