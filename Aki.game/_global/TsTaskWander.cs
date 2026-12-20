using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using AkiClient.Game.Aki.Render.RuntimeBP.Character.MaterialController;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Effect;
using CSharpScript.Game.Utils;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/AI/BehaviorTree/Task/TsTaskWander.TsTaskWander_C")]
public class TsTaskWander : TsTaskAbortImmediatelyBase, IUnrealUObject, IUnrealObject
{
	private const string NONE_PATH = "None";

	private const int BLINK_STATE = 3;

	private const int SKILL_STATE = 4;

	private Vector SelectedTargetLocation = Vector.Create();

	private bool FoundPath;

	private List<Vector>? NavigationPath;

	private int CurrentNavigationIndex;

	private double NavigationEndTime;

	private bool InBlink;

	private float StopTimeCount;

	private float BlinkTimeCount;

	private Vector? PreLocation;

	private int? ShowMaterialData;

	private int? HideMaterialData;

	private int MoveStateActural;

	private AiRootMotionSuppressState RootMotionSuppressState;

	private bool IsInitTsVariables;

	private float TsRandomRadius;

	private float TsMinWanderDistance;

	private float TsMaxNavigationMillisecond;

	private bool TsMoveStateForWanderOrReset;

	private float TsMaxStopTime;

	private float TsBlinkTime;

	private bool TsUsePatrolPointPriority;

	private string TsShowEffectDa = "";

	private string TsHideEffectDa = "";

	private string TsShowMaterialDa = "";

	private string TsHideMaterialDa = "";

	private bool TsDebug;

	private bool TsDisableAiSense = true;

	private CharacterAiComponent? CharAiComp;

	private Vector TmpMoveDirectProxy = Vector.Create();

	public new const string __ObjectPath = "/Game/Aki/TypeScript/Game/AI/BehaviorTree/Task/TsTaskWander.TsTaskWander_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static int __PropertyOffset_RandomRadius;

	private static int __PropertyOffset_MinWanderDistance;

	private static int __PropertyOffset_MaxNavigationMillisecond;

	private static int __PropertyOffset_MoveStateForWanderOrReset;

	private static int __PropertyOffset_MaxStopTime;

	private static int __PropertyOffset_BlinkTime;

	private static int __PropertyOffset_UsePatrolPointPriority;

	private static int __PropertyOffset_ShowEffectDa;

	private FSoftObjectPath? _ShowEffectDa;

	private static int __PropertyOffset_HideEffectDa;

	private FSoftObjectPath? _HideEffectDa;

	private static int __PropertyOffset_ShowMaterialDa;

	private FSoftObjectPath? _ShowMaterialDa;

	private static int __PropertyOffset_HideMaterialDa;

	private FSoftObjectPath? _HideMaterialDa;

	private static int __PropertyOffset_Debug;

