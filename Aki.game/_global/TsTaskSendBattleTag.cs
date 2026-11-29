using System;
using System.Runtime.CompilerServices;
using Aki.Protocol;
using Google.Protobuf;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/AI/BehaviorTree/Task/NPC/LevelAiTask/TsTaskSendBattleTag.TsTaskSendBattleTag_C")]
public class TsTaskSendBattleTag : TsTaskAbortImmediatelyBase, IUnrealUObject, IUnrealObject
{
	private int Version;

	public new const string __ObjectPath = "/Game/Aki/TypeScript/Game/AI/BehaviorTree/Task/NPC/LevelAiTask/TsTaskSendBattleTag.TsTaskSendBattleTag_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static int __PropertyOffset_GameplayTag;

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe FGameplayTag GameplayTag
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FGameplayTag>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_GameplayTag));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_GameplayTag), value);
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public override void ReceiveExecuteAI(AAIController? ownerController, APawn? controlledPawn)
	{
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		int version = ++Version;
		AiController aiController = (ownerController as TsAiController)?.AiController;
		if (aiController == null)
		{
			Log instance = Log.Instance;
			object item;
			if (ownerController == null)
			{
				item = null;
			}
			else
			{
				UClassStackOnlyPtr val = ((UnrealUObject)ownerController).GetClass();
				item = val.GetName();
			}
			(string, object) reference = ("Type", item);
			instance.Error((ELogModule)27, (ELogAuthor)116, "[TsTaskSendBattleTag] 错误的Controller类型", new ReadOnlySpan<(string, object)>(in reference));
			((UBTTask_BlueprintBase)this).FinishExecute(false);
			return;
		}
		int num = GameplayTagExtensions.TagId(GameplayTag);
		if (num == 0)
		{
			Log.Instance.Error((ELogModule)27, (ELogAuthor)116, "[TsTaskSendBattleTag] GameplayTag无效", default(ReadOnlySpan<(string, object)>));
			((UBTTask_BlueprintBase)this).FinishExecute(false);
			return;
		}
		CharacterAiComponent? charAiDesignComp = aiController.CharAiDesignComp;
		object obj = ((charAiDesignComp != null) ? ((EntityComponent)charAiDesignComp).Entity : null);
		if (obj == null)
		{
			CharacterActorComponent? charActorComp = aiController.CharActorComp;
			obj = ((charActorComp != null) ? ((EntityComponent)charActorComp).Entity : null);
		}
		long valueOrDefault = ((obj == null) ? ((long?)null) : ((Entity)obj).GetComponent<CreatureDataComponent>()?.GetCreatureDataId()).GetValueOrDefault();
		if (valueOrDefault == 0L)
		{
			Log.Instance.Error((ELogModule)27, (ELogAuthor)116, "[TsTaskSendBattleTag] CreatureDataId无效", new ReadOnlySpan<(string, object)>(("TagId", (object)num)));
			((UBTTask_BlueprintBase)this).FinishExecute(false);
			return;
		}
		FsmNotifyLevelPlayEventRequest request = FsmNotifyLevelPlayEventRequest.Create();
		request.EntityIncId = (int)valueOrDefault;
		request.TagId = num;
		Net.Instance.Call((ERequestMessageId)17703, (IMessage)(object)request, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			if (version == Version)
			{
				FsmNotifyLevelPlayEventResponse val2 = (FsmNotifyLevelPlayEventResponse)(object)((msg is FsmNotifyLevelPlayEventResponse) ? msg : null);
				if (val2 != null && (int)val2.ErrorId != 0)
				{
					Log instance2 = Log.Instance;
					_003C_003Ey__InlineArray3<(string, object)> buffer = default;
					buffer[0] = ("EntityIncId", request.EntityIncId);
					buffer[1] = ("TagId", request.TagId);
					buffer[2] = ("ErrorCode", val2.ErrorId);
					instance2.Error((ELogModule)27, (ELogAuthor)116, "[TsTaskSendBattleTag] 发送战斗事件失败", (ReadOnlySpan<(string, object)>)buffer);
					Finish(bSuccess: false);
				}
				else
				{
					Finish(bSuccess: true);
				}
			}
		}), 0);
	}

	protected override void OnClear()
	{
		Version++;
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/AI/BehaviorTree/Task/NPC/LevelAiTask/TsTaskSendBattleTag.TsTaskSendBattleTag_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public TsTaskSendBattleTag()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public TsTaskSendBattleTag(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected TsTaskSendBattleTag(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}

	protected unsafe virtual void __CPPCALL_ReceiveExecuteAI_Implementation(__ReceiveExecuteAI_FunctionParams* __Params)
	{
		AAIController orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<AAIController>(((__ReceiveExecuteAI_FunctionParams)__Params).OwnerController);
		APawn orCreateUObjectByNativePointer2 = BuiltinUtils.GetOrCreateUObjectByNativePointer<APawn>(((__ReceiveExecuteAI_FunctionParams)__Params).ControlledPawn);
		((UBTTask_BlueprintBase)this).ReceiveExecuteAI(orCreateUObjectByNativePointer, orCreateUObjectByNativePointer2);
	}
}
