using System;
using CSharpScript.Game.NewWorld.Common.Component;
using CSharpScript.Game.NewWorld.Pawn.Component;
using CSharpScript.Game.World.Controller;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/AI/BehaviorTree/Task/TsTaskPlayMontage.TsTaskPlayMontage_C")]
public class TsTaskPlayMontage : TsTaskAbortImmediatelyBase, IUnrealUObject, IUnrealObject
{
	private bool IsInitTsVariables;

	private string TsMontage = "";

	private bool TsMaskInteract;

	private float TsLoopDuration;

	private int TsRepeatTimes;

	private int TsExpressionId;

	private bool TsKeepMontageWhenEnd;

	private string TsInitStateName = "";

	private string TsEndStateName = "";

	private bool TsIsAdditiveMontage;

	private bool TsEndOnBlendOut;

	private PawnInteractNewComponent? InteractComponent;

	private int PlayingMontageId = -1;

	private Entity? Entity;

	public new const string __ObjectPath = "/Game/Aki/TypeScript/Game/AI/BehaviorTree/Task/TsTaskPlayMontage.TsTaskPlayMontage_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static int __PropertyOffset_Montage;

	private TSoftObjectPtr<UAnimMontage>? _Montage;

	private static int __PropertyOffset_MontagePath;

	private static int __PropertyOffset_ExpressionId;

	private static int __PropertyOffset_LoopDuration;

	private static int __PropertyOffset_RepeatTimes;

	private static int __PropertyOffset_KeepMontageWhenEnd;

	private static int __PropertyOffset_InitStateName;

	private static int __PropertyOffset_EndStateName;

	private static int __PropertyOffset_IsAdditiveMontage;

	private static int __PropertyOffset_MaskInteract;

	private static int __PropertyOffset_EndOnBlendOut;

