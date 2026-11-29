using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text.Json;
using Aki.Config;
using AkiClient.Game.Aki.Character.BaseCharacter;
using AkiClient.Game.Aki.Character.Monster.Common;
using CSharpScript.Game.NewWorld.Character.Common.Component;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/AI/Controller/TsAiController.TsAiController_C")]
public class TsAiController : AKuroAIController, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 3)]
	protected ref struct __状态切换时_FunctionParams
	{
		[FieldOffset(0)]
		public byte oldState;

		[FieldOffset(1)]
		public byte newState;

		[FieldOffset(2)]
		public bool isAutonomousProxy;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __渲染状态改变时_FunctionParams
	{
		[FieldOffset(0)]
		public bool wasRendered;
	}

	[StructLayout(LayoutKind.Explicit, Size = 192)]
	protected ref struct __AddComplicatedEventBinder_FunctionParams
	{
		[FieldOffset(0)]
		public byte conditions;

		[FieldOffset(184)]
		public nint eventBinder;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __AddSceneItemDestroyEventBinder_FunctionParams
	{
		[FieldOffset(0)]
		public float distance;

		[FieldOffset(8)]
		public nint eventBinder;
	}

	[StructLayout(LayoutKind.Explicit, Size = 40)]
	protected ref struct __AddLevelVarBoolEventBinder_FunctionParams
	{
		[FieldOffset(0)]
		public byte levelVar;

		[FieldOffset(32)]
		public nint eventBinder;
	}

	[StructLayout(LayoutKind.Explicit, Size = 40)]
	protected ref struct __AddLevelVarIntEventBinder_FunctionParams
	{
		[FieldOffset(0)]
		public byte levelVar;

		[FieldOffset(32)]
		public nint eventBinder;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __AddHateEventBinder_FunctionParams
	{
		[FieldOffset(0)]
		public nint handler;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __AddPerceptionEventBinder_FunctionParams
	{
		[FieldOffset(0)]
		public nint handler;
	}

	[StructLayout(LayoutKind.Explicit, Size = 3)]
	protected ref struct __SetPerceptionEventState_FunctionParams
	{
		[FieldOffset(0)]
		public bool includeFriend;

		[FieldOffset(1)]
		public bool includeEnemy;

		[FieldOffset(2)]
		public bool includeNeutral;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __AddHateOutRangeEventBinder_FunctionParams
	{
		[FieldOffset(0)]
		public nint handler;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __ActivateSkillGroup_FunctionParams
	{
		[FieldOffset(0)]
		public int skillGroupIndex;

		[FieldOffset(4)]
		public bool activate;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __AddSkillCd_FunctionParams
	{
		[FieldOffset(0)]
		public int skillInfoId;

		[FieldOffset(4)]
		public float cdAdd;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __AicApplyBuff_FunctionParams
	{
		[FieldOffset(0)]
		public long buffId;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __AicApplyBuffToTarget_FunctionParams
	{
		[FieldOffset(0)]
		public int targetId;

		[FieldOffset(8)]
		public long buffId;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __AicRemoveBuff_FunctionParams
	{
		[FieldOffset(0)]
		public long buffId;
	}

	[StructLayout(LayoutKind.Explicit, Size = 12)]
	protected ref struct __AicAddTag_FunctionParams
	{
		[FieldOffset(0)]
		public FGameplayTag tag;
	}

	[StructLayout(LayoutKind.Explicit, Size = 12)]
	protected ref struct __AicRemoveTag_FunctionParams
	{
		[FieldOffset(0)]
		public FGameplayTag tag;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __SetBattleWanderTime_FunctionParams
	{
		[FieldOffset(0)]
		public float min;

		[FieldOffset(4)]
		public float max;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __SetBattleWanderIndex_FunctionParams
	{
		[FieldOffset(0)]
		public int index;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __AddBattleWanderEndTime_FunctionParams
	{
		[FieldOffset(0)]
		public float addTime;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __SetAiSenseEnable_FunctionParams
	{
		[FieldOffset(0)]
		public int index;

		[FieldOffset(4)]
		public bool enable;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __AddOrRemoveAiSense_FunctionParams
	{
		[FieldOffset(0)]
		public int aiSenseId;

		[FieldOffset(4)]
		public bool add;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __EnableAiSenseByType_FunctionParams
	{
		[FieldOffset(0)]
		public int type;

		[FieldOffset(4)]
		public bool enable;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __SetAiHateConfig_FunctionParams
	{
		[FieldOffset(0)]
		public FString configId;
	}

	[StructLayout(LayoutKind.Explicit, Size = 12)]
	protected ref struct __ChangeHatred_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(4)]
		public float rate;

		[FieldOffset(8)]
		public float abs;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __ClearHatred_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __AddAlertEventBinder_FunctionParams
	{
		[FieldOffset(0)]
		public nint eventBinder;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __SetAiAlertConfig_FunctionParams
	{
		[FieldOffset(0)]
		public FString configId;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __SetAiEnable_FunctionParams
	{
		[FieldOffset(0)]
		public bool enable;

		[FieldOffset(8)]
		public FString key;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __TestChangeAi_FunctionParams
	{
		[FieldOffset(0)]
		public FString id;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __LogReport_FunctionParams
	{
		[FieldOffset(0)]
		public int logId;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __逻辑主控_FunctionParams
	{
		[FieldOffset(0)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __移动主控_FunctionParams
	{
		[FieldOffset(0)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __检查状态机状态_FunctionParams
	{
		[FieldOffset(0)]
		public byte states;

		[FieldOffset(16)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __切换状态机状态_FunctionParams
	{
		[FieldOffset(0)]
		public byte states;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __GetCoolDownDone_FunctionParams
	{
		[FieldOffset(0)]
		public int id;

		[FieldOffset(4)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __GetCoolDownRemainTime_FunctionParams
	{
		[FieldOffset(0)]
		public int id;

		[FieldOffset(4)]
		public float __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __SetCoolDown_FunctionParams
	{
		[FieldOffset(0)]
		public int id;

		[FieldOffset(4)]
		public float cd;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __InitCooldownEvent_FunctionParams
	{
		[FieldOffset(0)]
		public int id;

		[FieldOffset(8)]
		public nint eventBinder;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __StartCooldownTimer_FunctionParams
	{
		[FieldOffset(0)]
		public int id;

		[FieldOffset(4)]
		public float duration;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __GetDebugStateMachine_FunctionParams
	{
		[FieldOffset(0)]
		public byte output;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __GetDebugText_FunctionParams
	{
		[FieldOffset(0)]
		public byte __Result;
	}

	[StaticVariableRuleIgnore]
	private static readonly Vector TmpVector = Vector.Create();

	[StaticVariableRuleIgnore]
	private static readonly Vector TmpVector2 = Vector.Create();

	[StaticVariableRuleIgnore]
	private static readonly Vector TmpVector3 = Vector.Create();

	private CharacterAiComponent? CharAiDesignComp;

	private BaseTagComponent? CharTagComp;

	private CharacterBuffComponent? CharBuffComp;

	private CharacterStateMachineNewComponent? CharStateMachineComp;

	public AiController? AiController;

	private bool IsBTRunningStateDirty;

	private const float DRAW_ARROW_SIZE = 100f;

	private const float DRAW_LINE_THICKNESS = 3f;

	private const float ARROW_LENGTH_SUB = 20f;

	private const int DEFAULT_SEGMENTS = 24;

	[StaticVariableRuleIgnore]
	private static readonly FLinearColor initLocationColor = new FLinearColor(0.5f, 0.5f, 0.5f, 1f);

	[StaticVariableRuleIgnore]
	private static readonly FLinearColor targetLinkColor = new FLinearColor(1f, 0f, 0f, 1f);

	[StaticVariableRuleIgnore]
	private static readonly FLinearColor teamMemberLinkColor = new FLinearColor(0f, 1f, 0f, 1f);

	[StaticVariableRuleIgnore]
	private static readonly FLinearColor allyLinkColor = new FLinearColor(0.6f, 1f, 0.6f, 1f);

	[StaticVariableRuleIgnore]
	private static readonly FLinearColor neutralLinkColor = new FLinearColor(1f, 1f, 0f, 1f);

	[StaticVariableRuleIgnore]
	private static readonly FLinearColor enemyLinkColor = new FLinearColor(1f, 0f, 1f, 1f);

	[StaticVariableRuleIgnore]
	private static readonly FLinearColor areaCenterColor = new FLinearColor(0f, 1f, 1f, 1f);

	[StaticVariableRuleIgnore]
	private static readonly FLinearColor minHateAreaColor = new FLinearColor(1f, 0f, 1f, 1f);

	[StaticVariableRuleIgnore]
	private static readonly FLinearColor maxHateAreaColor = new FLinearColor(0f, 1f, 1f, 1f);

	[StaticVariableRuleIgnore]
	private static readonly FLinearColor minHateInitAreaColor = new FLinearColor(1f, 0f, 0f, 1f);

	[StaticVariableRuleIgnore]
	private static readonly FLinearColor maxHateInitAreaColor = new FLinearColor(0f, 1f, 0f, 1f);

	[StaticVariableRuleIgnore]
	private static readonly Stat StatSetAiHateConfig = Stat.Create("SetAiHateConfig", "", "");

	public const string __ObjectPath = "/Game/Aki/TypeScript/Game/AI/Controller/TsAiController.TsAiController_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static int __PropertyOffset_BehaviorTree;

	private static int __PropertyOffset_StateMachineGroup;

	[UProperty(/*Could not decode attribute arguments.*/)]
	private unsafe UBehaviorTree? BehaviorTree
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UBehaviorTree>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_BehaviorTree));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_BehaviorTree), (IUnrealUObject)(object)value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe UKuroStateMachineGroup? StateMachineGroup => BuiltinUtils.ObjectPropertyGetter<UKuroStateMachineGroup>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_StateMachineGroup));

	public Entity? GetEntity()
	{
		CharacterAiComponent? charAiDesignComp = CharAiDesignComp;
		if (charAiDesignComp == null)
		{
			return null;
		}
		return ((EntityComponent)charAiDesignComp).Entity;
	}

	public CharacterAiComponent? GetAiComp()
	{
		return CharAiDesignComp;
	}

	public bool SetupBehaviorTree(UBehaviorTree? behaviorTree)
	{
		if (BehaviorTree == behaviorTree && !IsBTRunningStateDirty)
		{
			UBrainComponent brainComponent = ((AAIController)this).BrainComponent;
			if (brainComponent != null && brainComponent.IsRunning())
			{
				return false;
			}
		}
		CharAiDesignComp?.ClearBehaviorTreeBubble();
		if (behaviorTree == null || !((UnrealObject)behaviorTree).IsValid() || !((AAIController)this).RunBehaviorTree(behaviorTree))
		{
			IsBTRunningStateDirty = true;
			return false;
		}
		BehaviorTree = behaviorTree;
		IsBTRunningStateDirty = false;
		return true;
	}

	public bool IsBehaviorTreeRunning(UBehaviorTree behaviorTree)
	{
		if (BehaviorTree == behaviorTree && !IsBTRunningStateDirty)
		{
			UBrainComponent brainComponent = ((AAIController)this).BrainComponent;
			if (brainComponent == null)
			{
				return false;
			}
			return brainComponent.IsRunning();
		}
		return false;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe override void ReceiveUnPossess(APawn? UnpossessedPawn)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsAiController) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("ReceiveUnPossess"), StaticClass(), ref num, ref num2))
		{
			ReceiveUnPossess_Implementation(UnpossessedPawn);
			return;
		}
		__ReceiveUnPossess_FunctionParams* ptr = (__ReceiveUnPossess_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		((__ReceiveUnPossess_FunctionParams)ptr).UnpossessedPawn = ((UnpossessedPawn != null) ? ((UnrealObject)UnpossessedPawn).NativePtr : 0);
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
	}

	protected virtual void ReceiveUnPossess_Implementation(APawn? UnpossessedPawn)
	{
		IsBTRunningStateDirty = true;
	}

	public void InitAiController(CharacterAiComponent aiComp)
	{
		CharAiDesignComp = aiComp;
		AiController = aiComp.AiController;
		CharBuffComp = ((EntityComponent)aiComp).Entity.GetComponent<CharacterBuffComponent>();
		CharTagComp = ((EntityComponent)aiComp).Entity.GetComponent<BaseTagComponent>();
		CharStateMachineComp = ((EntityComponent)aiComp).Entity.GetComponent<CharacterStateMachineNewComponent>();
	}

	public void DrawDebugLines(float deltaSeconds)
	{
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
		CharacterAiComponent? charAiDesignComp = CharAiDesignComp;
		if (charAiDesignComp == null || !((EntityComponent)charAiDesignComp).Valid)
		{
			return;
		}
		Vector actorLocationProxy = AiController.CharActorComp.ActorLocationProxy;
		EntityHandle currentTarget = AiController.AiHateList.GetCurrentTarget();
		DrawPerception(actorLocationProxy, currentTarget);
		if (currentTarget != null && currentTarget.Valid)
		{
			CharacterActorComponent component = ((Entity)currentTarget.Entity).GetComponent<CharacterActorComponent>();
			DrawArrow(actorLocationProxy, component.ActorLocationProxy, targetLinkColor);
			AiAreaMemberData aiTeamAreaMemberData = AiController.AiTeam.GetAiTeamAreaMemberData(AiController);
			if (aiTeamAreaMemberData != null && aiTeamAreaMemberData.IsAttacker)
			{
				TmpVector.DeepCopy(actorLocationProxy);
				GravityUtils.Instance.AddZnInGravityForActor(AiController.CharActorComp, TmpVector, AiController.CharActorComp.HalfHeight);
				UKismetSystemLibrary.D_DrawDebugBox((UObject)(object)this, TmpVector.ToUeVector(false), new FVectorDouble(10.0, 10.0, 10.0), enemyLinkColor, AiController.CharActorComp.ActorRotation, 0f, 3f);
			}
			if (aiTeamAreaMemberData != null && aiTeamAreaMemberData.AreaIndex >= 0)
			{
				Vector tmpVector = TmpVector3;
				Vector tmpVector2 = TmpVector2;
				tmpVector.DeepCopy(actorLocationProxy);
				GravityUtils.Instance.AddZnInGravityForActor(AiController.CharActorComp, tmpVector, 10f - AiController.CharActorComp.HalfHeight);
				float num = (aiTeamAreaMemberData.CachedControllerYaw + aiTeamAreaMemberData.AngleCenter) * ((float)Math.PI / 180f);
				tmpVector2.Set(Math.Cos(num) * (double)aiTeamAreaMemberData.DistanceCenter, Math.Sin(num) * (double)aiTeamAreaMemberData.DistanceCenter, 0.0);
				aiTeamAreaMemberData.Group.GravityQuat.RotateVector(tmpVector2, tmpVector2);
				tmpVector2.AdditionEqual(tmpVector);
				DrawArrow(tmpVector, tmpVector2, areaCenterColor);
			}
		}
	}

	protected void DrawPerception(Vector myLocation, EntityHandle? currentTarget)
	{
		//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0214: Unknown result type (might be due to invalid IL or missing references)
		//IL_0219: Unknown result type (might be due to invalid IL or missing references)
		//IL_0226: Unknown result type (might be due to invalid IL or missing references)
		//IL_0236: Unknown result type (might be due to invalid IL or missing references)
		//IL_023b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0246: Unknown result type (might be due to invalid IL or missing references)
		//IL_0263: Unknown result type (might be due to invalid IL or missing references)
		//IL_0273: Unknown result type (might be due to invalid IL or missing references)
		//IL_0278: Unknown result type (might be due to invalid IL or missing references)
		//IL_0283: Unknown result type (might be due to invalid IL or missing references)
		//IL_029f: Unknown result type (might be due to invalid IL or missing references)
		//IL_02af: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_02db: Unknown result type (might be due to invalid IL or missing references)
		//IL_02eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		IAiPerception aiPerception = AiController.AiPerception;
		if (aiPerception != null)
		{
			foreach (int item in aiPerception.ShareAllyLink)
			{
				CharacterActorComponent characterActorComponentById = CharacterController.Instance.GetCharacterActorComponentById(item);
				if (characterActorComponentById != null)
				{
					DrawArrow(myLocation, characterActorComponentById.ActorLocationProxy, teamMemberLinkColor);
				}
			}
			foreach (int ally in aiPerception.Allies)
			{
				if (!aiPerception.ShareAllyLink.Contains(ally))
				{
					CharacterActorComponent characterActorComponentById2 = CharacterController.Instance.GetCharacterActorComponentById(ally);
					if (characterActorComponentById2 != null)
					{
						DrawArrow(myLocation, characterActorComponentById2.ActorLocationProxy, allyLinkColor);
					}
				}
			}
			foreach (int allEnemy in aiPerception.AllEnemies)
			{
				if (currentTarget == null || !currentTarget.Valid || allEnemy != currentTarget.Id)
				{
					CharacterActorComponent characterActorComponentById3 = CharacterController.Instance.GetCharacterActorComponentById(allEnemy);
					if (characterActorComponentById3 != null)
					{
						DrawArrow(myLocation, characterActorComponentById3.ActorLocationProxy, enemyLinkColor);
					}
				}
			}
			foreach (int neutral in aiPerception.Neutrals)
			{
				CharacterActorComponent characterActorComponentById4 = CharacterController.Instance.GetCharacterActorComponentById(neutral);
				if (characterActorComponentById4 != null)
				{
					DrawArrow(myLocation, characterActorComponentById4.ActorLocationProxy, neutralLinkColor);
				}
			}
		}
		CharacterActorComponent charActorComp = AiController.CharActorComp;
		TmpVector.FromUeVector(AiController.CharAiDesignComp.HatredInitLocation);
		UKismetSystemLibrary.D_DrawDebugSphere((UObject)(object)this, TmpVector.ToUeVector(false), 30f, 24, (Nullable)initLocationColor, 0f, 0f);
		Vector tmpVector = TmpVector;
		GravityUtils.Instance.AddZnInGravityForActor(charActorComp, tmpVector, 0f - charActorComp.HalfHeight);
		AiHate value = AiController.AiHateList.AiHate.Value;
		Vector floorLocation = charActorComp.FloorLocation;
		FVectorDouble val = floorLocation.ToUeVector(false);
		FloatRange value2 = value.DisengageDistanceRange.Value;
		UKismetSystemLibrary.D_DrawDebugSphere((UObject)(object)this, val, value2.Min, 24, (Nullable)minHateAreaColor, 0f, 0f);
		FVectorDouble val2 = floorLocation.ToUeVector(false);
		value2 = value.DisengageDistanceRange.Value;
		UKismetSystemLibrary.D_DrawDebugSphere((UObject)(object)this, val2, value2.Max, 24, (Nullable)maxHateAreaColor, 0f, 0f);
		FVectorDouble val3 = tmpVector.ToUeVector(false);
		value2 = value.DisengageBornDistance.Value;
		UKismetSystemLibrary.D_DrawDebugSphere((UObject)(object)this, val3, value2.Min, 24, (Nullable)minHateInitAreaColor, 0f, 0f);
		FVectorDouble val4 = tmpVector.ToUeVector(false);
		value2 = value.DisengageBornDistance.Value;
		UKismetSystemLibrary.D_DrawDebugSphere((UObject)(object)this, val4, value2.Max, 24, (Nullable)maxHateInitAreaColor, 0f, 0f);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void OnStart()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsAiController) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("OnStart"), StaticClass(), ref num, ref num2))
		{
			OnStart_Implementation();
		}
		else
		{
			UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)null);
		}
	}

	protected void OnStart_Implementation()
	{
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void 获取控制权时()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsAiController) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("获取控制权时"), StaticClass(), ref num, ref num2))
		{
			获取控制权时_Implementation();
		}
		else
		{
			UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)null);
		}
	}

	protected void 获取控制权时_Implementation()
	{
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void 状态切换时(ECharacterState oldState, ECharacterState newState, bool isAutonomousProxy)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsAiController) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("状态切换时"), StaticClass(), ref num, ref num2))
		{
			状态切换时_Implementation(oldState, newState, isAutonomousProxy);
			return;
		}
		__状态切换时_FunctionParams* ptr = (__状态切换时_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		ptr->oldState = (byte)oldState;
		ptr->newState = (byte)newState;
		ptr->isAutonomousProxy = isAutonomousProxy;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
	}

	protected void 状态切换时_Implementation(ECharacterState oldState, ECharacterState newState, bool isAutonomousProxy)
	{
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void 渲染状态改变时(bool wasRendered)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsAiController) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("渲染状态改变时"), StaticClass(), ref num, ref num2))
		{
			渲染状态改变时_Implementation(wasRendered);
			return;
		}
		__渲染状态改变时_FunctionParams* ptr = (__渲染状态改变时_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		ptr->wasRendered = wasRendered;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
	}

	protected void 渲染状态改变时_Implementation(bool wasRendered)
	{
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void AddComplicatedEventBinder(SAiConditions conditions, UKuroBooleanEventBinder eventBinder)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsAiController) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("AddComplicatedEventBinder"), StaticClass(), ref num, ref num2))
		{
			AddComplicatedEventBinder_Implementation(conditions, eventBinder);
			return;
		}
		__AddComplicatedEventBinder_FunctionParams* ptr = (__AddComplicatedEventBinder_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		UnrealReflectionUtils.CopyNativeStruct(SAiConditions.StaticStruct(), (nint)(&ptr->conditions), (conditions != null) ? ((UnrealObject)conditions).NativePtr : 0, 1, false);
		ptr->eventBinder = ((eventBinder != null) ? ((UnrealObject)eventBinder).NativePtr : 0);
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
	}

	protected void AddComplicatedEventBinder_Implementation(SAiConditions conditions, UKuroBooleanEventBinder eventBinder)
	{
		if (AiController == null)
		{
			Log.Instance.Error((ELogModule)86, (ELogAuthor)6, "Error Call AddComplicatedEventBinder", new ReadOnlySpan<(string, object)>(("AIC", (object)this)));
		}
		else
		{
			AiController.AiConditionEvents.AddConditionEvent(conditions, eventBinder);
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void AddSceneItemDestroyEventBinder(float distance, UKuroActorEventBinder eventBinder)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsAiController) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("AddSceneItemDestroyEventBinder"), StaticClass(), ref num, ref num2))
		{
			AddSceneItemDestroyEventBinder_Implementation(distance, eventBinder);
			return;
		}
		__AddSceneItemDestroyEventBinder_FunctionParams* ptr = (__AddSceneItemDestroyEventBinder_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		ptr->distance = distance;
		ptr->eventBinder = ((eventBinder != null) ? ((UnrealObject)eventBinder).NativePtr : 0);
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
	}

	protected void AddSceneItemDestroyEventBinder_Implementation(float distance, UKuroActorEventBinder eventBinder)
	{
		if (AiController == null)
		{
			Log.Instance.Error((ELogModule)86, (ELogAuthor)6, "Error Call AddSceneItemDestroyEventBinder", new ReadOnlySpan<(string, object)>(("AIC", (object)this)));
		}
		else
		{
			AiController.AiPerceptionEvents.AddSceneItemDestroyEvent(distance, eventBinder);
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void AddLevelVarBoolEventBinder(SAiLevelVar levelVar, UKuroBooleanEventBinder eventBinder)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsAiController) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("AddLevelVarBoolEventBinder"), StaticClass(), ref num, ref num2))
		{
			AddLevelVarBoolEventBinder_Implementation(levelVar, eventBinder);
			return;
		}
		__AddLevelVarBoolEventBinder_FunctionParams* ptr = (__AddLevelVarBoolEventBinder_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		UnrealReflectionUtils.CopyNativeStruct(SAiLevelVar.StaticStruct(), (nint)(&ptr->levelVar), (levelVar != null) ? ((UnrealObject)levelVar).NativePtr : 0, 1, false);
		ptr->eventBinder = ((eventBinder != null) ? ((UnrealObject)eventBinder).NativePtr : 0);
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
	}

	protected void AddLevelVarBoolEventBinder_Implementation(SAiLevelVar levelVar, UKuroBooleanEventBinder eventBinder)
	{
		if (AiController == null)
		{
			Log.Instance.Error((ELogModule)86, (ELogAuthor)32, "Error Call AddLevelVarBoolEventBinder", new ReadOnlySpan<(string, object)>(("AIC", (object)this)));
		}
		else
		{
			AiController.AiLevelVarEvents.AddLevelVarEvent(levelVar, eventBinder);
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void AddLevelVarIntEventBinder(SAiLevelVar levelVar, UKuroIntEventBinder eventBinder)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsAiController) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("AddLevelVarIntEventBinder"), StaticClass(), ref num, ref num2))
		{
			AddLevelVarIntEventBinder_Implementation(levelVar, eventBinder);
			return;
		}
		__AddLevelVarIntEventBinder_FunctionParams* ptr = (__AddLevelVarIntEventBinder_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		UnrealReflectionUtils.CopyNativeStruct(SAiLevelVar.StaticStruct(), (nint)(&ptr->levelVar), (levelVar != null) ? ((UnrealObject)levelVar).NativePtr : 0, 1, false);
		ptr->eventBinder = ((eventBinder != null) ? ((UnrealObject)eventBinder).NativePtr : 0);
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
	}

	protected void AddLevelVarIntEventBinder_Implementation(SAiLevelVar levelVar, UKuroIntEventBinder eventBinder)
	{
		if (AiController == null)
		{
			Log.Instance.Error((ELogModule)86, (ELogAuthor)32, "Error Call AddLevelVarBoolEventBinder", new ReadOnlySpan<(string, object)>(("AIC", (object)this)));
		}
		else
		{
			AiController.AiLevelVarEvents.AddLevelVarEvent(levelVar, eventBinder);
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void AddHateEventBinder(UKuroPerceptionEventBinder handler)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsAiController) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("AddHateEventBinder"), StaticClass(), ref num, ref num2))
		{
			AddHateEventBinder_Implementation(handler);
			return;
		}
		__AddHateEventBinder_FunctionParams* ptr = (__AddHateEventBinder_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		ptr->handler = ((handler != null) ? ((UnrealObject)handler).NativePtr : 0);
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
	}

	protected void AddHateEventBinder_Implementation(UKuroPerceptionEventBinder handler)
	{
		AiController?.AiPerceptionEvents.AddAiHateEvent(handler);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void AddPerceptionEventBinder(UKuroPerceptionEventBinder handler)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsAiController) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("AddPerceptionEventBinder"), StaticClass(), ref num, ref num2))
		{
			AddPerceptionEventBinder_Implementation(handler);
			return;
		}
		__AddPerceptionEventBinder_FunctionParams* ptr = (__AddPerceptionEventBinder_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		ptr->handler = ((handler != null) ? ((UnrealObject)handler).NativePtr : 0);
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
	}

	protected void AddPerceptionEventBinder_Implementation(UKuroPerceptionEventBinder handler)
	{
		AiController?.AiPerceptionEvents.AddAiPerceptionEvent(handler, includeFriend: false, includeEnemy: true, includeNeutral: false);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void SetPerceptionEventState(bool includeFriend, bool includeEnemy, bool includeNeutral)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsAiController) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("SetPerceptionEventState"), StaticClass(), ref num, ref num2))
		{
			SetPerceptionEventState_Implementation(includeFriend, includeEnemy, includeNeutral);
			return;
		}
		__SetPerceptionEventState_FunctionParams* ptr = (__SetPerceptionEventState_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		ptr->includeFriend = includeFriend;
		ptr->includeEnemy = includeEnemy;
		ptr->includeNeutral = includeNeutral;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
	}

	protected void SetPerceptionEventState_Implementation(bool includeFriend, bool includeEnemy, bool includeNeutral)
	{
		AiController?.AiPerceptionEvents.SetPerceptionEventState(includeFriend, includeEnemy, includeNeutral);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void AddHateOutRangeEventBinder(UKuroPerceptionEventBinder handler)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsAiController) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("AddHateOutRangeEventBinder"), StaticClass(), ref num, ref num2))
		{
			AddHateOutRangeEventBinder_Implementation(handler);
			return;
		}
		__AddHateOutRangeEventBinder_FunctionParams* ptr = (__AddHateOutRangeEventBinder_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		ptr->handler = ((handler != null) ? ((UnrealObject)handler).NativePtr : 0);
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
	}

	protected void AddHateOutRangeEventBinder_Implementation(UKuroPerceptionEventBinder handler)
	{
		AiController?.AiPerceptionEvents.AddAiHateOutRangeEvent(handler);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void ActivateSkillGroup(int skillGroupIndex, bool activate)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsAiController) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("ActivateSkillGroup"), StaticClass(), ref num, ref num2))
		{
			ActivateSkillGroup_Implementation(skillGroupIndex, activate);
			return;
		}
		__ActivateSkillGroup_FunctionParams* ptr = (__ActivateSkillGroup_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		ptr->skillGroupIndex = skillGroupIndex;
		ptr->activate = activate;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
	}

	protected void ActivateSkillGroup_Implementation(int skillGroupIndex, bool activate)
	{
		if (AiController?.AiSkill != null)
		{
			AiController.AiSkill.ActivateSkillGroup(skillGroupIndex, activate);
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void AddSkillCd(int skillInfoId, float cdAdd)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsAiController) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("AddSkillCd"), StaticClass(), ref num, ref num2))
		{
			AddSkillCd_Implementation(skillInfoId, cdAdd);
			return;
		}
		__AddSkillCd_FunctionParams* ptr = (__AddSkillCd_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		ptr->skillInfoId = skillInfoId;
		ptr->cdAdd = cdAdd;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
	}

	protected void AddSkillCd_Implementation(int skillInfoId, float cdAdd)
	{
		if (AiController?.AiSkill != null)
		{
			AiController.AiSkill.AddSkillCd(skillInfoId, cdAdd);
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected unsafe virtual void AicApplyBuff(long buffId)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsAiController) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("AicApplyBuff"), StaticClass(), ref num, ref num2))
		{
			AicApplyBuff_Implementation(buffId);
			return;
		}
		__AicApplyBuff_FunctionParams* ptr = (__AicApplyBuff_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		ptr->buffId = buffId;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
	}

	protected void AicApplyBuff_Implementation(long buffId)
	{
		CharacterBuffComponent? charBuffComp = CharBuffComp;
		if (charBuffComp != null && ((EntityComponent)charBuffComp).Valid)
		{
			CharBuffComp.AddBuffFromAi(AiController.AiCombatMessageId, buffId, new AddBuffParam
			{
				InstigatorId = CharBuffComp.CreatureDataId,
				Reason = "AIC蓝图添加buff(AicApplyBuff)"
			});
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected unsafe virtual void AicApplyBuffToTarget(int targetId, long buffId)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsAiController) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("AicApplyBuffToTarget"), StaticClass(), ref num, ref num2))
		{
			AicApplyBuffToTarget_Implementation(targetId, buffId);
			return;
		}
		__AicApplyBuffToTarget_FunctionParams* ptr = (__AicApplyBuffToTarget_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		ptr->targetId = targetId;
		ptr->buffId = buffId;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
	}

	protected void AicApplyBuffToTarget_Implementation(int targetId, long buffId)
	{
		BaseBuffComponent component = EntitySystem.Instance.GetComponent<BaseBuffComponent>(targetId);
		if (component != null)
		{
			CharacterBuffComponent? charBuffComp = CharBuffComp;
			if (charBuffComp != null && ((EntityComponent)charBuffComp).Valid)
			{
				component.AddBuffFromAi(AiController.AiCombatMessageId, buffId, new AddBuffParam
				{
					InstigatorId = CharBuffComp.CreatureDataId,
					Reason = "AIC蓝图添加buff(AicApplyBuffToTarget)"
				});
			}
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected unsafe virtual void AicRemoveBuff(long buffId)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsAiController) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("AicRemoveBuff"), StaticClass(), ref num, ref num2))
		{
			AicRemoveBuff_Implementation(buffId);
			return;
		}
		__AicRemoveBuff_FunctionParams* ptr = (__AicRemoveBuff_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		ptr->buffId = buffId;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
	}

	protected void AicRemoveBuff_Implementation(long buffId)
	{
		CharacterBuffComponent? charBuffComp = CharBuffComp;
		if (charBuffComp != null && ((EntityComponent)charBuffComp).Valid)
		{
			CharBuffComp.RemoveBuff(buffId, -1, "AIC蓝图移除buff（AIC Remove Buff）");
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected unsafe virtual void AicAddTag(FGameplayTag tag)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsAiController) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("AicAddTag"), StaticClass(), ref num, ref num2))
		{
			AicAddTag_Implementation(tag);
			return;
		}
		__AicAddTag_FunctionParams* ptr = (__AicAddTag_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		Unsafe.Write(&ptr->tag, tag);
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
	}

	protected void AicAddTag_Implementation(FGameplayTag tag)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		BaseTagComponent? charTagComp = CharTagComp;
		if (charTagComp != null && ((EntityComponent)charTagComp).Valid)
		{
			CharTagComp.AddTag(GameplayTagExtensions.TagId(tag));
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected unsafe virtual void AicRemoveTag(FGameplayTag tag)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsAiController) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("AicRemoveTag"), StaticClass(), ref num, ref num2))
		{
			AicRemoveTag_Implementation(tag);
			return;
		}
		__AicRemoveTag_FunctionParams* ptr = (__AicRemoveTag_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		Unsafe.Write(&ptr->tag, tag);
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
	}

	protected void AicRemoveTag_Implementation(FGameplayTag tag)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		BaseTagComponent? charTagComp = CharTagComp;
		if (charTagComp != null && ((EntityComponent)charTagComp).Valid)
		{
			CharTagComp.RemoveTag(GameplayTagExtensions.TagId(tag));
		}
		CharacterBuffComponent? charBuffComp = CharBuffComp;
		if (charBuffComp != null && ((EntityComponent)charBuffComp).Valid)
		{
			CharBuffComp.RemoveBuffByTag(GameplayTagExtensions.TagId(tag), "AIC蓝图移除buff");
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void SetBattleWanderTime(float min, float max)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsAiController) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("SetBattleWanderTime"), StaticClass(), ref num, ref num2))
		{
			SetBattleWanderTime_Implementation(min, max);
			return;
		}
		__SetBattleWanderTime_FunctionParams* ptr = (__SetBattleWanderTime_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		ptr->min = min;
		ptr->max = max;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
	}

	protected void SetBattleWanderTime_Implementation(float min, float max)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		if (AiController.AiWanderInfos?.AiBattleWanderGroups == null)
		{
			Log instance = Log.Instance;
			AiBase value = AiController.AiBase.Value;
			(string, object) reference = ("AiBaseConfigId", value.Id);
			instance.Error((ELogModule)97, (ELogAuthor)6, "没有配置战斗游荡，不能设置战斗游荡时长", new ReadOnlySpan<(string, object)>(in reference));
		}
		else
		{
			AiController.AiWanderInfos.SetOverrideBattleWanderTime(min, max);
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void SetBattleWanderIndex(int index)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsAiController) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("SetBattleWanderIndex"), StaticClass(), ref num, ref num2))
		{
			SetBattleWanderIndex_Implementation(index);
			return;
		}
		__SetBattleWanderIndex_FunctionParams* ptr = (__SetBattleWanderIndex_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		ptr->index = index;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
	}

	protected void SetBattleWanderIndex_Implementation(int index)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		AiBase value;
		if (AiController.AiWanderInfos?.AiBattleWanderGroups == null)
		{
			Log instance = Log.Instance;
			value = AiController.AiBase.Value;
			(string, object) reference = ("AiBaseConfigId", value.Id);
			instance.Error((ELogModule)97, (ELogAuthor)6, "没有配置战斗游荡，不能设置战斗游荡组", new ReadOnlySpan<(string, object)>(in reference));
		}
		else if (index < 0 || AiController.AiWanderInfos.AiBattleWanderGroups.Count <= index)
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			ref(string, object) reference2 = ref buffer[0];
			value = AiController.AiBase.Value;
			reference2 = ("AiBaseConfigId", value.Id);
			buffer[1] = ("TargetIndex", index);
			instance2.Error((ELogModule)97, (ELogAuthor)6, "设置战斗游荡组不合法", (ReadOnlySpan<(string, object)>)buffer);
		}
		else
		{
			AiController.AiWanderInfos.CurrentBattleWanderIndex = index;
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void AddBattleWanderEndTime(float addTime)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsAiController) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("AddBattleWanderEndTime"), StaticClass(), ref num, ref num2))
		{
			AddBattleWanderEndTime_Implementation(addTime);
			return;
		}
		__AddBattleWanderEndTime_FunctionParams* ptr = (__AddBattleWanderEndTime_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		ptr->addTime = addTime;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
	}

	protected void AddBattleWanderEndTime_Implementation(float addTime)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		if (AiController.AiWanderInfos?.AiBattleWanderGroups == null)
		{
			Log instance = Log.Instance;
			AiBase value = AiController.AiBase.Value;
			(string, object) reference = ("AiBaseConfigId", value.Id);
			instance.Error((ELogModule)97, (ELogAuthor)6, "没有配置战斗游荡，不能增加游荡结束时间", new ReadOnlySpan<(string, object)>(in reference));
		}
		else
		{
			AiController.AiWanderInfos.BattleWanderAddTime += addTime;
		}
	}

	private void DrawArrow(Vector from, Vector to, FLinearColor color)
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		to.Subtraction(from, TmpVector);
		double num = TmpVector.Size();
		TmpVector.MultiplyEqual((num - 20.0) / num);
		TmpVector.AdditionEqual(from);
		UKismetSystemLibrary.D_DrawDebugArrow((UObject)(object)this, from.ToUeVector(false), TmpVector.ToUeVector(false), 100f, color, 0f, 3f);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void SetAiSenseEnable(int index, bool enable)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsAiController) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("SetAiSenseEnable"), StaticClass(), ref num, ref num2))
		{
			SetAiSenseEnable_Implementation(index, enable);
			return;
		}
		__SetAiSenseEnable_FunctionParams* ptr = (__SetAiSenseEnable_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		ptr->index = index;
		ptr->enable = enable;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
	}

	protected void SetAiSenseEnable_Implementation(int index, bool enable)
	{
		AiController.AiPerception?.SetAiSenseEnable(index, enable);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void AddOrRemoveAiSense(int aiSenseId, bool add)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsAiController) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("AddOrRemoveAiSense"), StaticClass(), ref num, ref num2))
		{
			AddOrRemoveAiSense_Implementation(aiSenseId, add);
			return;
		}
		__AddOrRemoveAiSense_FunctionParams* ptr = (__AddOrRemoveAiSense_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		ptr->aiSenseId = aiSenseId;
		ptr->add = add;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
	}

	protected void AddOrRemoveAiSense_Implementation(int aiSenseId, bool add)
	{
		AiController.AiPerception?.AddOrRemoveAiSense(aiSenseId, add);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void EnableAiSenseByType(int type, bool enable)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsAiController) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("EnableAiSenseByType"), StaticClass(), ref num, ref num2))
		{
			EnableAiSenseByType_Implementation(type, enable);
			return;
		}
		__EnableAiSenseByType_FunctionParams* ptr = (__EnableAiSenseByType_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		ptr->type = type;
		ptr->enable = enable;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
	}

	protected void EnableAiSenseByType_Implementation(int type, bool enable)
	{
		AiController.AiPerception?.EnableAiSenseByType(type, enable);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void SetAiHateConfig(string configId)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsAiController) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("SetAiHateConfig"), StaticClass(), ref num, ref num2))
		{
			SetAiHateConfig_Implementation(configId);
			return;
		}
		__SetAiHateConfig_FunctionParams* ptr = (__SetAiHateConfig_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		FString.CopyFrom((void*)(&ptr->configId), configId);
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
	}

	protected void SetAiHateConfig_Implementation(string configId)
	{
		if (!string.IsNullOrEmpty(configId))
		{
			AiController.AiHateList.AiHate = AiConfig.Instance.LoadAiHate(int.Parse(configId));
		}
		else
		{
			AiController.AiHateList.AiHate = AiConfig.Instance.LoadAiHateByController(AiController, null);
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void ChangeHatred(int entityId, float rate, float abs)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsAiController) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("ChangeHatred"), StaticClass(), ref num, ref num2))
		{
			ChangeHatred_Implementation(entityId, rate, abs);
			return;
		}
		__ChangeHatred_FunctionParams* ptr = (__ChangeHatred_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		ptr->entityId = entityId;
		ptr->rate = rate;
		ptr->abs = abs;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
	}

	protected void ChangeHatred_Implementation(int entityId, float rate, float abs)
	{
		AiController.AiHateList.ChangeHatred(entityId, rate, abs);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void ClearHatred(int entityId)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsAiController) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("ClearHatred"), StaticClass(), ref num, ref num2))
		{
			ClearHatred_Implementation(entityId);
			return;
		}
		__ClearHatred_FunctionParams* ptr = (__ClearHatred_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		ptr->entityId = entityId;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
	}

	protected void ClearHatred_Implementation(int entityId)
	{
		AiController.AiHateList.ClearHatred(entityId);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void BindPlayerDamageEvents()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsAiController) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("BindPlayerDamageEvents"), StaticClass(), ref num, ref num2))
		{
			BindPlayerDamageEvents_Implementation();
		}
		else
		{
			UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)null);
		}
	}

	protected void BindPlayerDamageEvents_Implementation()
	{
		AiController.AiHateList.BindPlayerDamageEvents();
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void AddAlertEventBinder(UKuroBooleanEventBinder eventBinder)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsAiController) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("AddAlertEventBinder"), StaticClass(), ref num, ref num2))
		{
			AddAlertEventBinder_Implementation(eventBinder);
			return;
		}
		__AddAlertEventBinder_FunctionParams* ptr = (__AddAlertEventBinder_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		ptr->eventBinder = ((eventBinder != null) ? ((UnrealObject)eventBinder).NativePtr : 0);
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
	}

	protected void AddAlertEventBinder_Implementation(UKuroBooleanEventBinder eventBinder)
	{
		AiController.AiAlert.CallbackEvent = eventBinder;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void SetAiAlertConfig(string configId)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsAiController) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("SetAiAlertConfig"), StaticClass(), ref num, ref num2))
		{
			SetAiAlertConfig_Implementation(configId);
			return;
		}
		__SetAiAlertConfig_FunctionParams* ptr = (__SetAiAlertConfig_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		FString.CopyFrom((void*)(&ptr->configId), configId);
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
	}

	protected void SetAiAlertConfig_Implementation(string configId)
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		if (!string.IsNullOrEmpty(configId))
		{
			AiController.AiAlert.AiAlertConfig = AiConfig.Instance.LoadAiAlert(configId);
			return;
		}
		AiAlertClass aiAlert = AiController.AiAlert;
		AiConfig instance = AiConfig.Instance;
		AiBase value = AiController.AiBase.Value;
		aiAlert.AiAlertConfig = instance.LoadAiAlert(value.GetSubBehaviorConfigs("AiAlert"));
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void SetAiEnable(bool enable, string key)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsAiController) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("SetAiEnable"), StaticClass(), ref num, ref num2))
		{
			SetAiEnable_Implementation(enable, key);
			return;
		}
		__SetAiEnable_FunctionParams* ptr = (__SetAiEnable_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		ptr->enable = enable;
		FString.CopyFrom((void*)(&ptr->key), key);
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
	}

	protected void SetAiEnable_Implementation(bool enable, string key)
	{
		string key2 = "TsAiController_" + key;
		if (enable)
		{
			CharAiDesignComp.EnableAi(key2);
		}
		else
		{
			CharAiDesignComp.DisableAi(key2);
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void TestChangeAi(string id)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsAiController) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("TestChangeAi"), StaticClass(), ref num, ref num2))
		{
			TestChangeAi_Implementation(id);
			return;
		}
		__TestChangeAi_FunctionParams* ptr = (__TestChangeAi_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		FString.CopyFrom((void*)(&ptr->id), id);
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
	}

	protected void TestChangeAi_Implementation(string id)
	{
		CharAiDesignComp.LoadAiConfigs(int.Parse(id));
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void LogReport(int logId)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsAiController) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("LogReport"), StaticClass(), ref num, ref num2))
		{
			LogReport_Implementation(logId);
			return;
		}
		__LogReport_FunctionParams* ptr = (__LogReport_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		ptr->logId = logId;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
	}

	protected void LogReport_Implementation(int logId)
	{
		Log.Instance.Error((ELogModule)27, (ELogAuthor)8, "埋点废弃,请删除相关配置", default(ReadOnlySpan<(string, object)>));
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual bool 逻辑主控()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsAiController) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("逻辑主控"), StaticClass(), ref num, ref num2))
		{
			return 逻辑主控_Implementation();
		}
		__逻辑主控_FunctionParams* ptr = (__逻辑主控_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		bool _Result = ptr->__Result;
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		return _Result;
	}

	protected bool 逻辑主控_Implementation()
	{
		return AiController.CharActorComp.IsAutonomousProxy;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual bool 移动主控()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsAiController) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("移动主控"), StaticClass(), ref num, ref num2))
		{
			return 移动主控_Implementation();
		}
		__移动主控_FunctionParams* ptr = (__移动主控_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		bool _Result = ptr->__Result;
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		return _Result;
	}

	protected bool 移动主控_Implementation()
	{
		return AiController.CharActorComp.IsMoveAutonomousProxy;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual bool 检查状态机状态(ref TArray<string> states)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsAiController) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("检查状态机状态"), StaticClass(), ref num, ref num2))
		{
			return 检查状态机状态_Implementation(ref states);
		}
		__检查状态机状态_FunctionParams* ptr = (__检查状态机状态_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		TArray<string> obj = states;
		if (obj != null)
		{
			((UnrealProxyObject)obj).CopyTo((nint)(&ptr->states), default(UScriptStructStackOnlyPtr));
		}
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		states = new TArray<string>((nint)(&ptr->states), true, true);
		bool _Result = ptr->__Result;
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		return _Result;
	}

	protected bool 检查状态机状态_Implementation(ref TArray<string> states)
	{
		return false;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void 切换状态机状态(ref TArray<string> states)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsAiController) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("切换状态机状态"), StaticClass(), ref num, ref num2))
		{
			切换状态机状态_Implementation(ref states);
			return;
		}
		__切换状态机状态_FunctionParams* ptr = (__切换状态机状态_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		TArray<string> obj = states;
		if (obj != null)
		{
			((UnrealProxyObject)obj).CopyTo((nint)(&ptr->states), default(UScriptStructStackOnlyPtr));
		}
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		states = new TArray<string>((nint)(&ptr->states), true, true);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
	}

	protected void 切换状态机状态_Implementation(ref TArray<string> states)
	{
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual bool GetCoolDownDone(int id)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsAiController) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("GetCoolDownDone"), StaticClass(), ref num, ref num2))
		{
			return GetCoolDownDone_Implementation(id);
		}
		__GetCoolDownDone_FunctionParams* ptr = (__GetCoolDownDone_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		ptr->id = id;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		bool _Result = ptr->__Result;
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		return _Result;
	}

	protected bool GetCoolDownDone_Implementation(int id)
	{
		return AiController.GetCoolDownRemainTime(id) == 0.0;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual float GetCoolDownRemainTime(int id)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsAiController) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("GetCoolDownRemainTime"), StaticClass(), ref num, ref num2))
		{
			return GetCoolDownRemainTime_Implementation(id);
		}
		__GetCoolDownRemainTime_FunctionParams* ptr = (__GetCoolDownRemainTime_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		ptr->id = id;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		float _Result = ptr->__Result;
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		return _Result;
	}

	protected float GetCoolDownRemainTime_Implementation(int id)
	{
		return (float)AiController.GetCoolDownRemainTime(id);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void SetCoolDown(int id, float cd)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsAiController) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("SetCoolDown"), StaticClass(), ref num, ref num2))
		{
			SetCoolDown_Implementation(id, cd);
			return;
		}
		__SetCoolDown_FunctionParams* ptr = (__SetCoolDown_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		ptr->id = id;
		ptr->cd = cd;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
	}

	protected void SetCoolDown_Implementation(int id, float cd)
	{
		double num = (GameModeModel.Instance.IsMulti ? Time.Instance.ServerTimeStamp : Time.Instance.WorldTime);
		AiController.SetCoolDownTime(id, num + (double)cd, sync: true, "蓝图");
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void InitCooldownEvent(int id, UKuroBooleanEventBinder eventBinder)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsAiController) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("InitCooldownEvent"), StaticClass(), ref num, ref num2))
		{
			InitCooldownEvent_Implementation(id, eventBinder);
			return;
		}
		__InitCooldownEvent_FunctionParams* ptr = (__InitCooldownEvent_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		ptr->id = id;
		ptr->eventBinder = ((eventBinder != null) ? ((UnrealObject)eventBinder).NativePtr : 0);
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
	}

	protected void InitCooldownEvent_Implementation(int id, UKuroBooleanEventBinder eventBinder)
	{
		AiController.InitCooldownTimer(id, eventBinder);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void StartCooldownTimer(int id, float duration)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsAiController) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("StartCooldownTimer"), StaticClass(), ref num, ref num2))
		{
			StartCooldownTimer_Implementation(id, duration);
			return;
		}
		__StartCooldownTimer_FunctionParams* ptr = (__StartCooldownTimer_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		ptr->id = id;
		ptr->duration = duration;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
	}

	protected void StartCooldownTimer_Implementation(int id, float duration)
	{
		double num = (GameModeModel.Instance.IsMulti ? Time.Instance.ServerTimeStamp : Time.Instance.WorldTime);
		AiController.SetCoolDownTime(id, num + (double)duration, sync: true, "蓝图AIC延迟节点");
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void GetDebugStateMachine(ref TArray<FText> output)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsAiController) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("GetDebugStateMachine"), StaticClass(), ref num, ref num2))
		{
			GetDebugStateMachine_Implementation(ref output);
			return;
		}
		__GetDebugStateMachine_FunctionParams* ptr = (__GetDebugStateMachine_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		TArray<FText> obj = output;
		if (obj != null)
		{
			((UnrealProxyObject)obj).CopyTo((nint)(&ptr->output), default(UScriptStructStackOnlyPtr));
		}
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		output = new TArray<FText>((nint)(&ptr->output), true, true);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
	}

	protected void GetDebugStateMachine_Implementation(ref TArray<FText> output)
	{
		CharStateMachineComp?.StateMachineGroup?.RequestServerDebugInfo();
		string[] array = CharStateMachineComp?.StateMachineGroup?.ToString();
		if (array != null)
		{
			string[] array2 = array;
			foreach (string text in array2)
			{
				output.Add(FText.op_Implicit(text.ToString()));
			}
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual FText GetDebugText()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Expected Obj, but got Unknown
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsAiController) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("GetDebugText"), StaticClass(), ref num, ref num2))
		{
			return GetDebugText_Implementation();
		}
		__GetDebugText_FunctionParams* ptr = (__GetDebugText_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		FText val = new FText((nint)(&ptr->__Result), true, true);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		return val;
	}

	protected FText GetDebugText_Implementation()
	{
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(83, 12);
		defaultInterpolatedStringHandler.AppendLiteral("激活的技能组：\n ");
		defaultInterpolatedStringHandler.AppendFormatted(JsonSerializer.Serialize(AiController.AiSkill.ActiveSkillGroup));
		defaultInterpolatedStringHandler.AppendLiteral("\n");
		defaultInterpolatedStringHandler.AppendLiteral("技能CD：");
		defaultInterpolatedStringHandler.AppendFormatted(AiController.AiSkill.GetCdDebugString());
		defaultInterpolatedStringHandler.AppendLiteral("\n");
		defaultInterpolatedStringHandler.AppendLiteral("战斗游荡组：");
		defaultInterpolatedStringHandler.AppendFormatted(AiController.AiWanderInfos?.CurrentBattleWanderIndex);
		defaultInterpolatedStringHandler.AppendLiteral("\n");
		defaultInterpolatedStringHandler.AppendLiteral("仇恨：\n");
		defaultInterpolatedStringHandler.AppendFormatted(AiController.AiHateList.GetHatredMapDebugText());
		defaultInterpolatedStringHandler.AppendLiteral("\n");
		defaultInterpolatedStringHandler.AppendLiteral("团队AI：\n");
		defaultInterpolatedStringHandler.AppendLiteral("逻辑主控：");
		defaultInterpolatedStringHandler.AppendFormatted(AiController.CharActorComp.IsAutonomousProxy);
		defaultInterpolatedStringHandler.AppendLiteral("\n");
		defaultInterpolatedStringHandler.AppendLiteral("移动主控：");
		defaultInterpolatedStringHandler.AppendFormatted(AiController.CharActorComp.IsMoveAutonomousProxy);
		defaultInterpolatedStringHandler.AppendLiteral("\n");
		defaultInterpolatedStringHandler.AppendLiteral("等待切换主控：");
		defaultInterpolatedStringHandler.AppendFormatted(AiController.IsWaitingSwitchControl());
		defaultInterpolatedStringHandler.AppendLiteral("\n");
		defaultInterpolatedStringHandler.AppendLiteral("感知：");
		defaultInterpolatedStringHandler.AppendFormatted(AiController.AiPerception?.GetEnableAiSenseDebug());
		defaultInterpolatedStringHandler.AppendLiteral("\n");
		defaultInterpolatedStringHandler.AppendLiteral("怪物仇恨组： ");
		defaultInterpolatedStringHandler.AppendFormatted(AiController.HatredGroupId);
		defaultInterpolatedStringHandler.AppendLiteral("\n");
		defaultInterpolatedStringHandler.AppendLiteral("部位血量: ");
		CharacterBuffComponent? charBuffComp = CharBuffComp;
		object value;
		if (charBuffComp == null)
		{
			value = null;
		}
		else
		{
			Entity entity = ((EntityComponent)charBuffComp).Entity;
			value = ((entity == null) ? null : entity.GetComponent<CharacterPartComponent>()?.GetDebugText());
		}
		defaultInterpolatedStringHandler.AppendFormatted((string?)value);
		defaultInterpolatedStringHandler.AppendLiteral("\n");
		defaultInterpolatedStringHandler.AppendLiteral("集群Id：");
		defaultInterpolatedStringHandler.AppendFormatted(AiController.GetTeamLevelId());
		defaultInterpolatedStringHandler.AppendLiteral("\n");
		defaultInterpolatedStringHandler.AppendLiteral("阵营: ");
		Entity? entity2 = GetEntity();
		defaultInterpolatedStringHandler.AppendFormatted((entity2 == null) ? ((ECamp?)null) : entity2.GetComponent<CreatureDataComponent>()?.GetEntityCamp());
		return FText.op_Implicit(defaultInterpolatedStringHandler.ToStringAndClear());
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe override void ReceiveDestroyed()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsAiController) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("ReceiveDestroyed"), StaticClass(), ref num, ref num2))
		{
			ReceiveDestroyed_Implementation();
		}
		else
		{
			UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)null);
		}
	}

	protected virtual void ReceiveDestroyed_Implementation()
	{
		if (ObjectUtils.IsValid((UObject)(object)this))
		{
			Clear();
		}
	}

	public void Clear()
	{
		CharAiDesignComp = null;
		CharBuffComp = null;
		CharTagComp = null;
		AiController = null;
		BehaviorTree = null;
		CharStateMachineComp = null;
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/AI/Controller/TsAiController.TsAiController_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public TsAiController()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public TsAiController(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected TsAiController(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}

	protected unsafe virtual void __CPPCALL_ReceiveUnPossess_Implementation(__ReceiveUnPossess_FunctionParams* __Params)
	{
		APawn orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<APawn>(((__ReceiveUnPossess_FunctionParams)__Params).UnpossessedPawn);
		ReceiveUnPossess_Implementation(orCreateUObjectByNativePointer);
	}

	protected virtual void __CPPCALL_OnStart_Implementation()
	{
		OnStart_Implementation();
	}

	protected virtual void __CPPCALL_获取控制权时_Implementation()
	{
		获取控制权时_Implementation();
	}

	protected unsafe virtual void __CPPCALL_状态切换时_Implementation(__状态切换时_FunctionParams* __Params)
	{
		ECharacterState oldState = (ECharacterState)__Params->oldState;
		ECharacterState newState = (ECharacterState)__Params->newState;
		状态切换时_Implementation(oldState, newState, __Params->isAutonomousProxy);
	}

	protected unsafe virtual void __CPPCALL_渲染状态改变时_Implementation(__渲染状态改变时_FunctionParams* __Params)
	{
		渲染状态改变时_Implementation(__Params->wasRendered);
	}

	protected unsafe virtual void __CPPCALL_AddComplicatedEventBinder_Implementation(__AddComplicatedEventBinder_FunctionParams* __Params)
	{
		SAiConditions conditions = new SAiConditions((nint)(&__Params->conditions), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
		UKuroBooleanEventBinder orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<UKuroBooleanEventBinder>(__Params->eventBinder);
		AddComplicatedEventBinder_Implementation(conditions, orCreateUObjectByNativePointer);
	}

	protected unsafe virtual void __CPPCALL_AddSceneItemDestroyEventBinder_Implementation(__AddSceneItemDestroyEventBinder_FunctionParams* __Params)
	{
		UKuroActorEventBinder orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<UKuroActorEventBinder>(__Params->eventBinder);
		AddSceneItemDestroyEventBinder_Implementation(__Params->distance, orCreateUObjectByNativePointer);
	}

	protected unsafe virtual void __CPPCALL_AddLevelVarBoolEventBinder_Implementation(__AddLevelVarBoolEventBinder_FunctionParams* __Params)
	{
		SAiLevelVar levelVar = new SAiLevelVar((nint)(&__Params->levelVar), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
		UKuroBooleanEventBinder orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<UKuroBooleanEventBinder>(__Params->eventBinder);
		AddLevelVarBoolEventBinder_Implementation(levelVar, orCreateUObjectByNativePointer);
	}

	protected unsafe virtual void __CPPCALL_AddLevelVarIntEventBinder_Implementation(__AddLevelVarIntEventBinder_FunctionParams* __Params)
	{
		SAiLevelVar levelVar = new SAiLevelVar((nint)(&__Params->levelVar), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
		UKuroIntEventBinder orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<UKuroIntEventBinder>(__Params->eventBinder);
		AddLevelVarIntEventBinder_Implementation(levelVar, orCreateUObjectByNativePointer);
	}

	protected unsafe virtual void __CPPCALL_AddHateEventBinder_Implementation(__AddHateEventBinder_FunctionParams* __Params)
	{
		UKuroPerceptionEventBinder orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<UKuroPerceptionEventBinder>(__Params->handler);
		AddHateEventBinder_Implementation(orCreateUObjectByNativePointer);
	}

	protected unsafe virtual void __CPPCALL_AddPerceptionEventBinder_Implementation(__AddPerceptionEventBinder_FunctionParams* __Params)
	{
		UKuroPerceptionEventBinder orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<UKuroPerceptionEventBinder>(__Params->handler);
		AddPerceptionEventBinder_Implementation(orCreateUObjectByNativePointer);
	}

	protected unsafe virtual void __CPPCALL_SetPerceptionEventState_Implementation(__SetPerceptionEventState_FunctionParams* __Params)
	{
		SetPerceptionEventState_Implementation(__Params->includeFriend, __Params->includeEnemy, __Params->includeNeutral);
	}

	protected unsafe virtual void __CPPCALL_AddHateOutRangeEventBinder_Implementation(__AddHateOutRangeEventBinder_FunctionParams* __Params)
	{
		UKuroPerceptionEventBinder orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<UKuroPerceptionEventBinder>(__Params->handler);
		AddHateOutRangeEventBinder_Implementation(orCreateUObjectByNativePointer);
	}

	protected unsafe virtual void __CPPCALL_ActivateSkillGroup_Implementation(__ActivateSkillGroup_FunctionParams* __Params)
	{
		ActivateSkillGroup_Implementation(__Params->skillGroupIndex, __Params->activate);
	}

	protected unsafe virtual void __CPPCALL_AddSkillCd_Implementation(__AddSkillCd_FunctionParams* __Params)
	{
		AddSkillCd_Implementation(__Params->skillInfoId, __Params->cdAdd);
	}

	protected unsafe virtual void __CPPCALL_AicApplyBuff_Implementation(__AicApplyBuff_FunctionParams* __Params)
	{
		AicApplyBuff_Implementation(__Params->buffId);
	}

	protected unsafe virtual void __CPPCALL_AicApplyBuffToTarget_Implementation(__AicApplyBuffToTarget_FunctionParams* __Params)
	{
		AicApplyBuffToTarget_Implementation(__Params->targetId, __Params->buffId);
	}

	protected unsafe virtual void __CPPCALL_AicRemoveBuff_Implementation(__AicRemoveBuff_FunctionParams* __Params)
	{
		AicRemoveBuff_Implementation(__Params->buffId);
	}

	protected unsafe virtual void __CPPCALL_AicAddTag_Implementation(__AicAddTag_FunctionParams* __Params)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		AicAddTag_Implementation(__Params->tag);
	}

	protected unsafe virtual void __CPPCALL_AicRemoveTag_Implementation(__AicRemoveTag_FunctionParams* __Params)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		AicRemoveTag_Implementation(__Params->tag);
	}

	protected unsafe virtual void __CPPCALL_SetBattleWanderTime_Implementation(__SetBattleWanderTime_FunctionParams* __Params)
	{
		SetBattleWanderTime_Implementation(__Params->min, __Params->max);
	}

	protected unsafe virtual void __CPPCALL_SetBattleWanderIndex_Implementation(__SetBattleWanderIndex_FunctionParams* __Params)
	{
		SetBattleWanderIndex_Implementation(__Params->index);
	}

	protected unsafe virtual void __CPPCALL_AddBattleWanderEndTime_Implementation(__AddBattleWanderEndTime_FunctionParams* __Params)
	{
		AddBattleWanderEndTime_Implementation(__Params->addTime);
	}

	protected unsafe virtual void __CPPCALL_SetAiSenseEnable_Implementation(__SetAiSenseEnable_FunctionParams* __Params)
	{
		SetAiSenseEnable_Implementation(__Params->index, __Params->enable);
	}

	protected unsafe virtual void __CPPCALL_AddOrRemoveAiSense_Implementation(__AddOrRemoveAiSense_FunctionParams* __Params)
	{
		AddOrRemoveAiSense_Implementation(__Params->aiSenseId, __Params->add);
	}

	protected unsafe virtual void __CPPCALL_EnableAiSenseByType_Implementation(__EnableAiSenseByType_FunctionParams* __Params)
	{
		EnableAiSenseByType_Implementation(__Params->type, __Params->enable);
	}

	protected unsafe virtual void __CPPCALL_SetAiHateConfig_Implementation(__SetAiHateConfig_FunctionParams* __Params)
	{
		string aiHateConfig_Implementation = FString.ToString((void*)(&__Params->configId));
		SetAiHateConfig_Implementation(aiHateConfig_Implementation);
	}

	protected unsafe virtual void __CPPCALL_ChangeHatred_Implementation(__ChangeHatred_FunctionParams* __Params)
	{
		ChangeHatred_Implementation(__Params->entityId, __Params->rate, __Params->abs);
	}

	protected unsafe virtual void __CPPCALL_ClearHatred_Implementation(__ClearHatred_FunctionParams* __Params)
	{
		ClearHatred_Implementation(__Params->entityId);
	}

	protected virtual void __CPPCALL_BindPlayerDamageEvents_Implementation()
	{
		BindPlayerDamageEvents_Implementation();
	}

	protected unsafe virtual void __CPPCALL_AddAlertEventBinder_Implementation(__AddAlertEventBinder_FunctionParams* __Params)
	{
		UKuroBooleanEventBinder orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<UKuroBooleanEventBinder>(__Params->eventBinder);
		AddAlertEventBinder_Implementation(orCreateUObjectByNativePointer);
	}

	protected unsafe virtual void __CPPCALL_SetAiAlertConfig_Implementation(__SetAiAlertConfig_FunctionParams* __Params)
	{
		string aiAlertConfig_Implementation = FString.ToString((void*)(&__Params->configId));
		SetAiAlertConfig_Implementation(aiAlertConfig_Implementation);
	}

	protected unsafe virtual void __CPPCALL_SetAiEnable_Implementation(__SetAiEnable_FunctionParams* __Params)
	{
		string key = FString.ToString((void*)(&__Params->key));
		SetAiEnable_Implementation(__Params->enable, key);
	}

	protected unsafe virtual void __CPPCALL_TestChangeAi_Implementation(__TestChangeAi_FunctionParams* __Params)
	{
		string id = FString.ToString((void*)(&__Params->id));
		TestChangeAi_Implementation(id);
	}

	protected unsafe virtual void __CPPCALL_LogReport_Implementation(__LogReport_FunctionParams* __Params)
	{
		LogReport_Implementation(__Params->logId);
	}

	protected unsafe virtual void __CPPCALL_逻辑主控_Implementation(__逻辑主控_FunctionParams* __Params)
	{
		__Params->__Result = 逻辑主控_Implementation();
	}

	protected unsafe virtual void __CPPCALL_移动主控_Implementation(__移动主控_FunctionParams* __Params)
	{
		__Params->__Result = 移动主控_Implementation();
	}

	protected unsafe virtual void __CPPCALL_检查状态机状态_Implementation(__检查状态机状态_FunctionParams* __Params)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		TArray<string> states = new TArray<string>((nint)(&__Params->states), true, true);
		__Params->__Result = 检查状态机状态_Implementation(ref states);
		if (states != null)
		{
			((UnrealProxyObject)states).CopyTo((nint)(&__Params->states), default(UScriptStructStackOnlyPtr));
		}
	}

	protected unsafe virtual void __CPPCALL_切换状态机状态_Implementation(__切换状态机状态_FunctionParams* __Params)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		TArray<string> states = new TArray<string>((nint)(&__Params->states), true, true);
		切换状态机状态_Implementation(ref states);
		if (states != null)
		{
			((UnrealProxyObject)states).CopyTo((nint)(&__Params->states), default(UScriptStructStackOnlyPtr));
		}
	}

	protected unsafe virtual void __CPPCALL_GetCoolDownDone_Implementation(__GetCoolDownDone_FunctionParams* __Params)
	{
		__Params->__Result = GetCoolDownDone_Implementation(__Params->id);
	}

	protected unsafe virtual void __CPPCALL_GetCoolDownRemainTime_Implementation(__GetCoolDownRemainTime_FunctionParams* __Params)
	{
		__Params->__Result = GetCoolDownRemainTime_Implementation(__Params->id);
	}

	protected unsafe virtual void __CPPCALL_SetCoolDown_Implementation(__SetCoolDown_FunctionParams* __Params)
	{
		SetCoolDown_Implementation(__Params->id, __Params->cd);
	}

	protected unsafe virtual void __CPPCALL_InitCooldownEvent_Implementation(__InitCooldownEvent_FunctionParams* __Params)
	{
		UKuroBooleanEventBinder orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<UKuroBooleanEventBinder>(__Params->eventBinder);
		InitCooldownEvent_Implementation(__Params->id, orCreateUObjectByNativePointer);
	}

	protected unsafe virtual void __CPPCALL_StartCooldownTimer_Implementation(__StartCooldownTimer_FunctionParams* __Params)
	{
		StartCooldownTimer_Implementation(__Params->id, __Params->duration);
	}

	protected unsafe virtual void __CPPCALL_GetDebugStateMachine_Implementation(__GetDebugStateMachine_FunctionParams* __Params)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		TArray<FText> output = new TArray<FText>((nint)(&__Params->output), true, true);
		GetDebugStateMachine_Implementation(ref output);
		if (output != null)
		{
			((UnrealProxyObject)output).CopyTo((nint)(&__Params->output), default(UScriptStructStackOnlyPtr));
		}
	}

	protected unsafe virtual void __CPPCALL_GetDebugText_Implementation(__GetDebugText_FunctionParams* __Params)
	{
		byte* num = &__Params->__Result;
		FText debugText_Implementation = GetDebugText_Implementation();
		FText.NativeCopy((void*)num, (void*)((debugText_Implementation != null) ? ((UnrealObject)debugText_Implementation).NativePtr : 0), 1);
	}

	protected virtual void __CPPCALL_ReceiveDestroyed_Implementation()
	{
		ReceiveDestroyed_Implementation();
	}

	static TsAiController()
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0163: Unknown result type (might be due to invalid IL or missing references)
	}
}
