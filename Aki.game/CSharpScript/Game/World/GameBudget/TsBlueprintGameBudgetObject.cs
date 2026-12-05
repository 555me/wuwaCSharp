using System;
using System.Runtime.InteropServices;
using UnrealEngine;
using UnrealEngine.Utils;

namespace CSharpScript.Game.World.GameBudget;

public class TsBlueprintGameBudgetObject : IGameBudgetManagedObject
{
	public AActor Actor;

	private readonly bool ScheduledTickMethod;

	private bool HasRegister;

	private GCHandle GameBudgetGCHandle;

	private static readonly FName ScheduledTickName = new FName("ScheduledTick");

	public bool HasScheduledAfterTick => false;

	public bool HasOnEnabledChange => false;

	public bool HasOnWasRecentlyRenderedOnScreenChange => false;

	public bool HasLocationProxyFunction => false;

	public TsBlueprintGameBudgetObject(AActor actor)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		Actor = actor;
		int num = default;
		nint uFunctionPtrAndSize = UnrealReflectionUtils.GetUFunctionPtrAndSize(((UnrealObject)actor).NativePtr, ScheduledTickName, ref num);
		ScheduledTickMethod = uFunctionPtrAndSize != 0 && num >= 4;
	}

	public bool HasScheduledTickMethod()
	{
		return ScheduledTickMethod;
	}

	public uint RegisterTick(TsGameBudgetGroupConfigCache groupConfig)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		if (HasRegister)
		{
			return 0u;
		}
		HasRegister = true;
		if (!GameBudgetGCHandle.IsAllocated)
		{
			GameBudgetGCHandle = GCHandle.Alloc(this, GCHandleType.Normal);
		}
		return GameBudgetInterfaceController.Instance.RegisterTick(((TsGameBudgetGroupConfig)groupConfig).GroupName, ((TsGameBudgetGroupConfig)groupConfig).SignificanceGroup, (IGameBudgetManagedObject)(object)this, Actor, true, true, true, true);
	}

	public void UnregisterTick()
	{
		if (HasRegister)
		{
			HasRegister = false;
			GameBudgetInterfaceController.Instance.UnregisterTick((IGameBudgetManagedObject)(object)this);
			if (GameBudgetGCHandle.IsAllocated)
			{
				GameBudgetGCHandle.Free();
			}
		}
	}

	public unsafe void ScheduledTick(float deltaSeconds, int deltaFrames, float distance)
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		AActor actor = Actor;
		if (actor == null || !((UnrealObject)actor).IsValid())
		{
			Log.Instance.Error((ELogModule)23, (ELogAuthor)37, "TsBlueprintGameBudgetObject Tick Invalid Actor", default(ReadOnlySpan<(string, object)>));
			UnregisterTick();
		}
		else if (ScheduledTickMethod)
		{
			int num = default;
			nint uFunctionPtrAndSizeChecked = UnrealReflectionUtils.GetUFunctionPtrAndSizeChecked(((UnrealObject)Actor).NativePtr, ScheduledTickName, ref num);
			byte* ptr = (ptr = (byte*)(((long)stackalloc byte[(int)(uint)((num != 0) ? (num + 15) : 0)] + 15L) & -16));
			UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(uFunctionPtrAndSizeChecked), (void*)ptr, 1);
			*(float*)ptr = deltaSeconds;
			UnrealReflectionUtils.CallUFunction(((UnrealObject)Actor).NativePtr, uFunctionPtrAndSizeChecked, (void*)ptr);
			UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(uFunctionPtrAndSizeChecked), (void*)ptr, 1);
		}
	}

	void IGameBudgetManagedObject.ScheduledAfterTick(float deltaSeconds, int deltaFrames, float distance)
	{
	}

	void IGameBudgetManagedObject.OnEnabledChange(bool enable, float distance)
	{
	}

	void IGameBudgetManagedObject.OnWasRecentlyRenderedOnScreenChange(bool wasRecentlyRenderedOnScreen)
	{
	}

	Nullable IGameBudgetManagedObject.LocationProxyFunction()
	{
		return null;
	}

	public GCHandle GetGCHandle()
	{
		return GameBudgetGCHandle;
	}

	static TsBlueprintGameBudgetObject()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
	}
}
