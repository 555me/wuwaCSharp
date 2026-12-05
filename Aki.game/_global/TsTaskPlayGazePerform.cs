using System;
using CSharpScript.Game;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/AI/BehaviorTree/Task/TsTaskPlayGazePerform.TsTaskPlayGazePerform_C")]
public class TsTaskPlayGazePerform : TsTaskAbortImmediatelyBase, IUnrealUObject, IUnrealObject
{
	private const float TURN_PERFORM_ANGLE_THRESHOLD = 90f;

	private bool IsInitTsVariables;

	private string TsPerceptionMontage = "";

	private string TsTurnPerformLeft90 = "";

	private string TsTurnPerformLeft180 = "";

	private string TsTurnPerformRight90 = "";

	private string TsTurnPerformRight180 = "";

	private CharacterCustomActionComponent? CustomActionComp;

	private CharacterActorComponent? AiActorComp;

	private bool IsTaskRunning;

	private Vector? EndForward;

	public new const string __ObjectPath = "/Game/Aki/TypeScript/Game/AI/BehaviorTree/Task/TsTaskPlayGazePerform.TsTaskPlayGazePerform_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static int __PropertyOffset_PerceptionMontage;

	private TSoftObjectPtr<UAnimMontage>? _PerceptionMontage;

	private static int __PropertyOffset_TurnPerformLeft90;

	private TSoftObjectPtr<UAnimMontage>? _TurnPerformLeft90;

	private static int __PropertyOffset_TurnPerformLeft180;

	private TSoftObjectPtr<UAnimMontage>? _TurnPerformLeft180;

	private static int __PropertyOffset_TurnPerformRight90;

	private TSoftObjectPtr<UAnimMontage>? _TurnPerformRight90;

	private static int __PropertyOffset_TurnPerformRight180;

	private TSoftObjectPtr<UAnimMontage>? _TurnPerformRight180;

