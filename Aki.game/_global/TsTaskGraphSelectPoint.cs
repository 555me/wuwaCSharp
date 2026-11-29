using System;
using CSharpScript.Game;
using CSharpScript.Game.LevelGamePlay.ElementalCasket.ElementalField;
using CSharpScript.Game.NewWorld.SceneItem.Controller;
using CSharpScript.Game.NewWorld.SceneItem.Interface;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/AI/BehaviorTree/Task/Animal/TsTaskGraphSelectPoint.TsTaskGraphSelectPoint_C")]
public class TsTaskGraphSelectPoint : TsTaskAbortImmediatelyBase, IUnrealUObject, IUnrealObject
{
	private const int DEFAULT_ON_NODE_RADIUS = 100;

	private bool IsInitTsVariables;

	private string TsTargetPointKey = "";

	private string TsTargetNodeIdKey = "";

	private float TsOnNodeRadius;

	private bool TsAwayFromPlayer = true;

	private float TsFindGraphRadius;

	[StaticVariableRuleIgnore]
	private static readonly Vector TempPlayerLocation = Vector.Create();

	public new const string __ObjectPath = "/Game/Aki/TypeScript/Game/AI/BehaviorTree/Task/Animal/TsTaskGraphSelectPoint.TsTaskGraphSelectPoint_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static int __PropertyOffset_TargetPointKey;

	private static int __PropertyOffset_TargetNodeIdKey;

	private static int __PropertyOffset_OnNodeRadius;

	private static int __PropertyOffset_AwayFromPlayer;

	private static int __PropertyOffset_FindGraphRadius;

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe string TargetPointKey
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_TargetPointKey));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_TargetPointKey), value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe string TargetNodeIdKey
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_TargetNodeIdKey));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_TargetNodeIdKey), value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float OnNodeRadius
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_OnNodeRadius);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_OnNodeRadius) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool AwayFromPlayer
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_AwayFromPlayer);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_AwayFromPlayer) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float FindGraphRadius
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_FindGraphRadius);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_FindGraphRadius) = value;
		}
	}

	private void InitTsVariables()
	{
		if (!IsInitTsVariables || GlobalData.IsPlayInEditor)
		{
			IsInitTsVariables = true;
			TsTargetPointKey = TargetPointKey;
			TsTargetNodeIdKey = TargetNodeIdKey;
			TsOnNodeRadius = ((OnNodeRadius > 0f) ? OnNodeRadius : 100f);
			TsAwayFromPlayer = AwayFromPlayer;
			TsFindGraphRadius = FindGraphRadius;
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
		if (((object)this).GetType() == typeof(TsTaskGraphSelectPoint) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("ReceiveExecuteAI"), StaticClass(), ref num, ref num2))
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
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		InitTsVariables();
		AiController aiController = (ownerController as TsAiController).AiController;
		if (aiController == null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			ref(string, object) reference = ref buffer[0];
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
			reference = ("Type", item);
			buffer[1] = ("NodeName", ((UBTNode)this).NodeName);
			buffer[2] = ("NodeId", ((UBTNode)this).NodeId);
			instance.Error((ELogModule)27, (ELogAuthor)73, "错误的Controller类型", (ReadOnlySpan<(string, object)>)buffer);
			Finish(bSuccess: false);
			return;
		}
		CharacterActorComponent charActorComp = aiController.CharActorComp;
		if (charActorComp == null)
		{
			Finish(bSuccess: false);
			return;
		}
		if (TsTargetPointKey == "")
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
			buffer2[0] = ("NodeName", ((UBTNode)this).NodeName);
			buffer2[1] = ("NodeId", ((UBTNode)this).NodeId);
			instance2.Warn((ELogModule)27, (ELogAuthor)73, "未配置TargetPointKey", (ReadOnlySpan<(string, object)>)buffer2);
			Finish(bSuccess: false);
			return;
		}
		CharacterActorComponent characterActorComponent = Global.BaseCharacter?.CharacterActorComponent;
		if (characterActorComponent == null)
		{
			Finish(bSuccess: false);
			return;
		}
		Vector actorLocationProxy = charActorComp.ActorLocationProxy;
		ISceneItemGraph sceneItemGraph = SceneItemGraphController.Instance.FindNearestGraph(actorLocationProxy, TsFindGraphRadius);
		if (sceneItemGraph == null)
		{
			Log instance3 = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer3 = default;
			buffer3[0] = ("EntityId", ((ObjectBase)((EntityComponent)charActorComp).Entity).Id);
			buffer3[1] = ("NodeName", ((UBTNode)this).NodeName);
			buffer3[2] = ("NodeId", ((UBTNode)this).NodeId);
			instance3.Warn((ELogModule)27, (ELogAuthor)73, "场景中找不到3D图组件", (ReadOnlySpan<(string, object)>)buffer3);
			Finish(bSuccess: false);
			return;
		}
		ISceneItemGraphSelectResult sceneItemGraphSelectResult = null;
		if (TsAwayFromPlayer)
		{
			Vector tempPlayerLocation = TempPlayerLocation;
			tempPlayerLocation.DeepCopy(characterActorComponent.ActorLocationProxy);
			sceneItemGraphSelectResult = ElementalFieldGraphController.Instance.SelectFleePoint(sceneItemGraph, actorLocationProxy, tempPlayerLocation, TsOnNodeRadius);
		}
		else
		{
			sceneItemGraphSelectResult = ElementalFieldGraphController.Instance.SelectWanderPoint(sceneItemGraph, actorLocationProxy, TsOnNodeRadius);
		}
		if (sceneItemGraphSelectResult == null)
		{
			Finish(bSuccess: false);
			return;
		}
		int id = ((ObjectBase)((EntityComponent)charActorComp).Entity).Id;
		BlackboardController.Instance.SetVectorValueByEntity(id, TsTargetPointKey, (float)sceneItemGraphSelectResult.Location.X, (float)sceneItemGraphSelectResult.Location.Y, (float)sceneItemGraphSelectResult.Location.Z);
		if (TsTargetNodeIdKey != "")
		{
			BlackboardController.Instance.SetIntValueByEntity(id, TsTargetNodeIdKey, sceneItemGraphSelectResult.NodeId);
		}
		Finish(bSuccess: true);
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/AI/BehaviorTree/Task/Animal/TsTaskGraphSelectPoint.TsTaskGraphSelectPoint_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public TsTaskGraphSelectPoint()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public TsTaskGraphSelectPoint(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected TsTaskGraphSelectPoint(nint NativeObjectPtr)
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
