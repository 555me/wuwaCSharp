using System;
using AkiClient.Game.Aki.Data.Level.KeepFollowing;
using CSharpScript.Game;
using CSharpScript.Game.LevelGamePlay;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/AI/BehaviorTree/Task/Custom/TsTaskKeepFollowingGuideSpline.TsTaskKeepFollowingGuideSpline_C")]
public class TsTaskKeepFollowingGuideSpline : TsTaskAbortImmediatelyBase, IUnrealUObject, IUnrealObject
{
	private bool IsInitTsVariables;

	private string TsDataAssetPath = "";

	public int TsSplinePbdataId;

	public int TsWaitingRange;

	private bool TsSingleLane;

	private bool HasStarted;

	private BaseMoveComponent? MoveComp;

	public new const string __ObjectPath = "/Game/Aki/TypeScript/Game/AI/BehaviorTree/Task/Custom/TsTaskKeepFollowingGuideSpline.TsTaskKeepFollowingGuideSpline_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static int __PropertyOffset_DataAssetPath;

	private TSoftObjectPtr<BP_KeepFollowingConfig_C>? _DataAssetPath;

	private static int __PropertyOffset_SplinePbdataId;

	private static int __PropertyOffset_WaitingRange;

	private static int __PropertyOffset_SingleLane;

	[UProperty(/*Could not decode attribute arguments.*/)]
	public TSoftObjectPtr<BP_KeepFollowingConfig_C> DataAssetPath
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _DataAssetPath ?? (_DataAssetPath = new TSoftObjectPtr<BP_KeepFollowingConfig_C>(((UnrealObject)this).NativePtr + __PropertyOffset_DataAssetPath, (UnrealObject)(object)this));
		}
		set
		{
			FSoftObjectPtr.NativeCopy((value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, ((UnrealObject)this).NativePtr + __PropertyOffset_DataAssetPath, 1);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe int SplinePbdataId
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_SplinePbdataId);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_SplinePbdataId) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe int WaitingRange
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_WaitingRange);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_WaitingRange) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool SingleLane
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_SingleLane);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_SingleLane) = value;
		}
	}

	private void InitTsVariables()
	{
		if (!IsInitTsVariables || GlobalData.IsPlayInEditor)
		{
			IsInitTsVariables = true;
			TSoftObjectPtr<BP_KeepFollowingConfig_C> dataAssetPath = DataAssetPath;
			TsDataAssetPath = ((dataAssetPath != null) ? ((FSoftObjectPtr)dataAssetPath).ToAssetPathName() : null) ?? "";
			TsSplinePbdataId = SplinePbdataId;
			TsWaitingRange = WaitingRange;
			TsSingleLane = SingleLane;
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
		if (((object)this).GetType() == typeof(TsTaskKeepFollowingGuideSpline) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("ReceiveExecuteAI"), StaticClass(), ref num, ref num2))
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
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		InitTsVariables();
		AiController aiController = (ownerController as TsAiController)?.AiController;
		if (aiController == null)
		{
			Log instance = Log.Instance;
			object obj;
			if (ownerController == null)
			{
				obj = null;
			}
			else
			{
				UClassStackOnlyPtr val = ((UnrealUObject)ownerController).GetClass();
				obj = val.GetName();
			}
			if (obj == null)
			{
				obj = "Unknown";
			}
			(string, object) reference = ("Type", obj);
			instance.Error((ELogModule)27, (ELogAuthor)43, "错误的Controller类型 ", new ReadOnlySpan<(string, object)>(in reference));
			((UBTTask_BlueprintBase)this).FinishExecute(false);
			return;
		}
		string tsDataAssetPath = TsDataAssetPath;
		if (string.IsNullOrEmpty(tsDataAssetPath))
		{
			Log.Instance.Warn((ELogModule)27, (ELogAuthor)43, "DataAssetPath为空，无法启动持续跟随", default(ReadOnlySpan<(string, object)>));
			((UBTTask_BlueprintBase)this).FinishExecute(false);
			return;
		}
		CharacterActorComponent characterActorComponent = Global.BaseCharacter?.CharacterActorComponent;
		if (characterActorComponent == null)
		{
			Log.Instance.Warn((ELogModule)27, (ELogAuthor)43, "不存在玩家CharacterActorComponent，无法启动持续跟随", default(ReadOnlySpan<(string, object)>));
			((UBTTask_BlueprintBase)this).FinishExecute(false);
			return;
		}
		CharacterActorComponent? charActorComp = aiController.CharActorComp;
		object moveComp;
		if (charActorComp == null)
		{
			moveComp = null;
		}
		else
		{
			Entity entity = ((EntityComponent)charActorComp).Entity;
			moveComp = ((entity != null) ? entity.GetComponent<BaseMoveComponent>() : null);
		}
		MoveComp = (BaseMoveComponent?)moveComp;
		MoveToLocationController moveToLocationController = MoveComp?.MoveController;
		if (moveToLocationController == null)
		{
			Log.Instance.Warn((ELogModule)27, (ELogAuthor)43, "MoveController无效，无法启动持续跟随", default(ReadOnlySpan<(string, object)>));
			((UBTTask_BlueprintBase)this).FinishExecute(false);
		}
		else
		{
			if (HasStarted)
			{
				return;
			}
			HasStarted = true;
			moveToLocationController.StartSplineKeepFollowingWithDataAssetPath(characterActorComponent, tsDataAssetPath, new SplineDistanceParams(TsSplinePbdataId, 0f, 0f, TsWaitingRange, TsSingleLane), (ELevelEventState _) =>
			{
				if (HasStarted)
				{
					HasStarted = false;
					((UBTTask_BlueprintBase)this).FinishExecute(true);
				}
			});
		}
	}

	protected override void OnClear()
	{
		if (HasStarted)
		{
			HasStarted = false;
			MoveComp?.MoveController?.StopKeepHoldingHands();
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/AI/BehaviorTree/Task/Custom/TsTaskKeepFollowingGuideSpline.TsTaskKeepFollowingGuideSpline_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public TsTaskKeepFollowingGuideSpline()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public TsTaskKeepFollowingGuideSpline(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected TsTaskKeepFollowingGuideSpline(nint NativeObjectPtr)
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