	[UProperty(/*Could not decode attribute arguments.*/)]
	public TSoftObjectPtr<UAnimMontage> Montage
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _Montage ?? (_Montage = new TSoftObjectPtr<UAnimMontage>(((UnrealObject)this).NativePtr + __PropertyOffset_Montage, (UnrealObject)(object)this));
		}
		set
		{
			FSoftObjectPtr.NativeCopy((value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, ((UnrealObject)this).NativePtr + __PropertyOffset_Montage, 1);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe string MontagePath
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_MontagePath));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_MontagePath), value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe int ExpressionId
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_ExpressionId);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_ExpressionId) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float LoopDuration
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_LoopDuration);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_LoopDuration) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe int RepeatTimes
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_RepeatTimes);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_RepeatTimes) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool KeepMontageWhenEnd
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_KeepMontageWhenEnd);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_KeepMontageWhenEnd) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe string InitStateName
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_InitStateName));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_InitStateName), value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe string EndStateName
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_EndStateName));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_EndStateName), value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool IsAdditiveMontage
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsAdditiveMontage);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsAdditiveMontage) = value;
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

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool EndOnBlendOut
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_EndOnBlendOut);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_EndOnBlendOut) = value;
		}
	}

	private void InitTsVariables()
	{
		if (!IsInitTsVariables || GlobalData.IsPlayInEditor)
		{
			IsInitTsVariables = true;
			TSoftObjectPtr<UAnimMontage> montage = Montage;
			TsMontage = ((montage != null) ? ((FSoftObjectPtr)montage).ToAssetPathName() : null) ?? "";
			if (TsMontage == "")
			{
				TsMontage = MontagePath;
			}
			TsMaskInteract = MaskInteract;
			TsLoopDuration = LoopDuration;
			TsRepeatTimes = RepeatTimes;
			TsExpressionId = ExpressionId;
			TsKeepMontageWhenEnd = KeepMontageWhenEnd;
			TsInitStateName = InitStateName;
			TsEndStateName = EndStateName;
			TsIsAdditiveMontage = IsAdditiveMontage;
			TsEndOnBlendOut = EndOnBlendOut;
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
		if (((object)this).GetType() == typeof(TsTaskPlayMontage) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("ReceiveExecuteAI"), StaticClass(), ref num, ref num2))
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
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		InitTsVariables();
		AiController aiController = (ownerController as TsAiController)?.AiController;
		if (aiController == null)
		{
			Log instance = Log.Instance;
			UClassStackOnlyPtr val = ((UnrealUObject)ownerController).GetClass();
			(string, object) reference = ("Type", val.GetName());
			instance.Error((ELogModule)27, (ELogAuthor)30, "错误的Controller类型", new ReadOnlySpan<(string, object)>(in reference));
			((UBTTask_BlueprintBase)this).FinishExecute(true);
			return;
		}
		Entity = ((EntityComponent)aiController.CharActorComp).Entity;
		if (ServerGmController.Instance.AnimalDebug)
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("Tree", ((UBTNode)this).TreeAsset);
			buffer[1] = ("TsMontage", TsMontage);
			instance2.Info((ELogModule)95, (ELogAuthor)6, "AnimalDebug PlayMontage", (ReadOnlySpan<(string, object)>)buffer);
		}
		if (TsMontage == "")
		{
			Log instance3 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
			ref(string, object) reference2 = ref buffer2[0];
			Entity? entity = Entity;
			reference2 = ("ConfigID", (entity == null) ? ((int?)null) : entity.GetComponent<CreatureDataComponent>()?.GetPbDataId());
			buffer2[1] = ("BehaviorTree", ((UBTNode)this).TreeAsset);
			instance3.Warn((ELogModule)27, (ELogAuthor)30, "播放蒙太奇未配置", (ReadOnlySpan<(string, object)>)buffer2);
			((UBTTask_BlueprintBase)this).FinishExecute(true);
		}
		else
		{
			InteractComponent = Entity.GetComponent<PawnInteractNewComponent>();
			if (TsMaskInteract && InteractComponent != null)
			{
				InteractComponent.SetInteractionState(canInteraction: false, "TsTaskPlayMontage ReceiveExecuteAI");
			}
			if (Entity.GetComponent<BasePerformComponent>() != null)
			{
				PlayMontageByPerformComp();
			}
			else
			{
				PlayMontageByAnimComp();
			}
		}
	}

	protected override void OnAbort()
	{
		if (TsMaskInteract && InteractComponent != null)
		{
			InteractComponent.SetInteractionState(canInteraction: true, "TsTaskPlayMontage OnClear");
		}
		InteractComponent = null;
		Entity? entity = Entity;
		BasePerformComponent basePerformComponent = ((entity != null) ? entity.GetComponent<BasePerformComponent>() : null);
		if (basePerformComponent != null)
		{
			basePerformComponent.VolatileMontageStopByLoad(EPerformMode.Ecology, PlayingMontageId, TsKeepMontageWhenEnd ? EStopMethod.WaitNextEndSection : EStopMethod.BlendOut);
		}
		else
		{
			Entity? entity2 = Entity;
			((entity2 != null) ? entity2.GetComponent<BaseAnimationComponent>() : null)?.StopMontageByHandleId(new IStopMontageParam
			{
				HandleId = PlayingMontageId,
				Method = (TsKeepMontageWhenEnd ? EStopMethod.WaitNextEndSection : EStopMethod.BlendOut)
			});
		}
		PlayingMontageId = -1;
	}

	protected override void OnClear()
	{
		StopMontageEmotionBubble();
	}

	protected void PlayMontageByAnimComp()
	{
		Entity? entity = Entity;
		BaseAnimationComponent animComp = ((entity != null) ? entity.GetComponent<BaseAnimationComponent>() : null);
		if (animComp == null)
		{
			((UBTTask_BlueprintBase)this).FinishExecute(true);
			return;
		}
		ResourceSystem.Instance.LoadAsync<UAnimMontage>(TsMontage, (Action<UAnimMontage, string>)((UAnimMontage? montage, string _) =>
		{
			if (montage == null || !((UnrealObject)montage).IsValid())
			{
				((UBTTask_BlueprintBase)this).FinishExecute(true);
			}
			else
			{
				BaseAnimationComponent baseAnimationComponent = animComp;
				if (baseAnimationComponent == null || !((EntityComponent)baseAnimationComponent).Valid)
				{
					((UBTTask_BlueprintBase)this).FinishExecute(true);
				}
				else
				{
					int num = montage.CompositeSections.Num();
					int tsRepeatTimes = TsRepeatTimes;
					float tsLoopDuration = TsLoopDuration;
					float num2 = 0f;
					bool value = true;
					switch (num)
					{
					case 1:
						if (tsRepeatTimes > 0)
						{
							num2 = (float)tsRepeatTimes * ((UAnimSequenceBase)montage).SequenceLength * 1000f;
						}
						else if (tsRepeatTimes == 0)
						{
							value = false;
						}
						break;
					case 3:
						if (tsLoopDuration > 0f)
						{
							num2 = tsLoopDuration * 1000f;
						}
						else if (tsLoopDuration == 0f)
						{
							value = false;
						}
						break;
					}
					PlayMontageEmotionBubble();
					PlayingMontageId = animComp.MontageManager.PlayMontage(new IPlayMontageParam
					{
						MontageAsset = montage,
						IsLoop = value,
						Duration = ((num2 > 0f) ? new float?(num2) : ((float?)null)),
						KeepOtherMontage = TsIsAdditiveMontage,
						OnEndCallback = (UAnimMontage? m, bool b) =>
						{
							if (ServerGmController.Instance.AnimalDebug)
							{
								Log.Instance.Info((ELogModule)95, (ELogAuthor)6, "AnimalDebug PlayMontage3", default(ReadOnlySpan<(string, object)>));
							}
							StopMontageEmotionBubble();
							((UBTTask_BlueprintBase)this).FinishExecute(true);
						}
					});
					if (ServerGmController.Instance.AnimalDebug)
					{
						Log.Instance.Info((ELogModule)95, (ELogAuthor)6, "AnimalDebug PlayMontage2", new ReadOnlySpan<(string, object)>(("PlayingMontageId", (object)PlayingMontageId)));
					}
					if (PlayingMontageId < 0)
					{
						((UBTTask_BlueprintBase)this).FinishExecute(true);
					}
				}
			}
		}), 100, "js_undefined");
	}

	protected void PlayMontageByPerformComp()
	{
		bool animalDebug = ServerGmController.Instance.AnimalDebug;
		BasePerformComponent component = Entity.GetComponent<BasePerformComponent>();
		IAnimStateParam state = new IAnimStateParam
		{
			InitStateName = TsInitStateName,
			EndStateName = TsEndStateName
		};
		PlayMontageEmotionBubble();
		PlayingMontageId = component.VolatileMontagePlayByLoad(EPerformMode.Ecology, TsMontage, state, (UAnimMontage? montage) =>
		{
			Entity? entity = Entity;
			((entity != null) ? entity.GetComponent<CommonNpcPerformComponent>() : null)?.ExpressionController?.ChangeFaceForExpression(montage, TsExpressionId);
		}, (UAnimMontage? m, bool b) =>
		{
			if (ServerGmController.Instance.AnimalDebug)
			{
				Log.Instance.Info((ELogModule)95, (ELogAuthor)6, "AnimalDebug PlayMontage3", default(ReadOnlySpan<(string, object)>));
			}
			StopMontageEmotionBubble();
			((UBTTask_BlueprintBase)this).FinishExecute(true);
		}, TsLoopDuration, TsRepeatTimes, false, TsIsAdditiveMontage, TsEndOnBlendOut);
		if (animalDebug)
		{
			Log.Instance.Info((ELogModule)95, (ELogAuthor)6, "AnimalDebug PlayMontage2", new ReadOnlySpan<(string, object)>(("PlayingMontageId", (object)PlayingMontageId)));
		}
		if (PlayingMontageId < 0)
		{
			((UBTTask_BlueprintBase)this).FinishExecute(true);
		}
	}

	protected void PlayMontageEmotionBubble()
	{
		Entity? entity = Entity;
		((entity != null) ? entity.GetComponent<CharacterEmotionBubbleComponent>() : null)?.PlayAnimalMontageEmotion(TsMontage);
	}

	protected void StopMontageEmotionBubble()
	{
		Entity? entity = Entity;
		((entity != null) ? entity.GetComponent<CharacterEmotionBubbleComponent>() : null)?.StopAnimalMontageEmotion(TsMontage);
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/AI/BehaviorTree/Task/TsTaskPlayMontage.TsTaskPlayMontage_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public TsTaskPlayMontage()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public TsTaskPlayMontage(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected TsTaskPlayMontage(nint NativeObjectPtr)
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
