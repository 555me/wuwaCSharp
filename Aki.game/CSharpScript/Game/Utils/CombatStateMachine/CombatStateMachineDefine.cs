using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace CSharpScript.Game.Utils.CombatStateMachine;

public class CombatStateMachineDefine
{
	public static class Fsm
	{
		public enum EFsmSyncKey
		{
			RandomMontageIndex = 1,
			MoveToTarget
		}

		public enum ETaskType
		{
			TaskSkill = 1,
			TaskSkillByName = 2,
			TaskRandomMontage = 3,
			TaskLeaveFight = 101,
			TaskMontage = 102,
			TaskMoveToTarget = 103,
			TaskPatrol = 104,
			TaskBeHitMontage = 105,
			TaskGroupPatrol = 106,
			TaskGroupPerform = 107
		}

		public class Task
		{
			public int Type;

			public bool CanBeInterrupt;

			public TaskSkill? TaskSkill;

			public TaskSkillByName? TaskSkillByName;

			public TaskRandomMontage? TaskRandomMontage;

			public TaskLeaveFight? TaskLeaveFight;

			public TaskMontage? TaskMontage;

			public TaskMoveToTarget? TaskMoveToTarget;

			public TaskPatrol? TaskPatrol;

			public TaskBeHitMontage? TaskBeHitMontage;

			public TaskGroupPatrol? TaskGroupPatrol;

			public TaskGroupPerform? TaskGroupPerform;

			public string? Name;
		}

		public class TaskSkill
		{
			public int SkillId;

			public int ConfigReplaceTagId;

			public string ConfigReplaceTagName = "";
		}

		public class TaskSkillByName
		{
			public string SkillName = "";

			public int ConfigReplaceTagId;

			public string ConfigReplaceTagName = "";
		}

		public class TaskRandomMontage
		{
			public List<string>? MontageNames;

			public bool HideOnLoading;

			public float BlendInTime;

			public bool RandomByClient;
		}

		public class TaskLeaveFight
		{
			public float BlinkTime;

			public float MaxStopTime;

			public bool UsePatrolPointPriority;
		}

		public class TaskMontage
		{
			public string MontageName = "";

			public bool HideOnLoading;

			public float BlendInTime;

			public bool ForcePush2Server;

			public int ConfigReplaceTagId;

			public string ConfigReplaceTagName = "";
		}

		public class TaskMoveToTarget
		{
			public int TargetType;

			public int MoveState;

			public float EndDistance;

			public float TurnSpeed;

			public bool WalkOff;
		}

		public class TaskPatrol
		{
			public int MoveState;

			public bool OpenDebugMode;

			public int SplineIndex = -1;
		}

		public class TaskBeHitMontage
		{
			public string DefaultMontageName = "";

			[JsonConverter(typeof(MontageMapConverter))]
			public List<(int, string)> MontageMap = new List<(int, string)>();

			public float BlendInTime;
		}

		public class MontageMapConverter : JsonConverter<List<(int, string)>>
		{
			public override List<(int, string)> Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
			{
				if (reader.TokenType != JsonTokenType.StartArray)
				{
					throw new JsonException("Expected start of array for tuple.");
				}
				List<(int, string)> list = new List<(int, string)>();
				while (reader.Read() && reader.TokenType != JsonTokenType.EndArray)
				{
					if (reader.TokenType != JsonTokenType.StartArray)
					{
						throw new JsonException("Expected start of array for tuple.");
					}
					reader.Read();
					int @int = reader.GetInt32();
					reader.Read();
					string item = reader.GetString();
					reader.Read();
					list.Add((@int, item));
				}
				return list;
			}

			public override void Write(Utf8JsonWriter writer, List<(int, string)> value, JsonSerializerOptions options)
			{
				writer.WriteStartArray();
				foreach (var item in value)
				{
					writer.WriteStartArray();
					writer.WriteNumberValue(item.Item1);
					writer.WriteStringValue(item.Item2);
					writer.WriteEndArray();
				}
				writer.WriteEndArray();
			}
		}

		public class TaskGroupPatrol
		{
		}

		public class TaskGroupPerform
		{
		}

		public enum EActionType
		{
			ActionAddBuff = 1,
			ActionRemoveBuff = 2,
			ActionCastSkill = 3,
			ActionCancelSkill = 4,
			ActionResetStatus = 7,
			ActionEnterFight = 8,
			ActionCastSkillByName = 9,
			ActionCancelSkillByName = 10,
			ActionInstChangeStateTag = 11,
			ActionResetPart = 12,
			ActionActivatePart = 13,
			ActionActivateSkillGroup = 14,
			ActionDispatchEvent = 15,
			ActionSetRageFullAttribute = 19,
			ActionAddTagCount = 20,
			ActionRemoveTagCount = 21,
			ActionDispatchGameEvent = 22,
			ActionCue = 101,
			ActionStopMontage = 102,
			ActionExitHit = 103,
			ActionSendGameplayEvent = 104,
			ActionCameraLockOn = 105
		}

