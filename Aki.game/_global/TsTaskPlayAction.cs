using System;
using CSharpScript.Game.NewWorld.Pawn.Component;
using CSharpScript.Game.World.Controller;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/AI/BehaviorTree/Task/TsTaskPlayAction.TsTaskPlayAction_C")]
public class TsTaskPlayAction : TsTaskAbortImmediatelyBase, IUnrealUObject, IUnrealObject
{
	private const int DEFAULT_FINISHED_TIME = 60000;

	private bool IsInitTsVariables;

	private string TsMontageName = "";

	private int TsLoopTimeMillisecond;

	private string TsBlackboardKeyTime = "";

	private bool TsMaskInteract;

	private double EndTime;

	private CharacterAnimationComponent? AnimComp;

	private PawnInteractNewComponent? InteractComponent;

	private Action<UAnimMontage?, bool>? OnMontageEnded;

	public new const string __ObjectPath = "/Game/Aki/TypeScript/Game/AI/BehaviorTree/Task/TsTaskPlayAction.TsTaskPlayAction_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static int __PropertyOffset_MontageName;

	private static int __PropertyOffset_LoopTimeMillisecond;

	private static int __PropertyOffset_BlackboardKeyTime;

	private static int __PropertyOffset_MaskInteract;

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe string MontageName
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_MontageName));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_MontageName), value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe int LoopTimeMillisecond
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_LoopTimeMillisecond);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_LoopTimeMillisecond) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe string BlackboardKeyTime
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_BlackboardKeyTime));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_BlackboardKeyTime), value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool MaskInteract
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_MaskInteract);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_MaskInteract) = value;
		}
	}

	private void InitTsVariables()
	{
		if (!IsInitTsVariables || GlobalData.IsPlayInEditor)
		{
			IsInitTsVariables = true;
			TsMontageName = MontageName;
			TsLoopTimeMillisecond = LoopTimeMillisecond;
			TsBlackboardKeyTime = BlackboardKeyTime;
			TsMaskInteract = MaskInteract;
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
		if (((object)this).GetType() == typeof(TsTaskPlayAction) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("ReceiveExecuteAI"), StaticClass(), ref num, ref num2))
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
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		InitTsVariables();
		AiController aiController = (ownerController as TsAiController)?.AiController;
		bool log = ServerGmController.Instance.AnimalDebug;
		if (log)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray4<(string, object)> buffer = default;
			buffer[0] = ("Tree", ((UBTNode)this).TreeAsset);
			buffer[1] = ("aiController", aiController != null);
			buffer[2] = ("aiComp", aiController?.CharAiDesignComp != null);
			ref(string, object) reference = ref buffer[3];
			int? num;
			if (aiController == null)
			{
				num = null;
			}
			else
			{
				CharacterActorComponent? charActorComp = aiController.CharActorComp;
				num = ((charActorComp != null) ? new int?(((ObjectBase)((EntityComponent)charActorComp).Entity).Id) : ((int?)null));
			}
			reference = ("SelfId", num);
			instance.Info((ELogModule)95, (ELogAuthor)6, "AnimalDebug PlayAction", (ReadOnlySpan<(string, object)>)buffer);
		}
		if (aiController == null)
		{
			Log instance2 = Log.Instance;
			UClassStackOnlyPtr val = ((UnrealUObject)ownerController).GetClass();
			(string, object) reference2 = ("Type", val.GetName());
			instance2.Error((ELogModule)27, (ELogAuthor)6, "错误的Controller类型", new ReadOnlySpan<(string, object)>(in reference2));
			((UBTTask_BlueprintBase)this).FinishExecute(false);
			return;
		}
		if (OnMontageEnded == null)
		{
			OnMontageEnded = (UAnimMontage? montage, bool interrupted) =>
			{
				EndTime = Time.Instance.WorldTime;
			};
		}
		Entity entity = ((EntityComponent)aiController.CharActorComp).Entity;
		int time = TsLoopTimeMillisecond;
		if (!string.IsNullOrEmpty(TsBlackboardKeyTime))
		{
			int valueOrDefault = BlackboardController.Instance.GetIntValueByEntity(((ObjectBase)entity).Id, TsBlackboardKeyTime).GetValueOrDefault();
			if (valueOrDefault != 0)
			{
				time = valueOrDefault;
			}
		}
		string text = TsMontageName;
		string stringValueByEntity = BlackboardController.Instance.GetStringValueByEntity(((ObjectBase)entity).Id, "TargetMontageName");
		if (!string.IsNullOrEmpty(stringValueByEntity))
		{
			text = stringValueByEntity;
			BlackboardController.Instance.RemoveValueByEntity(((ObjectBase)entity).Id, "TargetMontageName");
		}
		if (log)
		{
			Log instance3 = Log.Instance;
			_003C_003Ey__InlineArray5<(string, object)> buffer2 = default;
			buffer2[0] = ("TsLoopTimeMillisecond", TsLoopTimeMillisecond);
			buffer2[1] = ("time", time);
			buffer2[2] = ("TsMontageName", TsMontageName);
			buffer2[3] = ("spMontageName", stringValueByEntity);
			buffer2[4] = ("montageName", text);
			instance3.Info((ELogModule)95, (ELogAuthor)6, "AnimalDebug PlayAction2", (ReadOnlySpan<(string, object)>)buffer2);
		}
		InteractComponent = entity.GetComponent<PawnInteractNewComponent>();
		if (TsMaskInteract && InteractComponent != null)
		{
			InteractComponent.SetInteractionState(canInteraction: false, "TsTaskPlayAction ReceiveExecuteAI");
		}
		EndTime = (double)time + Time.Instance.WorldTime;
		AnimComp = entity.GetComponent<CharacterAnimationComponent>();
		if (AnimComp == null)
		{
			return;
		}
		string montageResPathByName = AnimComp.GetMontageResPathByName(text);
		if (log)
		{
			Log.Instance.Info((ELogModule)95, (ELogAuthor)6, "AnimalDebug PlayAction3", new ReadOnlySpan<(string, object)>(("montageResPath", (object)montageResPathByName)));
		}
		if (montageResPathByName == null || !montageResPathByName.Contains("/"))
		{
			return;
		}
		ResourceSystem.Instance.LoadAsync<UAnimMontage>(montageResPathByName, (Action<UAnimMontage, string>)((UAnimMontage? montageAsset, string _) =>
		{
			if (log)
			{
				Log instance4 = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer3 = default;
				buffer3[0] = ("montageAsset", montageAsset);
				buffer3[1] = ("MainAnimInstance", AnimComp?.MainAnimInstance);
				instance4.Info((ELogModule)95, (ELogAuthor)6, "AnimalDebug PlayAction4", (ReadOnlySpan<(string, object)>)buffer3);
			}
			if (ObjectUtils.IsValid((UObject)(object)montageAsset) && AnimComp?.MainAnimInstance != null)
			{
				if (time == 0)
				{
					EndTime = 60000.0 + Time.Instance.WorldTime;
					if (OnMontageEnded != null)
					{
						AnimComp.MainAnimInstance.OnMontageEnded.Add(OnMontageEnded);
					}
				}
				AnimComp.MainAnimInstance.Montage_Play(montageAsset, 1f, (EMontagePlayReturnType)0, 0f, true);
			}
		}), 100, "js_undefined");
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe override void ReceiveTickAI(AAIController? ownerController, APawn? controlledPawn, float deltaSeconds)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsTaskPlayAction) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("ReceiveTickAI"), StaticClass(), ref num, ref num2))
		{
			ReceiveTickAI_Implementation(ownerController, controlledPawn, deltaSeconds);
			return;
		}
		__ReceiveTickAI_FunctionParams* ptr = (__ReceiveTickAI_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		((__ReceiveTickAI_FunctionParams)ptr).OwnerController = ((ownerController != null) ? ((UnrealObject)ownerController).NativePtr : 0);
		((__ReceiveTickAI_FunctionParams)ptr).ControlledPawn = ((controlledPawn != null) ? ((UnrealObject)controlledPawn).NativePtr : 0);
		((__ReceiveTickAI_FunctionParams)ptr).DeltaSeconds = deltaSeconds;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
	}

	protected virtual void ReceiveTickAI_Implementation(AAIController? ownerController, APawn? controlledPawn, float deltaSeconds)
	{
		if (EndTime < Time.Instance.WorldTime)
		{
			if (TsMaskInteract && InteractComponent != null)
			{
				InteractComponent.SetInteractionState(canInteraction: true, "TsTaskPlayAction ReceiveTickAI");
			}
			Finish(bSuccess: true);
		}
	}

	protected override void OnClear()
	{
		EndTime = 0.0;
		if (AnimComp != null)
		{
			if (AnimComp.MainAnimInstance != null && OnMontageEnded != null)
			{
				AnimComp.MainAnimInstance.OnMontageEnded.Remove(OnMontageEnded);
			}
			AnimComp = null;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/AI/BehaviorTree/Task/TsTaskPlayAction.TsTaskPlayAction_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public TsTaskPlayAction()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public TsTaskPlayAction(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected TsTaskPlayAction(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}

	protected unsafe virtual void __CPPCALL_ReceiveExecuteAI_Implementation(__ReceiveExecuteAI_FunctionParams* __Params)
	{
		AAIController orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<AAIController>(((__ReceiveExecuteAI_FunctionParams)__Params).OwnerController);
		APawn orCreateUObjectByNativePointer2 = BuiltinUtils.GetOrCreateUObjectByNativePointer<APawn>(((__ReceiveExecuteAI_FunctionParams)__Params).ControlledPawn);
		ReceiveExecuteAI_Implementation(orCreateUObjectByNativePointer, orCreateUObjectByNativePointer2);
	}

	protected unsafe virtual void __CPPCALL_ReceiveTickAI_Implementation(__ReceiveTickAI_FunctionParams* __Params)
	{
		AAIController orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<AAIController>(((__ReceiveTickAI_FunctionParams)__Params).OwnerController);
		APawn orCreateUObjectByNativePointer2 = BuiltinUtils.GetOrCreateUObjectByNativePointer<APawn>(((__ReceiveTickAI_FunctionParams)__Params).ControlledPawn);
		ReceiveTickAI_Implementation(orCreateUObjectByNativePointer, orCreateUObjectByNativePointer2, ((__ReceiveTickAI_FunctionParams)__Params).DeltaSeconds);
	}
}
