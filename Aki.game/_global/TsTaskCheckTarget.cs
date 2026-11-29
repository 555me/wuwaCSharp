using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.Character.BaseCharacter;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/AI/BehaviorTree/Task/TsTaskCheckTarget.TsTaskCheckTarget_C")]
public class TsTaskCheckTarget : TsTaskAbortImmediatelyBase, IUnrealUObject, IUnrealObject
{
	private const int SELF_MASK = 1;

	private const int ALLY_MASK = 2;

	private const int ENEMY_MASK = 4;

	private const int NEUTRAL_MASK = 8;

	private bool IsInitTsVariables;

	private bool TsCheckSight;

	private bool TsNeedCheckAutonomous;

	private int TsCheckCampRelevance;

	private ECamp TsCheckCamp;

	private ETargetPriority TsSelectTargetPriority = ETargetPriority.随机;

	private bool TsKeepTarget;

	private double[]? DistanceRange;

	private double[]? AngleRange;

	private double[]? HeightRange;

	private List<KeyValuePair<FGameplayTag, bool>>? CheckTagsCopy;

	private bool NeedOneTag;

	private HashSet<CharacterActorComponent>? TmpTargets;

	private HashSet<CharacterActorComponent>? TmpTargets2;

	public new const string __ObjectPath = "/Game/Aki/TypeScript/Game/AI/BehaviorTree/Task/TsTaskCheckTarget.TsTaskCheckTarget_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static int __PropertyOffset_CheckSight;

	private static int __PropertyOffset_CheckDistance;

	private static int __PropertyOffset_CheckAngle;

	private static int __PropertyOffset_CheckHeight;

	private static int __PropertyOffset_NeedCheckAutonomous;

	private static int __PropertyOffset_CheckCampRelevance;

	private static int __PropertyOffset_CheckCamp;

	private static int __PropertyOffset_SelectTargetPriority;

	private static int __PropertyOffset_CheckTags;

	private TMap<FGameplayTag, bool>? _CheckTags;