		public class Action
		{
			public int Type;

			public ActionAddBuff? ActionAddBuff;

			public ActionRemoveBuff? ActionRemoveBuff;

			public ActionCastSkill? ActionCastSkill;

			public ActionCancelSkill? ActionCancelSkill;

			public ActionResetStatus? ActionResetStatus;

			public ActionEnterFight? ActionEnterFight;

			public ActionCastSkillByName? ActionCastSkillByName;

			public ActionCancelSkillByName? ActionCancelSkillByName;

			public ActionInstChangeStateTag? ActionInstChangeStateTag;

			public ActionResetPart? ActionResetPart;

			public ActionActivatePart? ActionActivatePart;

			public ActionActivateSkillGroup? ActionActivateSkillGroup;

			public ActionDispatchEvent? ActionDispatchEvent;

			public ActionCue? ActionCue;

			public ActionStopMontage? ActionStopMontage;

			public ActionExitHit? ActionExitHit;

			public ActionSendGameplayEvent? ActionSendGameplayEvent;

			public ActionSetRageFullAttribute? ActionSetRageFullAttribute;

			public ActionAddTagCount? ActionAddTagCount;

			public ActionRemoveTagCount? ActionRemoveTagCount;

			public ActionDispatchGameEvent? ActionDispatchGameEvent;

			public ActionCameraLockOn? ActionCameraLockOn;

			public string? Name;
		}

		public class ActionAddBuff
		{
			public long BuffId;
		}

		public class ActionRemoveBuff
		{
			public long BuffId;
		}

		public class ActionCastSkill
		{
			public int SkillId;
		}

		public class ActionCancelSkill
		{
			public int SkillId;
		}

		public class ActionResetStatus
		{
		}

		public class ActionEnterFight
		{
		}

		public class ActionCastSkillByName
		{
			public string SkillName = "";
		}

		public class ActionCancelSkillByName
		{
			public string SkillName = "";
		}

		public class ActionInstChangeStateTag
		{
			public int TagId;
		}

		public class ActionResetPart
		{
			public string PartName = "";

			public bool ResetActivate;

			public bool ResetLife;
		}

		public class ActionActivatePart
		{
			public string PartName = "";

			public bool Activate;
		}

		public class ActionActivateSkillGroup
		{
			public int ConfigId;

			public bool Activate;
		}

		public class ActionDispatchEvent
		{
			public string Event = "";
		}

		public class ActionCue
		{
			public List<long>? CueIds;

			public int ConfigReplaceTagId;

			public string ConfigReplaceTagName = "";
		}

		public class ActionStopMontage
		{
			public float BlendOutTime;
		}

		public class ActionExitHit
		{
		}

		public class ActionSendGameplayEvent
		{
			public int TagId;
		}

		public class ActionSetRageFullAttribute
		{
		}

		public class ActionAddTagCount
		{
			public int TagId;

			public int Count;
		}

		public class ActionRemoveTagCount
		{
			public int TagId;

			public int Count;
		}

		public class ActionDispatchGameEvent
		{
		}

		public class ActionCameraLockOn
		{
			public bool Enable;
		}

		public enum EStateType
		{
			BindBuff = 1,
			BindSkill = 2,
			BindTag = 3,
			BindSkillByName = 4,
			BindSkillCounter = 6,
			BindDelaySuicide = 7,
			BindAiHateConfig = 102,
			BindAiSenseEnable = 103,
			BindCue = 104,
			BindDisableActor = 105,
			BindBoneVisible = 108,
			BindMeshVisible = 109,
			BindBoneCollision = 110,
			BindPartPanelVisible = 111,
			BindDeathMontage = 112,
			BindPalsy = 113,
			BindCollisionChannel = 114,
			BindDisableCollision = 115,
			BindDeathMontageByTag = 116
		}

		public class State
		{
			public int Type;

			public BindBuff? BindBuff;

			public BindSkill? BindSkill;

			public BindTag? BindTag;

			public BindSkillByName? BindSkillByName;

			public BindSkillCounter? BindSkillCounter;

			public BindDelaySuicide? BindDelaySuicide;

			public BindAiHateConfig? BindAiHateConfig;

			public BindAiSenseEnable? BindAiSenseEnable;

			public BindCue? BindCue;

			public BindDisableActor? BindDisableActor;

			public BindLeaveFight? BindLeaveFight;

			public BindMontage? BindMontage;

			public BindBoneVisible? BindBoneVisible;