	[UProperty(/*Could not decode attribute arguments.*/)]
	public TSoftObjectPtr<UAnimMontage> PerceptionMontage
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _PerceptionMontage ?? (_PerceptionMontage = new TSoftObjectPtr<UAnimMontage>(((UnrealObject)this).NativePtr + __PropertyOffset_PerceptionMontage, (UnrealObject)(object)this));
		}
		set
		{
			FSoftObjectPtr.NativeCopy((value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, ((UnrealObject)this).NativePtr + __PropertyOffset_PerceptionMontage, 1);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public TSoftObjectPtr<UAnimMontage> TurnPerformLeft90
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _TurnPerformLeft90 ?? (_TurnPerformLeft90 = new TSoftObjectPtr<UAnimMontage>(((UnrealObject)this).NativePtr + __PropertyOffset_TurnPerformLeft90, (UnrealObject)(object)this));
		}
		set
		{
			FSoftObjectPtr.NativeCopy((value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, ((UnrealObject)this).NativePtr + __PropertyOffset_TurnPerformLeft90, 1);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public TSoftObjectPtr<UAnimMontage> TurnPerformLeft180
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _TurnPerformLeft180 ?? (_TurnPerformLeft180 = new TSoftObjectPtr<UAnimMontage>(((UnrealObject)this).NativePtr + __PropertyOffset_TurnPerformLeft180, (UnrealObject)(object)this));
		}
		set
		{
			FSoftObjectPtr.NativeCopy((value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, ((UnrealObject)this).NativePtr + __PropertyOffset_TurnPerformLeft180, 1);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public TSoftObjectPtr<UAnimMontage> TurnPerformRight90
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _TurnPerformRight90 ?? (_TurnPerformRight90 = new TSoftObjectPtr<UAnimMontage>(((UnrealObject)this).NativePtr + __PropertyOffset_TurnPerformRight90, (UnrealObject)(object)this));
		}
		set
		{
			FSoftObjectPtr.NativeCopy((value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, ((UnrealObject)this).NativePtr + __PropertyOffset_TurnPerformRight90, 1);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public TSoftObjectPtr<UAnimMontage> TurnPerformRight180
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _TurnPerformRight180 ?? (_TurnPerformRight180 = new TSoftObjectPtr<UAnimMontage>(((UnrealObject)this).NativePtr + __PropertyOffset_TurnPerformRight180, (UnrealObject)(object)this));
		}
		set
		{
			FSoftObjectPtr.NativeCopy((value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, ((UnrealObject)this).NativePtr + __PropertyOffset_TurnPerformRight180, 1);
		}
	}

	private void InitTsVariables()
	{
		if (!IsInitTsVariables || GlobalData.IsPlayInEditor)
		{
			IsInitTsVariables = true;
			TSoftObjectPtr<UAnimMontage> perceptionMontage = PerceptionMontage;
			TsPerceptionMontage = ((perceptionMontage != null) ? ((FSoftObjectPtr)perceptionMontage).ToAssetPathName() : null) ?? "";
			TSoftObjectPtr<UAnimMontage> turnPerformLeft = TurnPerformLeft90;
			TsTurnPerformLeft90 = ((turnPerformLeft != null) ? ((FSoftObjectPtr)turnPerformLeft).ToAssetPathName() : null) ?? "";
			TSoftObjectPtr<UAnimMontage> turnPerformLeft2 = TurnPerformLeft180;
			TsTurnPerformLeft180 = ((turnPerformLeft2 != null) ? ((FSoftObjectPtr)turnPerformLeft2).ToAssetPathName() : null) ?? "";
			TSoftObjectPtr<UAnimMontage> turnPerformRight = TurnPerformRight90;
			TsTurnPerformRight90 = ((turnPerformRight != null) ? ((FSoftObjectPtr)turnPerformRight).ToAssetPathName() : null) ?? "";
			TSoftObjectPtr<UAnimMontage> turnPerformRight2 = TurnPerformRight180;
			TsTurnPerformRight180 = ((turnPerformRight2 != null) ? ((FSoftObjectPtr)turnPerformRight2).ToAssetPathName() : null) ?? "";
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
		if (((object)this).GetType() == typeof(TsTaskPlayGazePerform) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("ReceiveExecuteAI"), StaticClass(), ref num, ref num2))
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
		InitTsVariables();
		AiController aiController = GetAiController(ownerController);
		if (aiController == null)
		{
			LogInvalidController(ownerController);
			Finish(bSuccess: false);
			return;
		}
		CharacterActorComponent charActorComp = aiController.CharActorComp;
		Entity val = ((charActorComp != null) ? ((EntityComponent)charActorComp).Entity : null);
		if (charActorComp == null || !((EntityComponent)charActorComp).Valid || val == null)
		{
			Finish(bSuccess: false);
			return;
		}
		CharacterCustomActionComponent component = val.GetComponent<CharacterCustomActionComponent>();
		if (!CheckCustomActionComp(((ObjectBase)val).Id, component))
		{
			Finish(bSuccess: false);
			return;
		}
		CharacterAnimationComponent component2 = val.GetComponent<CharacterAnimationComponent>();
		if (!CheckAnimationComp(((ObjectBase)val).Id, component2 != null && ((EntityComponent)component2).Valid))
		{
			Finish(bSuccess: false);
			return;
		}
		AiActorComp = charActorComp;
		CustomActionComp = component;
		IsTaskRunning = true;
		if (HasMontage(TsPerceptionMontage))
		{
			component.AddCustomPlayMontage(TsPerceptionMontage, null, null, null, OnPerceptionFinished);
		}
		else
		{
			EnqueueTurnPerform();
		}
	}

	protected override void OnAbort()
	{
		IsTaskRunning = false;
		CustomActionComp?.AbortAllAction(success: false);
	}

	protected override void OnClear()
	{
		CustomActionComp = null;
		AiActorComp = null;
		IsTaskRunning = false;
		Vector? endForward = EndForward;
		if (endForward != null)
		{
			endForward.Reset();
		}
	}

	private void OnPerceptionFinished()
	{
		if (IsTaskRunning)
		{
			EnqueueTurnPerform();
		}
	}

	private void OnTurnPerformFinished()
	{
		if (IsTaskRunning)
		{
			Finish(bSuccess: true);
		}
	}

	private void EnqueueTurnPerform()
	{
		if (IsTaskRunning)
		{
			string path = SelectTurnPerformPath();
			if (!HasMontage(path))
			{
				Finish(bSuccess: true);
				return;
			}
			UpdateFacingToPlayer();
			CustomActionComp?.AddCustomPlayMontage(path, null, null, null, OnTurnPerformFinished);
		}
	}

	private string SelectTurnPerformPath()
	{
		CharacterActorComponent aiActorComp = AiActorComp;
		CharacterActorComponent characterActorComponent = Global.BaseCharacter?.CharacterActorComponent;
		if (aiActorComp == null || !((EntityComponent)aiActorComp).Valid || characterActorComponent == null || !((EntityComponent)characterActorComponent).Valid)
		{
			return "";
		}
		Vector val = Vector.Create();
		characterActorComponent.ActorLocationProxy.Subtraction(aiActorComp.ActorLocationProxy, val);
		val.Z = 0.0;
		if (!val.Normalize(1E-08))
		{
			return "";
		}
		float angleOffsetInGravityForActor = GravityUtils.Instance.GetAngleOffsetInGravityForActor(aiActorComp, aiActorComp.ActorForwardProxy, val);
		bool flag = angleOffsetInGravityForActor < 0f;
		if (Math.Abs(angleOffsetInGravityForActor) >= 90f)
		{
			if (!flag)
			{
				return TsTurnPerformRight180;
			}
			return TsTurnPerformLeft180;
		}
		if (!flag)
		{
			return TsTurnPerformRight90;
		}
		return TsTurnPerformLeft90;
	}

	private void UpdateFacingToPlayer()
	{
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		CharacterActorComponent aiActorComp = AiActorComp;
		CharacterActorComponent characterActorComponent = Global.BaseCharacter?.CharacterActorComponent;
		if (aiActorComp != null && ((EntityComponent)aiActorComp).Valid && characterActorComponent != null && ((EntityComponent)characterActorComponent).Valid)
		{
			if (EndForward == null)
			{
				EndForward = Vector.Create();
			}
			characterActorComponent.ActorLocationProxy.Subtraction(aiActorComp.ActorLocationProxy, EndForward);
			EndForward.Z = 0.0;
			if (EndForward.Normalize(1E-08))
			{
				aiActorComp.SetInputFacing(OneOf<IVector, FVector>.op_Implicit((IVector)(object)EndForward), clearGravityDirect: true);
			}
		}
	}

	private bool HasMontage(string path)
	{
		return path.Length > 0;
	}

	private AiController? GetAiController(AAIController? ownerController)
	{
		if (!(ownerController is TsAiController tsAiController))
		{
			return null;
		}
		return tsAiController.AiController;
	}

	private void LogInvalidController(AAIController? ownerController)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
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
			obj = "undefined";
		}
		(string, object) reference = ("Type", obj);
		instance.Error((ELogModule)27, (ELogAuthor)104, "错误的Controller类型", new ReadOnlySpan<(string, object)>(in reference));
	}

	private bool CheckCustomActionComp(int entityId, CharacterCustomActionComponent? customActionComp)
	{
		if (customActionComp != null && ((EntityComponent)customActionComp).Valid)
		{
			return true;
		}
		Log.Instance.Error((ELogModule)27, (ELogAuthor)104, "播放注视表演失败，缺少定制行为组件", new ReadOnlySpan<(string, object)>(("EntityId", (object)entityId)));
		return false;
	}

	private bool CheckAnimationComp(int entityId, bool hasAnimationComp)
	{
		if (hasAnimationComp)
		{
			return true;
		}
		Log.Instance.Error((ELogModule)27, (ELogAuthor)104, "播放注视表演失败，缺少动画组件", new ReadOnlySpan<(string, object)>(("EntityId", (object)entityId)));
		return false;
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/AI/BehaviorTree/Task/TsTaskPlayGazePerform.TsTaskPlayGazePerform_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public TsTaskPlayGazePerform()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public TsTaskPlayGazePerform(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected TsTaskPlayGazePerform(nint NativeObjectPtr)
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
