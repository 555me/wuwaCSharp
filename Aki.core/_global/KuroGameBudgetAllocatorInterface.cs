using System;
using System.Runtime.InteropServices;
using UnrealEngine;

public static class KuroGameBudgetAllocatorInterface
{
	public static void OnObjectUpdate(nint gcHandlePtr, float deltaSeconds, int deltaFrames, float distance)
	{
		if (GCHandle.FromIntPtr(gcHandlePtr).Target is IGameBudgetManagedObject gameBudgetManagedObject)
		{
			gameBudgetManagedObject.ScheduledTick(deltaSeconds, deltaFrames, distance);
		}
	}

	public static void OnObjectLateUpdate(nint gcHandlePtr, float deltaSeconds, int deltaFrames, float distance)
	{
		if (GCHandle.FromIntPtr(gcHandlePtr).Target is IGameBudgetManagedObject gameBudgetManagedObject)
		{
			gameBudgetManagedObject.ScheduledAfterTick(deltaSeconds, deltaFrames, distance);
		}
	}

	public static void OnObjectEnabledChange(nint gcHandlePtr, bool enable, float distance)
	{
		if (GCHandle.FromIntPtr(gcHandlePtr).Target is IGameBudgetManagedObject gameBudgetManagedObject)
		{
			gameBudgetManagedObject.OnEnabledChange(enable, distance);
		}
	}

	public static void OnObjectWasRecentlyRenderedChange(nint gcHandlePtr, bool wasRecentlyRendered)
	{
		if (GCHandle.FromIntPtr(gcHandlePtr).Target is IGameBudgetManagedObject gameBudgetManagedObject)
		{
			gameBudgetManagedObject.OnWasRecentlyRenderedOnScreenChange(wasRecentlyRendered);
		}
	}

	public unsafe static void ObjectLocationProxyFunction(nint gcHandlePtr, void* inLocationPtr)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		if (GCHandle.FromIntPtr(gcHandlePtr).Target is IGameBudgetManagedObject gameBudgetManagedObject)
		{
			Nullable val = gameBudgetManagedObject.LocationProxyFunction();
			if (val.HasValue)
			{
				((FVectorDouble)inLocationPtr).X = val.Value.X;
				((FVectorDouble)inLocationPtr).Y = val.Value.Y;
				((FVectorDouble)inLocationPtr).Z = val.Value.Z;
			}
		}
	}

	public unsafe static void OnceTaskIsEmptyFunction(void* inGroupIdPtr, void** inResultPtr)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		IGameBudgetOnceTaskGroup onceTaskGroupById = GameBudgetInterfaceController.Instance.GetOnceTaskGroupById((FName)(*inGroupIdPtr));
		if (onceTaskGroupById != null)
		{
			*(bool*)(*inResultPtr) = onceTaskGroupById.IsEmpty();
		}
	}

	public unsafe static void OnceTaskConsumeFunction(void* inGroupIdPtr)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		GameBudgetInterfaceController.Instance.GetOnceTaskGroupById((FName)(*inGroupIdPtr))?.Consume();
	}
}