			public BindMeshVisible? BindMeshVisible;

			public BindBoneCollision? BindBoneCollision;

			public BindPartPanelVisible? BindPartPanelVisible;

			public BindDeathMontage? BindDeathMontage;

			public BindPalsy? BindPalsy;

			public BindCollisionChannel? BindCollisionChannel;

			public BindDisableCollision? BindDisableCollision;

			public BindDeathMontageByTag? BindDeathMontageByTag;

			public string? Name;
		}

		public class BindBuff
		{
			public long BuffId;
		}

		public class BindSkill
		{
			public int SkillId;
		}

		public class BindTag
		{
			public int TagId;
		}

		public class BindSkillByName
		{
			public string SkillName = "";
		}

		public class BindSkillCounter
		{
			public int[]? SkillIds;

			public string BlackboardKey = "";

			public int AddValueMin;

			public int AddValueMax;

			public bool Reset;
		}

		public class BindDelaySuicide
		{
			public float SuicideDelay;

			public float DestroyDelay;
		}

		public class BindActivateSkillGroup
		{
			public int ConfigId;
		}

		public class BindAiHateConfig
		{
			public int ConfigId;
		}

		public class BindAiSenseEnable
		{
			public int ConfigId;
		}

		public class BindCue
		{
			public List<long>? CueIds;

			public bool HideOnLoading;

			public int ConfigReplaceTagId;

			public string ConfigReplaceTagName = "";
		}

		public class BindDisableActor
		{
		}

		public class BindLeaveFight
		{
			public float RandomRadius;

			public float MinWanderDistance;

			public float MaxNavigationMillisecond;

			public bool MoveStateForWanderOrReset;

			public float MaxStopTime;

			public float BlinkTime;

			public bool UsePatrolPointPriority;
		}

		public class BindMontage
		{
			public string MontageName = "";

			public bool HideOnLoading;
		}

		public class BindBoneVisible
		{
			public string BoneName = "";

			public bool Visible;
		}

		public class BindMeshVisible
		{
			public string Tag = "";

			public bool Visible;

			public bool PropagateToChildren;
		}

		public class BindBoneCollision
		{
			public string BoneName = "";

			public bool IsBlockPawn;

			public bool IsBulletDetect;

			public bool IsBlockCamera;

			public bool IsBlockPawnOnExit;

			public bool IsBulletDetectOnExit;

			public bool IsBlockCameraOnExit;

			public bool IsActiveOcclusionDither;

			public bool IsActiveOcclusionDitherOnExit;
		}

		public class BindPartPanelVisible
		{
			public string PartName = "";

			public bool Visible;
		}

		public class BindDeathMontage
		{
			public int DeathType;

			public string MontageName = "";
		}

		public class BindDeathMontageByTag
		{
			public int[]? MontageTagIds;

			public string[]? MontageTagNames;

			public string[]? TagMontageNames;
		}

		public class BindPalsy
		{
			public string CounterAttackEffect = "";

			public string CounterAttackCamera = "";
		}

		public class BindCollisionChannel
		{
			public List<int>? IgnoreChannels;
		}

		public class BindDisableCollision
		{
		}

		public enum EConditionType
		{
			CondAnd = 1,
			CondOr = 2,
			CondTrue = 4,
			CondHpLessThan = 11,
			CondSkillEnd = 13,
			CondTag = 14,
			CondBBValueCompare = 15,
			CondAttrCompare = 16,
			CondAttribute = 17,
			CondAttributeRate = 18,
			CondCheckState = 19,
			CondHate = 20,
			CondTimer = 22,
			CondWaitClient = 23,
			CondCheckStateByName = 24,
			CondInstStateChange = 25,
			CondBuffStack = 26,
			CondPartLife = 27,
			CondCheckPartActivated = 28,
			CondListenEvent = 29,
			CondCheckLastState = 31,
			CondCheckDissolveCombine = 32,
			CondTaskFinish = 101,
			CondMontageTimeRemaining = 102,
			CondListenBeHit = 103,
			CondHasMoveInput = 104,
			CondMontageTimeElapsing = 105,
			CondCheckGroupPatrol = 106,
			CondCheckPositionState = 108,
			CondCheckGroupPerform = 109
		}

		public class Condition
		{
			public int Type;

			public bool Reverse;

			public int Index;

			public bool? IsClient;

			public CondAnd? CondAnd;

			public CondOr? CondOr;

			public CondTrue? CondTrue;

			public CondHpLessThan? CondHpLessThan;

			public CondSkillEnd? CondSkillEnd;

			public CondTag? CondTag;

			public CondBBValueCompare? CondBBValueCompare;

			public CondAttrCompare? CondAttrCompare;

			public CondAttribute? CondAttribute;

