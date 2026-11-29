using System;
using CSharpScript.Game.Module.ActorFxEmote;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/AI/BehaviorTree/Task/TsTaskStopActorFxEmote.TsTaskStopActorFxEmote_C")]
public class TsTaskStopActorFxEmote : TsTaskAbortImmediatelyBase, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Game/Aki/TypeScript/Game/AI/BehaviorTree/Task/TsTaskStopActorFxEmote.TsTaskStopActorFxEmote_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static int __PropertyOffset_StopAll;

	private static int __PropertyOffset_SocketNames;

	private TArray<string>? _SocketNames;

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool StopAll
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_StopAll);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_StopAll) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public TArray<string> SocketNames
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _SocketNames ?? (_SocketNames = new TArray<string>(((UnrealObject)this).NativePtr + __PropertyOffset_SocketNames, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<string>(SocketNames, value);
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
		if (((object)this).GetType() == typeof(TsTaskStopActorFxEmote) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("ReceiveExecuteAI"), StaticClass(), ref num, ref num2))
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
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		AiController aiController = (ownerController as TsAiController)?.AiController;
		if (aiController == null)
		{
			Log instance = Log.Instance;
			UClassStackOnlyPtr val = ((UnrealUObject)ownerController).GetClass();
			(string, object) reference = ("Type", val.GetName());
			instance.Error((ELogModule)27, (ELogAuthor)104, "[TsTaskStopActorFxEmote] 错误的Controller类型", new ReadOnlySpan<(string, object)>(in reference));
			((UBTTask_BlueprintBase)this).FinishExecute(false);
			return;
		}
		CharacterActorComponent charActorComp = aiController.CharActorComp;
		if (charActorComp == null)
		{
			((UBTTask_BlueprintBase)this).FinishExecute(false);
			return;
		}
		int id = ((ObjectBase)((EntityComponent)charActorComp).Entity).Id;
		if (StopAll)
		{
			ActorFxEmoteController.Instance.StopEntity(id);
			((UBTTask_BlueprintBase)this).FinishExecute(true);
			return;
		}
		TArray<string> socketNames = SocketNames;
		if (socketNames != null && socketNames.Count > 0)
		{
			for (int i = 0; i < socketNames.Num(); i++)
			{
				ActorFxEmoteController.Instance.StopSocket(id, socketNames.Get(i));
			}
		}
		((UBTTask_BlueprintBase)this).FinishExecute(true);
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/AI/BehaviorTree/Task/TsTaskStopActorFxEmote.TsTaskStopActorFxEmote_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public TsTaskStopActorFxEmote()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public TsTaskStopActorFxEmote(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected TsTaskStopActorFxEmote(nint NativeObjectPtr)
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
