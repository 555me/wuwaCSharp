using System;
using Aki.Protocol;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/AI/BehaviorTree/Task/TsTaskFindPositionInRange.TsTaskFindPositionInRange_C")]
public class TsTaskFindPositionInRange : TsTaskAbortImmediatelyBase, IUnrealUObject, IUnrealObject
{
	private const float PI = 3.14f;

	private bool IsInitTsVariables;

	private string TsRangeCenterKey = "";

	private float TsRangeRadius;

	private string TsBlackboardKey = "";

	private Vector? RangeCenter;

	public new const string __ObjectPath = "/Game/Aki/TypeScript/Game/AI/BehaviorTree/Task/TsTaskFindPositionInRange.TsTaskFindPositionInRange_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static int __PropertyOffset_RangeCenterKey;

	private static int __PropertyOffset_RangeRadius;

	private static int __PropertyOffset_BlackboardKey;

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe string RangeCenterKey
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_RangeCenterKey));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_RangeCenterKey), value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float RangeRadius
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_RangeRadius);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_RangeRadius) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe string BlackboardKey
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_BlackboardKey));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_BlackboardKey), value);
		}
	}

	private void InitTsVariables()
	{
		if (!IsInitTsVariables || GlobalData.IsPlayInEditor)
		{
			IsInitTsVariables = true;
			TsRangeCenterKey = RangeCenterKey;
			TsRangeRadius = RangeRadius;
			TsBlackboardKey = BlackboardKey;
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe override void ReceiveExecuteAI(AAIController? ownerController, APawn? controlledPawn)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsTaskFindPositionInRange) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("ReceiveExecuteAI"), StaticClass(), ref num, ref num2))
		{
			ReceiveExecuteAI_Implementation(ownerController, controlledPawn);
			return;
		}
		__ReceiveExecuteAI_FunctionParams* ptr = (__ReceiveExecuteAI_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		((__ReceiveExecuteAI_FunctionParams)ptr).OwnerController = ((ownerController != null) ? ((UnrealObject)ownerController).NativePtr : 0);
		((__ReceiveExecuteAI_FunctionParams)ptr).ControlledPawn = ((controlledPawn != null) ? ((UnrealObject)controlledPawn).NativePtr : 0);
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
	}

	protected virtual void ReceiveExecuteAI_Implementation(AAIController? ownerController, APawn? controlledPawn)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		InitTsVariables();
		AiController aiController = (ownerController as TsAiController)?.AiController;
		if (aiController == null)
		{
			Log instance = Log.Instance;
			UClassStackOnlyPtr val = ((UnrealUObject)ownerController).GetClass();
			(string, object) reference = ("Type", val.GetName());
			instance.Error((ELogModule)27, (ELogAuthor)6, "错误的Controller类型", new ReadOnlySpan<(string, object)>(in reference));
			((UBTTask_BlueprintBase)this).FinishExecute(false);
			return;
		}
		CharacterActorComponent charActorComp = aiController.CharActorComp;
		if (charActorComp == null || !((EntityComponent)charActorComp).Valid)
		{
			((UBTTask_BlueprintBase)this).FinishExecute(false);
			return;
		}
		Entity entity = ((EntityComponent)charActorComp).Entity;
		int id = ((ObjectBase)entity).Id;
		if (!string.IsNullOrEmpty(TsRangeCenterKey))
		{
			Vector vectorValueByEntity = BlackboardController.Instance.GetVectorValueByEntity(id, TsRangeCenterKey);
			if (vectorValueByEntity == null)
			{
				Log.Instance.Error((ELogModule)27, (ELogAuthor)30, "不存在BlackboardKey", new ReadOnlySpan<(string, object)>(("Key", (object)TsRangeCenterKey)));
				((UBTTask_BlueprintBase)this).FinishExecute(false);
				return;
			}
			RangeCenter = Vector.Create((IVector)(object)vectorValueByEntity);
		}
		else
		{
			Vector initLocation = entity.GetComponent<CreatureDataComponent>().GetInitLocation();
			RangeCenter = Vector.Create((double)initLocation.X, (double)initLocation.Y, (double)initLocation.Z);
		}
		Vector val2 = Vector.Create();
		(float, float) tuple = RandomPointInCircle(TsRangeRadius);
		val2.X = RangeCenter.X + (double)tuple.Item1;
		val2.Y = RangeCenter.Y + (double)tuple.Item2;
		BlackboardController.Instance.SetVectorValueByEntity(id, TsBlackboardKey, (float)val2.X, (float)val2.Y, (float)val2.Z);
		((UBTTask_BlueprintBase)this).FinishExecute(true);
	}

	private (float X, float Y) RandomPointInCircle(float radius)
	{
		if (radius <= 0f)
		{
			return (X: 0f, Y: 0f);
		}
		double randomRange = MathUtils.Instance.GetRandomRange(0.0, (double)(radius * radius));
		double randomRange2 = MathUtils.Instance.GetRandomRange(0.0, 6.28000020980835);
		double num = Math.Sqrt(randomRange);
		return (X: (float)(num * Math.Cos(randomRange2)), Y: (float)(num * Math.Sin(randomRange2)));
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/AI/BehaviorTree/Task/TsTaskFindPositionInRange.TsTaskFindPositionInRange_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public TsTaskFindPositionInRange()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public TsTaskFindPositionInRange(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected TsTaskFindPositionInRange(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}

	protected unsafe virtual void __CPPCALL_ReceiveExecuteAI_Implementation(__ReceiveExecuteAI_FunctionParams* __Params)
	{
		AAIController orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<AAIController>(((__ReceiveExecuteAI_FunctionParams)__Params).OwnerController);
		APawn orCreateUObjectByNativePointer2 = BuiltinUtils.GetOrCreateUObjectByNativePointer<APawn>(((__ReceiveExecuteAI_FunctionParams)__Params).ControlledPawn);
		ReceiveExecuteAI_Implementation(orCreateUObjectByNativePointer, orCreateUObjectByNativePointer2);
	}
}