	private static int __PropertyOffset_KeepTarget;

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool CheckSight
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_CheckSight);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_CheckSight) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float CheckDistance
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_CheckDistance);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_CheckDistance) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float CheckAngle
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_CheckAngle);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_CheckAngle) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float CheckHeight
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_CheckHeight);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_CheckHeight) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool NeedCheckAutonomous
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_NeedCheckAutonomous);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_NeedCheckAutonomous) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe int CheckCampRelevance
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_CheckCampRelevance);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_CheckCampRelevance) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe ECamp CheckCamp
	{
		get
		{
			return *(ECamp*)(((UnrealObject)this).NativePtr + __PropertyOffset_CheckCamp);
		}
		set
		{
			*(ECamp*)(((UnrealObject)this).NativePtr + __PropertyOffset_CheckCamp) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe ETargetPriority SelectTargetPriority
	{
		get
		{
			return *(ETargetPriority*)(((UnrealObject)this).NativePtr + __PropertyOffset_SelectTargetPriority);
		}
		set
		{
			*(ETargetPriority*)(((UnrealObject)this).NativePtr + __PropertyOffset_SelectTargetPriority) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public TMap<FGameplayTag, bool> CheckTags
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _CheckTags ?? (_CheckTags = new TMap<FGameplayTag, bool>(((UnrealObject)this).NativePtr + __PropertyOffset_CheckTags, (UnrealObject)(object)this));
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool KeepTarget
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_KeepTarget);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_KeepTarget) = value;
		}
	}

	private void InitTsVariables()
	{
		if (!IsInitTsVariables || GlobalData.IsPlayInEditor)
		{
			IsInitTsVariables = true;
			TsCheckSight = CheckSight;
			TsNeedCheckAutonomous = NeedCheckAutonomous;
			TsCheckCampRelevance = CheckCampRelevance;
			TsCheckCamp = CheckCamp;
			TsSelectTargetPriority = SelectTargetPriority;
			TsKeepTarget = KeepTarget;
		}
	}

	private void SwapAndClearTmpTargets()
	{
		HashSet<CharacterActorComponent> tmpTargets = TmpTargets;
		TmpTargets = TmpTargets2;
		TmpTargets2 = tmpTargets;
		TmpTargets.Clear();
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
		if (((object)this).GetType() == typeof(TsTaskCheckTarget) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("ReceiveExecuteAI"), StaticClass(), ref num, ref num2))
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
		if (DistanceRange == null)
		{
			DistanceRange = new double[2] { -1E+50, CheckDistance };
			AngleRange = new double[2]
			{
				0f - CheckAngle,
				CheckAngle
			};
			HeightRange = new double[2]
			{
				0f - CheckHeight,
				CheckHeight
			};
		}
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
		if (((object)this).GetType() == typeof(TsTaskCheckTarget) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("ReceiveTickAI"), StaticClass(), ref num, ref num2))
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
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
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
		int? entityIdByEntity = BlackboardController.Instance.GetEntityIdByEntity(((ObjectBase)((EntityComponent)charActorComp).Entity).Id, "Target");
		BlackboardController.Instance.RemoveValueByEntity(((ObjectBase)((EntityComponent)charActorComp).Entity).Id, "TargetArray");
		BlackboardController.Instance.RemoveValueByEntity(((ObjectBase)((EntityComponent)charActorComp).Entity).Id, "Target");
		if (TmpTargets != null)
		{
			TmpTargets.Clear();
			TmpTargets2.Clear();
		}
		else
		{
			TmpTargets = new HashSet<CharacterActorComponent>();
			TmpTargets2 = new HashSet<CharacterActorComponent>();
		}
		RelevanceAndCamp(aiController, charActorComp);
		if (TmpTargets.Count == 0)
		{
			((UBTTask_BlueprintBase)this).FinishExecute(false);
			return;
		}
		Tags();
		if (TmpTargets.Count == 0)
		{
			((UBTTask_BlueprintBase)this).FinishExecute(false);
			return;
		}
		if (TsCheckSight)
		{
			SwapAndClearTmpTargets();
			foreach (CharacterActorComponent item in TmpTargets2)
			{
				if (MathUtils.Instance.LocationInRangeArray(charActorComp.FloorLocation, charActorComp.ActorRotationProxy, item.FloorLocation, (double)(charActorComp.ScaledRadius + item.ScaledRadius), DistanceRange, AngleRange, HeightRange))
				{
					TmpTargets.Add(item);
				}
			}
		}
		List<int> list = new List<int>();
		List<CharacterActorComponent> list2 = new List<CharacterActorComponent>();
		foreach (CharacterActorComponent tmpTarget in TmpTargets)
		{
			if (!TsNeedCheckAutonomous || tmpTarget.IsAutonomousProxy)
			{
				list.Add(((ObjectBase)((EntityComponent)tmpTarget).Entity).Id);
				list2.Add(tmpTarget);
			}
		}
		if (list.Count == 0)
		{
			((UBTTask_BlueprintBase)this).FinishExecute(false);
			return;
		}
		BlackboardController.Instance.SetIntValuesByEntity(((ObjectBase)((EntityComponent)charActorComp).Entity).Id, "TargetArray", list);
		int? num = entityIdByEntity;
		if (!TsKeepTarget || !num.HasValue || !list.Contains(num.Value))
		{
			num = SelectTarget(charActorComp, list2);
		}
		BlackboardController.Instance.SetEntityIdByEntity(((ObjectBase)((EntityComponent)charActorComp).Entity).Id, "Target", num.Value);
		((UBTTask_BlueprintBase)this).FinishExecute(true);
	}

	private int SelectTarget(CharacterActorComponent character, List<CharacterActorComponent> targets)
	{
		if (TsSelectTargetPriority == ETargetPriority.随机)
		{
			return ((ObjectBase)((EntityComponent)MathUtils.Instance.GetRandomItem<CharacterActorComponent>((IReadOnlyList<CharacterActorComponent>)targets)).Entity).Id;
		}
		targets.Sort((CharacterActorComponent a, CharacterActorComponent b) => Vector.DistSquared(character.FloorLocation, a.FloorLocation).CompareTo(Vector.DistSquared(character.FloorLocation, b.FloorLocation)));
		if (TsSelectTargetPriority == ETargetPriority.主控优先)
		{
			foreach (CharacterActorComponent target in targets)
			{
				if (target.IsAutonomousProxy)
				{
					return ((ObjectBase)((EntityComponent)target).Entity).Id;
				}
			}
		}
		return ((ObjectBase)((EntityComponent)targets[0]).Entity).Id;
	}

	private void RelevanceAndCamp(AiController aiController, CharacterActorComponent character)
	{
		if ((TsCheckCampRelevance & 1) > 0)
		{
			TmpTargets.Add(character);
		}
		if ((TsCheckCampRelevance & 2) > 0)
		{
			int id = ((ObjectBase)((EntityComponent)aiController.CharAiDesignComp).Entity).Id;
			foreach (int ally in aiController.AiPerception.Allies)
			{
				if (ally != id)
				{
					CharacterActorComponent characterActorComponentById = CharacterController.Instance.GetCharacterActorComponentById(ally);
					if (characterActorComponentById != null)
					{
						TmpTargets.Add(characterActorComponentById);
					}
				}
			}
		}
		if ((TsCheckCampRelevance & 4) > 0)
		{
			foreach (int allEnemy in aiController.AiPerception.AllEnemies)
			{
				CharacterActorComponent characterActorComponentById2 = CharacterController.Instance.GetCharacterActorComponentById(allEnemy);
				if (characterActorComponentById2 != null)
				{
					TmpTargets.Add(characterActorComponentById2);
				}
			}
		}
		if ((TsCheckCampRelevance & 8) > 0)
		{
			foreach (int neutral in aiController.AiPerception.Neutrals)
			{
				CharacterActorComponent characterActorComponentById3 = CharacterController.Instance.GetCharacterActorComponentById(neutral);
				if (characterActorComponentById3 != null)
				{
					TmpTargets.Add(characterActorComponentById3);
				}
			}
		}
		if (TsCheckCamp == ECamp.Camp_None)
		{
			return;
		}
		SwapAndClearTmpTargets();
		foreach (CharacterActorComponent item in TmpTargets2)
		{
			if (item.Actor.Camp == TsCheckCamp)
			{
				TmpTargets.Add(item);
			}
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected unsafe virtual void Tags()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsTaskCheckTarget) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("Tags"), StaticClass(), ref num, ref num2))
		{
			Tags_Implementation();
		}
		else
		{
			UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)null);
		}
	}

	protected void Tags_Implementation()
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		if (CheckTagsCopy == null)
		{
			NeedOneTag = false;
			CheckTagsCopy = new List<KeyValuePair<FGameplayTag, bool>>(CheckTags.Num());
			Enumerator<FGameplayTag, bool> enumerator = CheckTags.GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					KeyValuePair<FGameplayTag, bool> current = enumerator.Current;
					CheckTagsCopy.Add(current);
					if (current.Value)
					{
						NeedOneTag = true;
					}
				}
			}
			finally
			{
				((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
			}
		}
		if (CheckTagsCopy.Count <= 0)
		{
			return;
		}
		SwapAndClearTmpTargets();
		foreach (CharacterActorComponent item in TmpTargets2)
		{
			BaseTagComponent component = ((EntityComponent)item).Entity.GetComponent<BaseTagComponent>();
			if (component == null || !((EntityComponent)component).Valid)
			{
				if (!NeedOneTag)
				{
					TmpTargets.Add(item);
				}
				continue;
			}
			bool flag = true;
			foreach (var (val2, flag3) in CheckTagsCopy)
			{
				if (component.HasTag(GameplayTagExtensions.TagId(val2)) != flag3)
				{
					flag = false;
					break;
				}
			}
			if (flag)
			{
				TmpTargets.Add(item);
			}
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/AI/BehaviorTree/Task/TsTaskCheckTarget.TsTaskCheckTarget_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public TsTaskCheckTarget()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public TsTaskCheckTarget(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected TsTaskCheckTarget(nint NativeObjectPtr)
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

	protected virtual void __CPPCALL_Tags_Implementation()
	{
		Tags_Implementation();
	}
}
