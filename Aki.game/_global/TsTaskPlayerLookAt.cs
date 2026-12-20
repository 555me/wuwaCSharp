using System;
using System.Runtime.CompilerServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/AI/BehaviorTree/Task/Custom/TsTaskPlayerLookAt.TsTaskPlayerLookAt_C")]
public class TsTaskPlayerLookAt : TsTaskAbortImmediatelyBase, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Game/Aki/TypeScript/Game/AI/BehaviorTree/Task/Custom/TsTaskPlayerLookAt.TsTaskPlayerLookAt_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static int __PropertyOffset_Enable;

	private static int __PropertyOffset_TargetBlackboardKey;

	private static int __PropertyOffset_Location;

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool Enable
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_Enable);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_Enable) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe string TargetBlackboardKey
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_TargetBlackboardKey));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_TargetBlackboardKey), value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe FVectorDouble Location
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVectorDouble>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Location));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Location), value);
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
		if (((object)this).GetType() == typeof(TsTaskPlayerLookAt) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("ReceiveExecuteAI"), StaticClass(), ref num, ref num2))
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
		//IL_0208: Unknown result type (might be due to invalid IL or missing references)
		//IL_020d: Unknown result type (might be due to invalid IL or missing references)
		//IL_020f: Unknown result type (might be due to invalid IL or missing references)
		//IL_021d: Unknown result type (might be due to invalid IL or missing references)
		//IL_022b: Unknown result type (might be due to invalid IL or missing references)
		//IL_025e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0265: Unknown result type (might be due to invalid IL or missing references)
		//IL_026c: Unknown result type (might be due to invalid IL or missing references)
		CharacterActorComponent characterActorComponent = (ownerController as TsAiController)?.AiController?.CharActorComp;
		CharacterAnimationComponent characterAnimationComponent = ((characterActorComponent != null) ? ((EntityComponent)characterActorComponent).Entity.GetComponent<CharacterAnimationComponent>() : null);
		if (characterActorComponent == null || !((EntityComponent)characterActorComponent).Valid || characterAnimationComponent == null || !((EntityComponent)characterAnimationComponent).Valid)
		{
			Log.Instance.Error((ELogModule)27, (ELogAuthor)104, "玩家注视的角色或动画组件无效", default(ReadOnlySpan<(string, object)>));
			Finish(bSuccess: false);
			return;
		}
		if (!Enable)
		{
			characterAnimationComponent.RemovePlayerAISightTarget();
			Finish(bSuccess: true);
			return;
		}
		if (SceneTeamModel.Instance.GetCurrentEntity?.Id == ((ObjectBase)((EntityComponent)characterActorComponent).Entity).Id)
		{
			CharacterAiComponent component = ((EntityComponent)characterActorComponent).Entity.GetComponent<CharacterAiComponent>();
			if (component != null && component.IsPlayerBehaviorTreeControlled)
			{
				if (!string.IsNullOrEmpty(TargetBlackboardKey))
				{
					int? entityIdByEntity = BlackboardController.Instance.GetEntityIdByEntity(((ObjectBase)((EntityComponent)characterActorComponent).Entity).Id, TargetBlackboardKey);
					BaseActorComponent baseActorComponent = (entityIdByEntity.HasValue ? EntitySystem.Instance.GetComponent<BaseActorComponent>(entityIdByEntity.Value) : null);
					if (baseActorComponent == null || !((EntityComponent)baseActorComponent).Valid || ((ObjectBase)((EntityComponent)baseActorComponent).Entity).Id == ((ObjectBase)((EntityComponent)characterActorComponent).Entity).Id)
					{
						Log instance = Log.Instance;
						_003C_003Ey__InlineArray2<(string, object)> buffer = default;
						buffer[0] = ("TargetBlackboardKey", TargetBlackboardKey);
						buffer[1] = ("TargetEntityId", entityIdByEntity);
						instance.Error((ELogModule)27, (ELogAuthor)104, "玩家注视黑板目标无效或为自身", (ReadOnlySpan<(string, object)>)buffer);
						Finish(bSuccess: false);
						return;
					}
					characterAnimationComponent.SetPlayerAISightTarget(((ObjectBase)((EntityComponent)baseActorComponent).Entity).Id);
				}
				else
				{
					FVectorDouble location = Location;
					if (!double.IsFinite(location.X) || !double.IsFinite(location.Y) || !double.IsFinite(location.Z))
					{
						Log.Instance.Error((ELogModule)27, (ELogAuthor)104, "玩家注视位置无效", default(ReadOnlySpan<(string, object)>));
						Finish(bSuccess: false);
						return;
					}
					characterAnimationComponent.SetPlayerAISightTarget(Vector.Create(location.X, location.Y, location.Z));
				}
				Finish(bSuccess: true);
				return;
			}
		}
		Log.Instance.Error((ELogModule)27, (ELogAuthor)104, "禁止非AI控制玩家使用", default(ReadOnlySpan<(string, object)>));
		Finish(bSuccess: false);
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/AI/BehaviorTree/Task/Custom/TsTaskPlayerLookAt.TsTaskPlayerLookAt_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public TsTaskPlayerLookAt()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public TsTaskPlayerLookAt(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected TsTaskPlayerLookAt(nint NativeObjectPtr)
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
