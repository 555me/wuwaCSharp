using System;
using System.Collections.Generic;
using UnrealEngine;
using UnrealEngine.Extension;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/AI/BehaviorTree/Task/NPC/TsTaskNpcFindFleePosition.TsTaskNpcFindFleePosition_C")]
public class TsTaskNpcFindFleePosition : TsTaskAbortImmediatelyBase, IUnrealUObject, IUnrealObject
{
	private const string PROFILE_KEY = "TsTaskNpcFindFleePosition_GetNoTargetDirectionList";

	private const int CHECK_DEGREE_ADDITION = 15;

	private const double PI_DEG_DOUBLE = 360.0;

	private List<Entity>? TempEnemyList;

	private UTraceLineElement? TraceElement;

	private bool IsInitTsVariables;

	private float TsSearchRange;

	private string TsBlackboardKey = "";

	public new const string __ObjectPath = "/Game/Aki/TypeScript/Game/AI/BehaviorTree/Task/NPC/TsTaskNpcFindFleePosition.TsTaskNpcFindFleePosition_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static int __PropertyOffset_SearchRange;

	private static int __PropertyOffset_BlackboardKey;

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float SearchRange
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_SearchRange);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_SearchRange) = value;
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
			TsSearchRange = SearchRange;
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
		if (((object)this).GetType() == typeof(TsTaskNpcFindFleePosition) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("ReceiveExecuteAI"), StaticClass(), ref num, ref num2))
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
		if (!(ownerController is TsAiController))
		{
			((UBTTask_BlueprintBase)this).FinishExecute(false);
			return;
		}
		if (TempEnemyList == null)
		{
			TempEnemyList = new List<Entity>();
		}
		TempEnemyList.Clear();
		AiController aiController = ((TsAiController)(object)ownerController).AiController;
		CharacterActorComponent charActorComp = aiController.CharActorComp;
		int id = ((ObjectBase)((EntityComponent)charActorComp).Entity).Id;
		Vector actorLocationProxy = charActorComp.ActorLocationProxy;
		InitTraceElement();
		if (aiController.AiPerception != null)
		{
			FindEnemies(aiController.AiPerception);
		}
		float randomFloatNumber = MathUtils.Instance.GetRandomFloatNumber(TsSearchRange / 2f, TsSearchRange);
		List<Vector> noTargetDirectionList = GetNoTargetDirectionList(actorLocationProxy, charActorComp);
		if (noTargetDirectionList.Count > 0)
		{
			Vector val = GetOptimalDirection(actorLocationProxy, noTargetDirectionList).MultiplyEqual((double)randomFloatNumber).AdditionEqual(actorLocationProxy);
			BlackboardController.Instance.SetVectorValueByEntity(id, TsBlackboardKey, (float)val.X, (float)val.Y, (float)val.Z);
		}
		else
		{
			int count = TempEnemyList.Count;
			if (count <= 0)
			{
				((UBTTask_BlueprintBase)this).FinishExecute(false);
				return;
			}
			int index = (int)Math.Floor(MathUtils.Instance.GetRandomFloatNumber(0f, (float)count));
			Entity val2 = TempEnemyList[index];
			BaseActorComponent baseActorComponent = ((val2 != null) ? val2.GetComponent<BaseActorComponent>() : null);
			Vector val3 = Vector.Create((IVector)(object)actorLocationProxy).SubtractionEqual(baseActorComponent.ActorLocationProxy);
			val3.Normalize(9.99999993922529E-09);
			Vector val4 = val3.MultiplyEqual((double)randomFloatNumber).AdditionEqual(actorLocationProxy);
			BlackboardController.Instance.SetVectorValueByEntity(id, TsBlackboardKey, (float)val4.X, (float)val4.Y, (float)val4.Z);
		}
		((UBTTask_BlueprintBase)this).FinishExecute(true);
	}

	private void InitTraceElement()
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected Obj, but got Unknown
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		if (TraceElement == null)
		{
			TraceElement = new UTraceLineElement();
			((UTraceBaseElement)TraceElement).bIsSingle = true;
			((UTraceBaseElement)TraceElement).bIgnoreSelf = true;
			((UTraceBaseElement)TraceElement).SetTraceTypeQuery(KuroTraceTypeQuery.Visible);
		}
		((UTraceBaseElement)TraceElement).WorldContextObject = (UObject)(object)UObjectExtensions.GetWorld((UObject)(object)this);
	}

	private void FindEnemies(IAiPerception aiPerception)
	{
		foreach (int allEnemy in aiPerception.AllEnemies)
		{
			Entity val = EntitySystem.Instance.Get(allEnemy);
			if (val != null)
			{
				TempEnemyList.Add(val);
			}
		}
	}

	private List<Vector> GetNoTargetDirectionList(Vector nowPosition, CharacterActorComponent actorComp)
	{
		List<Vector> list = new List<Vector>();
		Vector actorForwardProxy = actorComp.ActorForwardProxy;
		TraceElementCommon.Instance.SetStartLocation((UTraceBaseElement)(object)TraceElement, (IVector)(object)nowPosition);
		double num = 24.0;
		for (int i = 0; (double)i < num; i++)
		{
			int num2 = i * 15;
			Vector val = Vector.Create();
			actorForwardProxy.RotateAngleAxis((double)num2, Vector.UpVectorProxy, val);
			Vector val2 = Vector.Create();
			val.Multiply((double)TsSearchRange, val2);
			val2.AdditionEqual(nowPosition);
			TraceElementCommon.Instance.SetEndLocation((UTraceBaseElement)(object)TraceElement, (IVector)(object)val2);
			if (!TraceElementCommon.Instance.LineTrace(TraceElement, "TsTaskNpcFindFleePosition_GetNoTargetDirectionList") || !((UTraceBaseElement)TraceElement).HitResult.bBlockingHit)
			{
				list.Add(val);
			}
		}
		return list;
	}

	private Vector GetOptimalDirection(Vector nowPosition, List<Vector> dirList)
	{
		int count = TempEnemyList.Count;
		if (count == 0)
		{
			int index = (int)Math.Floor(MathUtils.Instance.GetRandomFloatNumber(0f, (float)dirList.Count));
			return dirList[index];
		}
		int index2 = 0;
		double num = 0.0;
		int i = 0;
		for (int count2 = dirList.Count; i < count2; i++)
		{
			Vector val = Vector.Create((IVector)(object)dirList[i]).MultiplyEqual((double)TsSearchRange);
			val.AdditionEqual(nowPosition);
			double num2 = 0.0;
			for (int j = 0; j < count; j++)
			{
				Entity val2 = TempEnemyList[j];
				double num3 = Vector.Dist(((val2 != null) ? val2.GetComponent<BaseActorComponent>() : null).ActorLocationProxy, val);
				if (num2 < num3)
				{
					num2 = num3;
				}
			}
			if (num2 > num)
			{
				num = num2;
				index2 = i;
			}
		}
		return dirList[index2];
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/AI/BehaviorTree/Task/NPC/TsTaskNpcFindFleePosition.TsTaskNpcFindFleePosition_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public TsTaskNpcFindFleePosition()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public TsTaskNpcFindFleePosition(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected TsTaskNpcFindFleePosition(nint NativeObjectPtr)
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