	private static int __PropertyOffset_DisableAiSense;

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float RandomRadius
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_RandomRadius);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_RandomRadius) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float MinWanderDistance
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_MinWanderDistance);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_MinWanderDistance) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float MaxNavigationMillisecond
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_MaxNavigationMillisecond);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_MaxNavigationMillisecond) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool MoveStateForWanderOrReset
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_MoveStateForWanderOrReset);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_MoveStateForWanderOrReset) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float MaxStopTime
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_MaxStopTime);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_MaxStopTime) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float BlinkTime
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_BlinkTime);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_BlinkTime) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool UsePatrolPointPriority
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_UsePatrolPointPriority);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_UsePatrolPointPriority) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public FSoftObjectPath ShowEffectDa
	{
		get
		{
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Expected Obj, but got Unknown
			//IL_002b: Expected Obj, but got Unknown
			((UnrealObject)this).FastCheckIsValid();
			FSoftObjectPath obj = _ShowEffectDa;
			if (obj == null)
			{
				FSoftObjectPath val = new FSoftObjectPath(((UnrealObject)this).NativePtr + __PropertyOffset_ShowEffectDa, (UnrealObject)(object)this);
				FSoftObjectPath val2 = val;
				_ShowEffectDa = val;
				obj = val2;
			}
			return obj;
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(FSoftObjectPath.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_ShowEffectDa, (value != null) ? ((UnrealObject)value).NativePtr : 0, 1, false);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public FSoftObjectPath HideEffectDa
	{
		get
		{
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Expected Obj, but got Unknown
			//IL_002b: Expected Obj, but got Unknown
			((UnrealObject)this).FastCheckIsValid();
			FSoftObjectPath obj = _HideEffectDa;
			if (obj == null)
			{
				FSoftObjectPath val = new FSoftObjectPath(((UnrealObject)this).NativePtr + __PropertyOffset_HideEffectDa, (UnrealObject)(object)this);
				FSoftObjectPath val2 = val;
				_HideEffectDa = val;
				obj = val2;
			}
			return obj;
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(FSoftObjectPath.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_HideEffectDa, (value != null) ? ((UnrealObject)value).NativePtr : 0, 1, false);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public FSoftObjectPath ShowMaterialDa
	{
		get
		{
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Expected Obj, but got Unknown
			//IL_002b: Expected Obj, but got Unknown
			((UnrealObject)this).FastCheckIsValid();
			FSoftObjectPath obj = _ShowMaterialDa;
			if (obj == null)
			{
				FSoftObjectPath val = new FSoftObjectPath(((UnrealObject)this).NativePtr + __PropertyOffset_ShowMaterialDa, (UnrealObject)(object)this);
				FSoftObjectPath val2 = val;
				_ShowMaterialDa = val;
				obj = val2;
			}
			return obj;
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(FSoftObjectPath.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_ShowMaterialDa, (value != null) ? ((UnrealObject)value).NativePtr : 0, 1, false);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public FSoftObjectPath HideMaterialDa
	{
		get
		{
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Expected Obj, but got Unknown
			//IL_002b: Expected Obj, but got Unknown
			((UnrealObject)this).FastCheckIsValid();
			FSoftObjectPath obj = _HideMaterialDa;
			if (obj == null)
			{
				FSoftObjectPath val = new FSoftObjectPath(((UnrealObject)this).NativePtr + __PropertyOffset_HideMaterialDa, (UnrealObject)(object)this);
				FSoftObjectPath val2 = val;
				_HideMaterialDa = val;
				obj = val2;
			}
			return obj;
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(FSoftObjectPath.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_HideMaterialDa, (value != null) ? ((UnrealObject)value).NativePtr : 0, 1, false);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool Debug
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_Debug);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_Debug) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool DisableAiSense
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_DisableAiSense);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_DisableAiSense) = value;
		}
	}

	private void InitTsVariables()
	{
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		if (!IsInitTsVariables || GlobalData.IsPlayInEditor)
		{
			IsInitTsVariables = true;
			TsRandomRadius = RandomRadius;
			TsMinWanderDistance = MinWanderDistance;
			TsMaxNavigationMillisecond = MaxNavigationMillisecond;
			TsMoveStateForWanderOrReset = MoveStateForWanderOrReset;
			TsMaxStopTime = MaxStopTime;
			TsBlinkTime = BlinkTime;
			TsUsePatrolPointPriority = UsePatrolPointPriority;
			TsShowEffectDa = ((object)ShowEffectDa.AssetPathName/*cast due to constrained. prefix*/).ToString();
			TsShowEffectDa = ((TsShowEffectDa == "None") ? "" : TsShowEffectDa);
			TsHideEffectDa = ((object)HideEffectDa.AssetPathName/*cast due to constrained. prefix*/).ToString();
			TsHideEffectDa = ((TsHideEffectDa == "None") ? "" : TsHideEffectDa);
			TsShowMaterialDa = ((object)ShowMaterialDa.AssetPathName/*cast due to constrained. prefix*/).ToString();
			TsHideMaterialDa = ((object)HideMaterialDa.AssetPathName/*cast due to constrained. prefix*/).ToString();
			TsDebug = Debug;
			TsDisableAiSense = DisableAiSense;
			SelectedTargetLocation = Vector.Create();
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
		if (((object)this).GetType() == typeof(TsTaskWander) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("ReceiveExecuteAI"), StaticClass(), ref num, ref num2))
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
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		//IL_017b: Unknown result type (might be due to invalid IL or missing references)
		//IL_018c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0191: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_026d: Unknown result type (might be due to invalid IL or missing references)
		//IL_023f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0210: Unknown result type (might be due to invalid IL or missing references)
		//IL_0215: Unknown result type (might be due to invalid IL or missing references)
		InitTsVariables();
		AiController aiController = (ownerController as TsAiController)?.AiController;
		UClassStackOnlyPtr val;
		if (aiController == null)
		{
			Log instance = Log.Instance;
			val = ((UnrealUObject)ownerController).GetClass();
			(string, object) reference = ("Type", val.GetName());
			instance.Error((ELogModule)27, (ELogAuthor)6, "[TsTaskWander]错误的Controller类型", new ReadOnlySpan<(string, object)>(in reference));
			FoundPath = false;
			return;
		}
		CharAiComp = aiController.CharAiDesignComp;
		if (CharAiComp == null)
		{
			Log instance2 = Log.Instance;
			val = ((UnrealUObject)ownerController).GetClass();
			(string, object) reference2 = ("Type", val.GetName());
			instance2.Error((ELogModule)27, (ELogAuthor)6, "[TsTaskWander]CharAiComp 未初始化", new ReadOnlySpan<(string, object)>(in reference2));
			FoundPath = false;
			return;
		}
		Nullable aiWander = aiController.AiWanderInfos?.AiWander;
		if (!aiWander.HasValue)
		{
			Log instance3 = Log.Instance;
			AiBase value = aiController.AiBase.Value;
			(string, object) reference3 = ("AiBaseId", value.Id);
			instance3.Error((ELogModule)27, (ELogAuthor)6, "[TsTaskWander]没有配置AiWander", new ReadOnlySpan<(string, object)>(in reference3));
			MoveStateActural = 2;
		}
		else
		{
			AiWander value2;
			int moveStateActural;
			if (!TsMoveStateForWanderOrReset)
			{
				value2 = aiWander.Value;
				moveStateActural = value2.ResetMoveState;
			}
			else
			{
				value2 = aiWander.Value;
				moveStateActural = value2.WanderMoveState;
			}
			MoveStateActural = moveStateActural;
			value2 = aiWander.Value;
			TsShowEffectDa = value2.ShowEffectDaPath;
			value2 = aiWander.Value;
			TsHideEffectDa = value2.HideEffectDaPath;
			value2 = aiWander.Value;
			TsShowMaterialDa = value2.ShowMaterialDaPath;
			value2 = aiWander.Value;
			TsHideMaterialDa = value2.HideMaterialDaPath;
		}
		if (aiController.AiWanderRadiusConfig.HasValue)
		{
			AiWanderRadiusConfig value3 = aiController.AiWanderRadiusConfig.Value;
			TsRandomRadius = value3.RandomRadius;
			value3 = aiController.AiWanderRadiusConfig.Value;
			TsMinWanderDistance = value3.MinWanderDistance;
		}
		CharacterActorComponent charActorComp = aiController.CharActorComp;
		FVectorDouble initLocation;
		if (TsUsePatrolPointPriority && aiController.AiPatrol.HasPatrolConfig())
		{
			Vector lastPatrolPoint = aiController.AiPatrol.GetLastPatrolPoint();
			if (lastPatrolPoint != null)
			{
				initLocation = lastPatrolPoint.ToUeVector(false);
			}
			else
			{
				Vector initLocation2 = aiController.CharActorComp.GetInitLocation();
				initLocation = new FVectorDouble((double)initLocation2.X, (double)initLocation2.Y, (double)initLocation2.Z);
			}
		}
		else
		{
			Vector initLocation3 = aiController.CharActorComp.GetInitLocation();
			initLocation = new FVectorDouble((double)initLocation3.X, (double)initLocation3.Y, (double)initLocation3.Z);
		}
		bool force3DMoveAndFacing = CharAiComp.Force3DMoveAndFacing;
		if (force3DMoveAndFacing)
		{
			Find3DNavPoint(in initLocation, charActorComp);
		}
		else
		{
			FindGroundNavPoint(ownerController, in initLocation, charActorComp);
		}
		CheckPreLocationDistance(charActorComp, 0f);
		switch (MoveStateActural)
		{
		case 1:
		case 2:
		{
			ECharMoveState eCharMoveState = ((MoveStateActural == 1) ? ECharMoveState.Walk : ECharMoveState.Run);
			if (!(force3DMoveAndFacing ? Execute3DMove(charActorComp, eCharMoveState) : ExecuteGroundMove(ownerController, charActorComp, eCharMoveState)))
			{
				return;
			}
			CurrentNavigationIndex = 1;
			NavigationEndTime = Time.Instance.WorldTime + (double)TsMaxNavigationMillisecond;
			break;
		}
		case 3:
			BlinkMoveBegin(charActorComp);
			break;
		case 4:
			UseSkill(charActorComp, aiWander);
			break;
		}
		if (TsDisableAiSense)
		{
			SetAiSceneEnable(aiController, enable: false);
		}
		CharacterActorComponent actorComp = charActorComp;
		int moveStateActural2 = MoveStateActural;
		bool flag = (uint)(moveStateActural2 - 1) <= 1u;
		AiControllerLibrary.SetRootMotionSuppressed(actorComp, flag && CharAiComp.Force3DMoveAndFacing, ref RootMotionSuppressState);
	}

	private bool Execute3DMove(CharacterActorComponent character, ECharMoveState speedState)
	{
		if (!FoundPath && !HandlePathNotFound(character))
		{
			return false;
		}
		AiControllerLibrary.Apply3DMoveState(character, speedState);
		return true;
	}

	private bool ExecuteGroundMove(AAIController? ownerController, CharacterActorComponent character, ECharMoveState moveState)
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		if (NavigationPath == null)
		{
			NavigationPath = new List<Vector>();
		}
		BaseUnifiedStateComponent component = ((EntityComponent)character).Entity.GetComponent<BaseUnifiedStateComponent>();
		FVectorDouble val = ((component != null && component.PositionState == ECharPositionState.Ground) ? character.FloorLocation.ToUeVector(false) : character.ActorLocation);
		FoundPath = AiControllerLibrary.NavigationFindPath((UObject)(object)ownerController, val, SelectedTargetLocation.ToUeVector(false), NavigationPath);
		if (!FoundPath && !HandlePathNotFound(character))
		{
			return false;
		}
		BaseUnifiedStateComponent baseUnifiedStateComponent = ((EntityComponent)character).Entity.CheckGetComponent<BaseUnifiedStateComponent>();
		if (((EntityComponent)baseUnifiedStateComponent).Valid)
		{
			baseUnifiedStateComponent.SetMoveState(moveState);
		}
		return true;
	}

	private bool HandlePathNotFound(CharacterActorComponent character)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		if (TsMoveStateForWanderOrReset)
		{
			Finish(bSuccess: false);
			return false;
		}
		if (BlinkMoveBegin(character, bForce: true))
		{
			Log instance = Log.Instance;
			UClassStackOnlyPtr val = ((UnrealUObject)((UBTTask_BlueprintBase)this).AIOwner).GetClass();
			(string, object) reference = ("Type", val.GetName());
			instance.Warn((ELogModule)27, (ELogAuthor)58, "[TsTaskWander]AiWander怪物复位寻路失败", new ReadOnlySpan<(string, object)>(in reference));
			return false;
		}
		return true;
	}

	private void Find3DNavPoint(in FVectorDouble initLocation, CharacterActorComponent character)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		float num = Math.Max(0f, TsMinWanderDistance);
		float num2 = Math.Max(num, TsRandomRadius);
		float num3 = num * num * num;
		float num4 = num2 * num2 * num2;
		float num5 = TsMinWanderDistance * TsMinWanderDistance;
		FVectorDouble actorLocation = character.ActorLocation;
		for (int num6 = 5; num6 > 0; num6--)
		{
			double num7 = Math.Cbrt(MathUtils.Instance.GetRandomFloatNumber(num3, num4));
			float randomFloatNumber = MathUtils.Instance.GetRandomFloatNumber(-1f, 1f);
			double num8 = Math.Sqrt(Math.Max(0f, 1f - randomFloatNumber * randomFloatNumber));
			float randomFloatNumber2 = MathUtils.Instance.GetRandomFloatNumber(0f, (float)Math.PI * 2f);
			FVectorDouble target = new FVectorDouble(initLocation.X + num7 * num8 * Math.Cos(randomFloatNumber2), initLocation.Y + num7 * num8 * Math.Sin(randomFloatNumber2), initLocation.Z + num7 * (double)randomFloatNumber);
			if ((!CharAiComp.InWater || AiWaterHelper.TryClampPoint(character, ref target, 0f)) && FVectorDouble.DistSquared(ref target, ref actorLocation) > (double)num5 && AiLibrary.IsFlightPathClear(character, in target))
			{
				SelectedTargetLocation.FromUeVector(ref target);
				FoundPath = true;
				return;
			}
		}
		SelectedTargetLocation.FromUeVector(ref initLocation);
		FoundPath = !TsMoveStateForWanderOrReset;
	}

	private void FindGroundNavPoint(AAIController? ownerController, in FVectorDouble initLocation, CharacterActorComponent character)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		bool flag = character.MoveComp?.IsStandardGravity ?? true;
		float num = TsMinWanderDistance * TsMinWanderDistance;
		bool flag2 = false;
		FVectorDouble actorLocation = character.ActorLocation;
		for (int num2 = 5; num2 > 0; num2--)
		{
			FVectorDouble val = default;
			bool flag3;
			if (flag)
			{
				flag3 = UNavigationSystemV1.D_K2_GetRandomLocationInNavigableRadius((UObject)(object)ownerController, ref initLocation, ref val, TsRandomRadius, (ANavigationData)null, default(TSubclassOf<UNavigationQueryFilter>));
				SelectedTargetLocation.FromUeVector(ref val);
			}
			else
			{
				flag3 = true;
				float randomFloatNumber = MathUtils.Instance.GetRandomFloatNumber(0f, (float)Math.PI * 2f);
				SelectedTargetLocation.Set(Math.Cos(randomFloatNumber), Math.Sin(randomFloatNumber), 0.0);
				character.ActorQuatProxy.RotateVector(SelectedTargetLocation, SelectedTargetLocation);
				double num3 = Math.Sqrt(MathUtils.Instance.GetRandomFloatNumber(num, TsRandomRadius * TsRandomRadius));
				SelectedTargetLocation.MultiplyEqual(num3);
				SelectedTargetLocation.AdditionEqual(character.FloorLocation);
				val = SelectedTargetLocation.ToUeVector(false);
			}
			if (flag3 && Vector.DistSquared(SelectedTargetLocation, character.ActorLocationProxy) > (double)(TsMinWanderDistance * TsMinWanderDistance))
			{
				flag2 = true;
				break;
			}
		}
		FVectorDouble val2 = SelectedTargetLocation.ToUeVector(false);
		if (FVectorDouble.DistSquared(ref val2, ref actorLocation) <= (double)(TsRandomRadius * TsRandomRadius))
		{
			flag2 = true;
		}
		if (flag2)
		{
			FoundPath = true;
			return;
		}
		NavigationPath = null;
		SelectedTargetLocation.FromUeVector(ref initLocation);
		FoundPath = false;
	}

	private void SetAiSceneEnable(AiController aiController, bool enable)
	{
		if (!TsMoveStateForWanderOrReset && aiController.AiPerception is AiPerception aiPerception)
		{
			aiPerception.SetAllAiSenseEnable(enable);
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
		if (((object)this).GetType() == typeof(TsTaskWander) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("ReceiveTickAI"), StaticClass(), ref num, ref num2))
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
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_026d: Unknown result type (might be due to invalid IL or missing references)
		//IL_026f: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ce: Unknown result type (might be due to invalid IL or missing references)
		AiController aiController = (ownerController as TsAiController)?.AiController;
		if (aiController == null || aiController.CharAiDesignComp == null)
		{
			((UBTTask_BlueprintBase)this).FinishExecute(false);
			return;
		}
		if (!FoundPath && !InBlink)
		{
			Finish(bSuccess: false);
			return;
		}
		CharacterActorComponent charActorComp = aiController.CharActorComp;
		CharacterAiComponent charAiDesignComp = aiController.CharAiDesignComp;
		bool force3DMoveAndFacing = charAiDesignComp.Force3DMoveAndFacing;
		AiControllerLibrary.SetRootMotionSuppressed(charActorComp, force3DMoveAndFacing && !InBlink, ref RootMotionSuppressState);
		if (TsDebug)
		{
			DrawDebugPath(charActorComp);
		}
		if (InBlink)
		{
			BlinkMoveTick(charActorComp, deltaSeconds);
			return;
		}
		UClassStackOnlyPtr val;
		if (!TsMoveStateForWanderOrReset && Time.Instance.WorldTime > NavigationEndTime)
		{
			Log instance = Log.Instance;
			val = ((UnrealUObject)ownerController).GetClass();
			(string, object) reference = ("Type", val.GetName());
			instance.Warn((ELogModule)27, (ELogAuthor)58, "[TsTaskWander]AiWander怪物复位超时，瞬移回目标点", new ReadOnlySpan<(string, object)>(in reference));
			if (BlinkMoveBegin(charActorComp, bForce: true))
			{
				return;
			}
		}
		AiWander value = aiController.AiWanderInfos.AiWander.Value;
		if (force3DMoveAndFacing)
		{
			FVectorDouble val2 = SelectedTargetLocation.ToUeVector(false);
			FVectorDouble actorLocation = charActorComp.ActorLocation;
			FVectorDouble moveDirect = (ref val2) - (ref actorLocation);
			if (moveDirect.Size() <= (double)value.CompleteDistance)
			{
				Finish(bSuccess: true);
				return;
			}
			if (moveDirect.SizeSquared() > 9.99999993922529E-09)
			{
				moveDirect.Normalize(9.99999993922529E-09);
			}
			AiControllerLibrary.Apply3DMoveInput(charAiDesignComp, charActorComp, (MoveStateActural == 1) ? ECharMoveState.Walk : ECharMoveState.Run, in moveDirect, in moveDirect, value.TurnSpeed);
		}
		else
		{
			List<Vector> navigationPath = NavigationPath;
			Vector val3 = ((navigationPath != null && (uint)CurrentNavigationIndex < (uint)navigationPath.Count) ? navigationPath[CurrentNavigationIndex] : null);
			FVectorDouble val2 = (val3 ?? SelectedTargetLocation).ToUeVector(false);
			FVectorDouble actorLocation = charActorComp.ActorLocation;
			FVectorDouble val4 = (ref val2) - (ref actorLocation);
			val4.Z = 0.0;
			if (val4.Size() <= (double)value.CompleteDistance)
			{
				if (val3 != null)
				{
					CurrentNavigationIndex++;
				}
				if (val3 == null || CurrentNavigationIndex == navigationPath?.Count)
				{
					Finish(bSuccess: true);
					return;
				}
			}
			if (val4.SizeSquared() > 9.99999993922529E-09)
			{
				val4.Normalize(9.99999993922529E-09);
			}
			charActorComp.SetInputDirect(OneOf<Vector, FVectorDouble, FVector>.op_Implicit(val4), clearGravityDirect: true);
			TmpMoveDirectProxy.FromUeVector(ref val4);
			AiControllerLibrary.TurnToDirect(charActorComp, TmpMoveDirectProxy, value.TurnSpeed);
		}
		if (!TsMoveStateForWanderOrReset && !CheckPreLocationDistance(charActorComp, deltaSeconds))
		{
			Log instance2 = Log.Instance;
			val = ((UnrealUObject)ownerController).GetClass();
			(string, object) reference2 = ("Type", val.GetName());
			instance2.Warn((ELogModule)27, (ELogAuthor)58, "[TsTaskWander]AiWander怪物游荡卡住超时，瞬移回目标点", new ReadOnlySpan<(string, object)>(in reference2));
			BlinkMoveBegin(charActorComp, bForce: true);
		}
	}

	protected override void OnClear()
	{
		if (((UBTTask_BlueprintBase)this).AIOwner is TsAiController tsAiController)
		{
			AiControllerLibrary.ClearInput(tsAiController);
			AiControllerLibrary.RestoreRootMotion(tsAiController.AiController?.CharActorComp, ref RootMotionSuppressState);
			if (TsDisableAiSense)
			{
				SetAiSceneEnable(tsAiController.AiController, enable: true);
			}
			TsBaseCharacter actor = tsAiController.AiController.CharActorComp.Actor;
			if (InBlink)
			{
				((AActor)actor).SetActorEnableCollision(true);
				Log.Instance.Info((ELogModule)27, (ELogAuthor)58, "[TsTaskWander]AiWander[OnClear]怪物闪烁导致Actor碰撞为True", new ReadOnlySpan<(string, object)>(("Actor:", (object)actor)));
			}
			CharRenderingComponent charRenderingComponent = actor.CharRenderingComponent;
			if (HideMaterialData > 0)
			{
				charRenderingComponent.RemoveMaterialControllerData(HideMaterialData.Value);
				charRenderingComponent.ResetAllRenderingState();
			}
			if (ShowMaterialData > 0)
			{
				charRenderingComponent.RemoveMaterialControllerData(ShowMaterialData.Value);
				charRenderingComponent.ResetAllRenderingState();
			}
			if (!TsMoveStateForWanderOrReset)
			{
				Entity entity = ((EntityComponent)tsAiController.AiController.CharActorComp).Entity;
				EventSystem.Instance.EmitWithTarget(entity, EEventName.AiTaskWanderForResetEnd);
			}
		}
		NavigationPath = null;
		FoundPath = false;
		InBlink = false;
		BlinkTimeCount = 0f;
		StopTimeCount = 0f;
		HideMaterialData = null;
		ShowMaterialData = null;
	}

	private bool CheckPreLocationDistance(CharacterActorComponent actor, float deltaSeconds)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		if (PreLocation == null)
		{
			PreLocation = Vector.Create((IVector)(object)actor.ActorLocation);
			StopTimeCount = 0f;
			return true;
		}
		Vector actorLocationProxy = actor.ActorLocationProxy;
		if (Vector.DistSquared(PreLocation, actorLocationProxy) < 0.0010000000474974513)
		{
			StopTimeCount += deltaSeconds;
		}
		else
		{
			StopTimeCount = 0f;
		}
		PreLocation.DeepCopy(actorLocationProxy);
		if (StopTimeCount > TsMaxStopTime)
		{
			return false;
		}
		return true;
	}

	private bool BlinkMoveBegin(CharacterActorComponent actor, bool bForce = false)
	{
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		if ((MoveStateActural == 3) | bForce)
		{
			if (bForce)
			{
				MoveStateActural = 3;
			}
			InBlink = true;
			BlinkTimeCount = 0f;
			ShowMaterialData = null;
			HideMaterialData = null;
			((AActor)actor.Actor).SetActorEnableCollision(false);
			Log.Instance.Info((ELogModule)27, (ELogAuthor)58, "[TsTaskWander]AiWander[BlinkMoveBegin]怪物闪烁导致Actor碰撞为False", new ReadOnlySpan<(string, object)>(("Actor:", (object)((UnrealUObject)actor.Actor).GetName())));
			if (TsHideEffectDa != "")
			{
				int id = EffectSystem.Instance.SpawnEffect((UObject?)(object)GlobalData.World, new Nullable(MathUtils.Instance.DefaultTransformDouble), TsHideEffectDa, "[TsTaskWander.BlinkMoveBegin] hideEffect", new EffectContext(((ObjectBase)((EntityComponent)actor).Entity).Id));
				OneOf<KuroEffectActorHandle, AActor> effectActor = EffectSystem.Instance.GetEffectActor(id);
				if (effectActor.IsValid())
				{
					FHitResult sweepHitResult = null;
					effectActor.D_K2_SetActorLocation(actor.ActorLocation, bSweep: false, ref sweepHitResult, bTeleport: false);
				}
				else
				{
					Log.Instance.Warn((ELogModule)27, (ELogAuthor)58, "[TsTaskWander]AiWander瞬移隐藏特效生成失败。", new ReadOnlySpan<(string, object)>(("Type", (object)((UnrealUObject)actor.Actor).GetName())));
				}
			}
			if (TsHideMaterialDa != "")
			{
				ResourceSystem.Instance.LoadAsync<PD_CharacterControllerData_C>(TsHideMaterialDa, (Action<PD_CharacterControllerData_C, string>)((PD_CharacterControllerData_C? hideMaterial, string _) =>
				{
					if (hideMaterial != null)
					{
						HideMaterialData = actor.Actor.CharRenderingComponent.AddMaterialControllerData((UObject?)(object)hideMaterial);
					}
					else
					{
						HideMaterialData = 0;
						Log.Instance.Warn((ELogModule)27, (ELogAuthor)58, "[TsTaskWander]AiWander瞬移隐藏材质生成失败", new ReadOnlySpan<(string, object)>(("Type", (object)((UnrealUObject)actor.Actor).GetName())));
					}
				}), 100, "js_undefined");
			}
			else
			{
				HideMaterialData = -1;
			}
			return true;
		}
		return false;
	}

	private void BlinkMoveTick(CharacterActorComponent actor, float deltaSeconds)
	{
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0237: Unknown result type (might be due to invalid IL or missing references)
		BlinkTimeCount += deltaSeconds;
		if (BlinkTimeCount >= TsBlinkTime - 1f && !ShowMaterialData.HasValue)
		{
			actor.SetActorLocation(SelectedTargetLocation.ToUeVector(false), "脱战节点.执行瞬移重置位置", sweep: false);
			actor.FixBornLocation("脱战节点.修正角色地面位置");
			((AActor)actor.Actor).SetActorEnableCollision(true);
			Log.Instance.Info((ELogModule)27, (ELogAuthor)58, "[TsTaskWander]AiWander[BlinkMoveTick]怪物闪烁导致Actor碰撞为True", new ReadOnlySpan<(string, object)>(("Actor:", (object)((UnrealUObject)actor.Actor).GetName())));
			ResetAiInfo(actor);
			if (TsShowEffectDa != "")
			{
				int id = EffectSystem.Instance.SpawnEffect((UObject?)(object)GlobalData.World, new Nullable(MathUtils.Instance.DefaultTransformDouble), TsShowEffectDa, "[TsTaskWander.BlinkMoveTick] showEffect", new EffectContext(((ObjectBase)((EntityComponent)actor).Entity).Id));
				OneOf<KuroEffectActorHandle, AActor> effectActor = EffectSystem.Instance.GetEffectActor(id);
				if (effectActor.IsValid())
				{
					FHitResult sweepHitResult = null;
					effectActor.D_K2_SetActorLocation(actor.ActorLocation, bSweep: false, ref sweepHitResult, bTeleport: false);
				}
				else
				{
					Log.Instance.Warn((ELogModule)27, (ELogAuthor)58, "[TsTaskWander]AiWander瞬移显示特效生成失败", new ReadOnlySpan<(string, object)>(("Type", (object)((UnrealUObject)actor.Actor).GetName())));
				}
			}
			if (HideMaterialData.HasValue && HideMaterialData.Value > 0)
			{
				actor.Actor.CharRenderingComponent.RemoveMaterialControllerData(HideMaterialData.Value);
				HideMaterialData = null;
			}
			if (TsShowMaterialDa != "")
			{
				ResourceSystem.Instance.LoadAsync<PD_CharacterControllerData_C>(TsShowMaterialDa, (Action<PD_CharacterControllerData_C, string>)((PD_CharacterControllerData_C? showMaterial, string _) =>
				{
					if (showMaterial != null)
					{
						ShowMaterialData = actor.Actor.CharRenderingComponent.AddMaterialControllerData((UObject?)(object)showMaterial);
					}
					else
					{
						ShowMaterialData = -1;
						Log.Instance.Warn((ELogModule)27, (ELogAuthor)58, "[TsTaskWander]AiWander瞬移显示材质生成失败", new ReadOnlySpan<(string, object)>(("Type", (object)((UnrealUObject)actor.Actor).GetName())));
					}
				}), 100, "js_undefined");
			}
			else
			{
				ShowMaterialData = -1;
			}
			actor.SetInputDirect(OneOf<Vector, FVectorDouble, FVector>.op_Implicit(Vector.ZeroVectorProxy));
		}
		if (BlinkTimeCount >= TsBlinkTime)
		{
			BlinkMoveEnd(actor);
		}
	}

	private bool BlinkMoveEnd(CharacterActorComponent actor)
	{
		if (InBlink)
		{
			InBlink = false;
			if (!((AActor)actor.Actor).bActorEnableCollision)
			{
				Log.Instance.Error((ELogModule)27, (ELogAuthor)58, "[TsTaskWander]AiWander[BlinkMoveEnd]怪物闪烁此刻Actor碰撞不应该为False,查看[BlinkMoveTick]是否置为True", new ReadOnlySpan<(string, object)>(("Actor:", (object)((UnrealUObject)actor.Actor).GetName())));
			}
			if (ShowMaterialData.HasValue && ShowMaterialData.Value > 0)
			{
				actor.Actor.CharRenderingComponent.RemoveMaterialControllerData(ShowMaterialData.Value);
				ShowMaterialData = null;
			}
			actor.Actor.CharRenderingComponent.ResetAllRenderingState();
			Finish(bSuccess: true);
			return true;
		}
		return false;
	}

	private void UseSkill(CharacterActorComponent actor, Nullable aiWander)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		CharacterSkillComponent component = ((EntityComponent)actor).Entity.GetComponent<CharacterSkillComponent>();
		if (!((EntityComponent)component).Valid || !aiWander.HasValue)
		{
			Finish(bSuccess: false);
			return;
		}
		AiWander value = aiWander.Value;
		bool bSuccess = component.BeginSkill(value.MoveStateGA, new SkillParam
		{
			Reason = "TsTaskWander.UseSkill"
		});
		Finish(bSuccess);
	}

	private void ResetAiInfo(CharacterActorComponent actor)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		Nullable val = ((EntityComponent)actor).Entity.GetComponent<CreatureDataComponent>()?.GetRotation();
		if (val.HasValue)
		{
			actor.SetActorRotation(val.Value, "脱战节点.重置为基础方法", sweep: false);
		}
	}

	private void DrawDebugPath(CharacterActorComponent actor)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		List<Vector> navigationPath = NavigationPath;
		if (navigationPath != null && navigationPath.Count == 0)
		{
			return;
		}
		FVectorDouble val = SelectedTargetLocation.ToUeVector(false);
		UKismetSystemLibrary.D_DrawDebugSphere((UObject)(object)actor.Actor, val, 40f, 10, (Nullable)ColorUtils.LinearGreen, 0f, 2f);
		UKismetSystemLibrary.D_DrawDebugLine((UObject)(object)actor.Actor, actor.ActorLocation, val, ColorUtils.LinearGreen, 0f, 2f);
		if (navigationPath == null)
		{
			return;
		}
		int count = navigationPath.Count;
		int num = 0;
		foreach (Vector item in navigationPath)
		{
			UKismetSystemLibrary.D_DrawDebugSphere((UObject)(object)actor.Actor, item.ToUeVector(false), 30f, 10, (Nullable)ColorUtils.LinearRed, 0f, 2f);
			num++;
			if (num < count)
			{
				UKismetSystemLibrary.D_DrawDebugLine((UObject)(object)actor.Actor, item.ToUeVector(false), navigationPath[num].ToUeVector(false), ColorUtils.LinearRed, 0f, 2f);
			}
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/AI/BehaviorTree/Task/TsTaskWander.TsTaskWander_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public TsTaskWander()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public TsTaskWander(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected TsTaskWander(nint NativeObjectPtr)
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