			public CondAttributeRate? CondAttributeRate;

			public CondCheckState? CondCheckState;

			public CondHate? CondHate;

			public CondTimer? CondTimer;

			public CondWaitClient? CondWaitClient;

			public CondCheckStateByName? CondCheckStateByName;

			public CondInstStateChange? CondInstStateChange;

			public CondBuffStack? CondBuffStack;

			public CondPartLife? CondPartLife;

			public CondCheckPartActivated? CondCheckPartActivated;

			public CondListenEvent? CondListenEvent;

			public CondCheckPositionState? CondCheckPositionState;

			public CondTaskFinish? CondTaskFinish;

			public CondMontageTimeRemaining? CondMontageTimeRemaining;

			public CondListenBeHit? CondListenBeHit;

			public CondHasMoveInput? CondHasMoveInput;

			public CondMontageTimeElapsing? CondMontageTimeElapsing;

			public CondCheckGroupPatrol? CondCheckGroupPatrol;

			public CondCheckGroupPerform? CondCheckGroupPerform;

			public CondCheckLastState? CondCheckLastState;

			public CondCheckDissolveCombine? CondCheckDissolveCombine;

			public string? Name;
		}

		public class CondAnd
		{
			public List<int>? Conditions;
		}

		public class CondOr
		{
			public List<int>? Conditions;
		}

		public class CondTrue
		{
		}

		public class CondHpLessThan
		{
			public float HpRatio;
		}

		public class CondSkillEnd
		{
		}

		public class CondTag
		{
			public int TagId;

			public string TagName = "";
		}

		public class CondBBValueCompare
		{
			public int Key1;

			public int Key2;

			public int Compare;
		}

		public class CondAttrCompare
		{
			public int Attr1;

			public int Attr2;

			public int Compare;
		}

		public class CondAttribute
		{
			public int AttributeId;

			public float Min;

			public float Max;
		}

		public class CondAttributeRate
		{
			public int AttributeId;

			public float Denominator;

			public float Min;

			public float Max;
		}

		public class CondCheckState
		{
			public int TargetState;
		}

		public class CondHate
		{
		}

		public class CondTimer
		{
			public float MinTime;

			public float MaxTime;
		}

		public class CondWaitClient
		{
		}

		public class CondCheckStateByName
		{
			public string TargetStateName = "";
		}

		public class CondInstStateChange
		{
			public int TagId;
		}

		public class CondBuffStack
		{
			public long BuffId;

			public int MinStack;

			public int MaxStack;
		}

		public class CondPartLife
		{
			public string PartName = "";

			public bool CheckRate;

			public float Min;

			public float Max;
		}

		public class CondCheckPartActivated
		{
			public string PartName = "";
		}

		public class CondListenEvent
		{
			public string Event = "";
		}

		public class CondCheckPositionState
		{
			public int PositionState;
		}

		public class CondTaskFinish
		{
		}

		public class CondMontageTimeRemaining
		{
			public float Time;
		}

		public class CondListenBeHit
		{
			public bool NoHitAnimation;

			public bool SoftKnock;

			public bool HeavyKnock;

			public bool KnockUp;

			public bool KnockDown;

			public bool Parry;

			public bool BreakWeakness;

			public int VisionCounterAttackId;
		}

		public class CondHasMoveInput
		{
		}

		public class CondCheckGroupPatrol
		{
		}

		public class CondCheckGroupPerform
		{
		}

		public class CondMontageTimeElapsing
		{
			public float Time;
		}

		public class CondCheckLastState
		{
			public string TargetStateName = "";
		}

		public class CondCheckDissolveCombine
		{
		}

		public enum ETransitionPredictionType
		{
			Server,
			Autonomous,
			Simulated
		}

		public class Transition
		{
			public int From;

			public int To;

			public ETransitionPredictionType? TransitionPredictionType;

			public int Weight;

			public List<Condition>? Conditions;
		}

		public enum ETakeControlType
		{
			Default,
			ReEnter
		}

		public enum ETransitionRule
		{
			Priority,
			Weight
		}

		public class Node
		{
			public int Uuid;

			public int? ReferenceUuid;

			public int? OverrideCommonUuid;

			public bool IsAnimStateMachine;

			public bool IsConduitNode;

			public bool IsAnyState;

			public string Name = "";

			public ETakeControlType TakeControlType;

			public ETransitionRule TransitionRule;

			public Task? Task;

			public List<State>? BindStates;

			public List<Action>? OnEnterActions;

			public List<Action>? OnExitActions;

			public List<Transition>? Transitions;

			public List<int>? Children;
		}

		public class StateMachineGroup
		{
			public int? Version;

			public List<int>? StateMachines;

			public List<Node>? Nodes;
		}
	}
}
