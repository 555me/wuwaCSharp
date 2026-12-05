using System;
using System.Collections.Generic;
using System.Text;
using Aki.Config;
using Aki.TDConfigMgr.Component;
using AkiClient.Game.Aki.Render.RuntimeBP.Character.MaterialController;
using CSharpScript.Core.Utils.StateMachine;
using CSharpScript.Game.Effect;
using CSharpScript.Game.LevelGamePlay;
using CSharpScript.Game.Module.MonsterGroup;
using CSharpScript.Game.Utils.CombatStateMachine;
using UnrealEngine;

namespace CSharpScript.Game.AI.StateMachine.Task;

public class AiStateMachineTaskLeaveFight(AiStateMachineBase stateMachineNode, CombatStateMachineDefine.Fsm.Task state) : AiStateMachineTask(stateMachineNode, state)
{
	public float BlinkTime;

	public bool UsePatrolPointPriority;

	public float MaxStopTime;

	private readonly Vector InitLocation = Vector.Create();

	private bool InBlink;

	private bool Teleported;

	private float BlinkElapseTime;

	private int? ShowMaterialData;

	private int? HideMaterialData;

	private int MoveStateActural;

	private string TsShowEffectDa = "";

	private string TsHideEffectDa = "";

	private string TsShowMaterialDa = "";

	private string TsHideMaterialDa = "";

	private bool Running;

	private const float BLINK_TIME = 1000f;

	private const int BLINK_TYPE = 3;

	protected override bool OnInit(CombatStateMachineDefine.Fsm.Task task)
	{
		BlinkTime = task.TaskLeaveFight.BlinkTime;
		UsePatrolPointPriority = task.TaskLeaveFight.UsePatrolPointPriority;
		MaxStopTime = task.TaskLeaveFight.MaxStopTime;
		return true;
	}

	public override void OnEnter(long? contextId = null)
	{
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b9: Unknown result type (might be due to invalid IL or missing references)
		Running = true;
		Teleported = false;
		AiController aiController = Node.AiController;
		if (aiController == null)
		{
			Log.Instance.Error((ELogModule)27, (ELogAuthor)6, "错误的Controller类型", default(ReadOnlySpan<(string, object)>));
			return;
		}
		Node.SkillComponent.StopAllSkills("AiStateMachineTaskLeaveFight.OnEnter");
		UAnimInstance? mainAnimInstance = Node.AnimationComponent.MainAnimInstance;
		if (mainAnimInstance != null)
		{
			mainAnimInstance.Montage_Stop(0f, (UAnimMontage)null);
		}
		Nullable val = aiController.AiWanderInfos?.AiWander;
		if (!val.HasValue)
		{
			Log instance = Log.Instance;
			AiBase value = aiController.AiBase.Value;
			(string, object) reference = ("AiBaseId", value.Id);
			instance.Error((ELogModule)27, (ELogAuthor)6, "没有配置AiWander", new ReadOnlySpan<(string, object)>(in reference));
		}
		else
		{
			AiWander value2 = val.Value;
			MoveStateActural = value2.ResetMoveState;
			value2 = val.Value;
			TsShowEffectDa = value2.ShowEffectDaPath;
			value2 = val.Value;
			TsHideEffectDa = value2.HideEffectDaPath;
			value2 = val.Value;
			TsShowMaterialDa = value2.ShowMaterialDaPath;
			value2 = val.Value;
			TsHideMaterialDa = value2.HideMaterialDaPath;
		}
		CharacterActorComponent character = aiController.CharActorComp;
		MonsterPatrolInfo monsterInfoByEntityId = MonsterGroupPatrolModel.Instance.GetMonsterInfoByEntityId(((ObjectBase)Node.Entity).Id);
		if (monsterInfoByEntityId != null)
		{
			InitLocation.DeepCopy(monsterInfoByEntityId.PauseLocation);
		}
		else
		{
			AiPatrolConfig config = aiController.AiPatrol.GetConfig();
			Vector val2 = null;
			if (config != null)
			{
				_ = config.SplineEntityId;
				CharacterPatrolComponent component = ((EntityComponent)character).Entity.GetComponent<CharacterPatrolComponent>();
				if (component != null)
				{
					val2 = component.GetLastPatrolLocation(config.SplineEntityId);
				}
			}
			if (val2 != null)
			{
				InitLocation.DeepCopy(val2);
			}
			else
			{
				InitLocation.DeepCopy(Node.AiComponent.HatredInitLocation);
			}
		}
		if (!val.HasValue || MoveStateActural == 3)
		{
			BlinkBegin(character);
		}
		else
		{
			AiStateMachineBase? node = Node;
			if (node != null && node.ActorComponent?.IsAutonomousProxy == true)
			{
				MoveCharacterPoint item = new MoveCharacterPoint
				{
					Index = 0,
					Position = Vector.Create((IVector)(object)InitLocation),
					MoveState = (EPatrolMoveState)MoveStateActural,
					MoveSpeed = 400f
				};
				List<MoveCharacterPoint> list = new List<MoveCharacterPoint>();
				list.Add(item);
				MoveCharacterConfig config2 = new MoveCharacterConfig
				{
					Points = OneOf<MoveCharacterPoint, IList<MoveCharacterPoint>>.op_Implicit((IList<MoveCharacterPoint>)list),
					Navigation = true,
					IsFly = false,
					DebugMode = false,
					Loop = false,
					ReturnTimeoutFailed = MaxStopTime / 1000f,
					Callback = (ELevelEventState result) =>
					{
						if (result == ELevelEventState.Success)
						{
							Finish(finish: true);
						}
						else
						{
							BlinkBegin(character);
							CombatLog.Instance.Warn(CombatLog.EDebugModule.StateMachineNew, Node.Entity, "脱战复位未找到路，瞬移移动回初始点", default(ReadOnlySpan<(string, object)>));
						}
					},
					ReturnFalseWhenNavigationFailed = true
				};
				Node.MoveComponent.MoveAlongPath(config2, "AiStateMachineTaskLeaveFight.OnEnter");
				BaseUnifiedStateComponent baseUnifiedStateComponent = ((EntityComponent)character).Entity.CheckGetComponent<BaseUnifiedStateComponent>();
				if (((EntityComponent)baseUnifiedStateComponent).Valid)
				{
					switch (MoveStateActural)
					{
					case 1:
						baseUnifiedStateComponent.SetMoveState(ECharMoveState.Walk);
						break;
					case 2:
						baseUnifiedStateComponent.SetMoveState(ECharMoveState.Run);
						break;
					}
				}
			}
		}
		SetAiSceneEnable(aiController, enable: false);
	}

	private void SetAiSceneEnable(AiController aiController, bool enable)
	{
		if (aiController.AiPerception is AiPerception aiPerception)
		{
			aiPerception.SetAllAiSenseEnable(enable);
		}
	}

	protected override void OnTick(float delta, long? contextId = null)
	{
		if (Node.AiController == null)
		{
			Finish(finish: false);
		}
		else if (InBlink)
		{
			BlinkTick(delta);
		}
	}

	private void Finish(bool finish)
	{
		if (Running)
		{
			Node.TaskFinished = true;
			Running = false;
		}
	}

	public override void OnExit(long? contextId = null)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		AiController aiController = Node.AiController;
		aiController.CharActorComp.SetInputDirect(OneOf<Vector, FVectorDouble, FVector>.op_Implicit(Vector.ZeroVectorProxy));
		SetAiSceneEnable(aiController, enable: true);
		TsBaseCharacter actor = Node.ActorComponent.Actor;
		if (InBlink)
		{
			((AActor)actor).SetActorEnableCollision(true);
			Log.Instance.Info((ELogModule)27, (ELogAuthor)58, "AiWander[OnClear]怪物闪烁导致Actor碰撞为True", new ReadOnlySpan<(string, object)>(("Actor:", (object)actor)));
		}
		if (HideMaterialData >= 0)
		{
			actor.CharRenderingComponent.RemoveMaterialControllerData(HideMaterialData.Value);
		}
		if (ShowMaterialData >= 0)
		{
			actor.CharRenderingComponent.RemoveMaterialControllerData(ShowMaterialData.Value);
		}
		InBlink = false;
		Teleported = false;
		BlinkElapseTime = 0f;
		HideMaterialData = null;
		ShowMaterialData = null;
	}

	private void BlinkBegin(CharacterActorComponent actor)
	{
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		InBlink = true;
		BlinkElapseTime = 0f;
		ShowMaterialData = null;
		HideMaterialData = null;
		if (!string.IsNullOrEmpty(TsHideEffectDa))
		{
			int id = EffectSystem.Instance.SpawnEffect((UObject?)(object)GlobalData.World, new Nullable(MathUtils.Instance.DefaultTransformDouble), TsHideEffectDa, "[AiStateMachineTaskLeaveFight.BlinkMoveBegin] hideEffect", new EffectContext(((ObjectBase)((EntityComponent)actor).Entity).Id));
			OneOf<KuroEffectActorHandle, AActor> effectActor = EffectSystem.Instance.GetEffectActor(id);
			if (effectActor.IsValid())
			{
				effectActor.D_K2_SetActorLocation(actor.ActorLocation, bSweep: false, ref WorldGlobal.SweepHitResult, bTeleport: false);
			}
			else
			{
				Log.Instance.Warn((ELogModule)27, (ELogAuthor)58, "AiWander瞬移隐藏特效生成失败", new ReadOnlySpan<(string, object)>(("Type", (object)((UnrealUObject)actor.Actor).GetName())));
			}
		}
		if (!string.IsNullOrEmpty(TsHideMaterialDa))
		{
			ResourceSystem.Instance.LoadAsync<PD_CharacterControllerData_C>(TsHideMaterialDa, (Action<PD_CharacterControllerData_C, string>)((PD_CharacterControllerData_C? hideMaterial, string assetPath) =>
			{
				Log.Instance.Info((ELogModule)27, (ELogAuthor)58, "脱战隐藏材质加载回调", new ReadOnlySpan<(string, object)>(("Type", (object)((UnrealUObject)actor.Actor).GetName())));
				if (((StateMachineCommon<AiStateMachineGroup, string>)(object)Node).Activated)
				{
					HideMaterialData = actor.Actor.CharRenderingComponent.AddMaterialControllerData((UObject?)(object)hideMaterial);
				}
			}), 100, "js_undefined");
		}
		else
		{
			HideMaterialData = -1;
		}
	}

	private void BlinkTick(float delta)
	{
		BlinkElapseTime += delta;
		if (BlinkElapseTime >= BlinkTime - 1000f && !Teleported)
		{
			BlinkTeleport();
			Teleported = true;
		}
		if (BlinkElapseTime >= BlinkTime)
		{
			BlinkEnd();
		}
	}

	private void BlinkTeleport()
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_022d: Unknown result type (might be due to invalid IL or missing references)
		CharacterActorComponent actor = Node.ActorComponent;
		Node.ActorComponent.SetMoveControlled(controlled: true, BlinkTime * 0.001f, "脱战传送");
		actor.SetActorLocation(InitLocation.ToUeVector(false), "脱战节点.执行瞬移重置位置", sweep: false);
		actor.FixBornLocation("脱战节点.修正角色地面位置");
		((AActor)actor.Actor).SetActorEnableCollision(true);
		Log.Instance.Info((ELogModule)27, (ELogAuthor)58, "AiWander[BlinkMoveTick]怪物闪烁导致Actor碰撞为True", new ReadOnlySpan<(string, object)>(("Actor:", (object)((UnrealUObject)actor.Actor).GetName())));
		ResetAiInfo(actor);
		if (!string.IsNullOrEmpty(TsShowEffectDa))
		{
			int id = EffectSystem.Instance.SpawnEffect((UObject?)(object)GlobalData.World, new Nullable(MathUtils.Instance.DefaultTransformDouble), TsShowEffectDa, "[AiStateMachineTaskLeaveFight.BlinkMoveTick] showEffect", new EffectContext(((ObjectBase)((EntityComponent)actor).Entity).Id));
			OneOf<KuroEffectActorHandle, AActor> effectActor = EffectSystem.Instance.GetEffectActor(id);
			if (effectActor.IsValid())
			{
				effectActor.D_K2_SetActorLocation(actor.ActorLocation, bSweep: false, ref WorldGlobal.SweepHitResult, bTeleport: false);
			}
			else
			{
				Log.Instance.Warn((ELogModule)27, (ELogAuthor)58, "AiWander瞬移显示特效生成失败", new ReadOnlySpan<(string, object)>(("Type", (object)((UnrealUObject)actor.Actor).GetName())));
			}
		}
		if (HideMaterialData >= 0)
		{
			actor.Actor.CharRenderingComponent.RemoveMaterialControllerData(HideMaterialData.Value);
			HideMaterialData = null;
		}
		if (!string.IsNullOrEmpty(TsShowMaterialDa))
		{
			ResourceSystem.Instance.LoadAsync<PD_CharacterControllerData_C>(TsShowMaterialDa, (Action<PD_CharacterControllerData_C, string>)((PD_CharacterControllerData_C? showMaterial, string assetPath) =>
			{
				if (((StateMachineCommon<AiStateMachineGroup, string>)(object)Node).Activated)
				{
					ShowMaterialData = actor.Actor.CharRenderingComponent.AddMaterialControllerData((UObject?)(object)showMaterial);
				}
			}), 100, "js_undefined");
		}
		else
		{
			ShowMaterialData = -1;
		}
		actor.SetInputDirect(OneOf<Vector, FVectorDouble, FVector>.op_Implicit(Vector.ZeroVectorProxy));
	}

	private bool BlinkEnd()
	{
		CharacterActorComponent actorComponent = Node.ActorComponent;
		if (InBlink)
		{
			InBlink = false;
			if (!((AActor)actorComponent.Actor).bActorEnableCollision)
			{
				Log.Instance.Error((ELogModule)27, (ELogAuthor)58, "AiWander[BlinkMoveEnd]怪物闪烁此刻Actor碰撞不应该为False,查看[BlinkMoveTick]是否置为True", new ReadOnlySpan<(string, object)>(("Actor:", (object)((UnrealUObject)actorComponent.Actor).GetName())));
			}
			if (ShowMaterialData >= 0)
			{
				actorComponent.Actor.CharRenderingComponent.RemoveMaterialControllerData(ShowMaterialData.Value);
				ShowMaterialData = null;
			}
			Finish(finish: true);
			return true;
		}
		return false;
	}

	private void ResetAiInfo(CharacterActorComponent actor)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		FRotator rotation = Node.Entity.GetComponent<CreatureDataComponent>().GetRotation();
		actor.SetActorRotation(rotation, "脱战节点.重置为基础方法", sweep: false);
	}

	public override void ToString(StringBuilder outBuilder, int depth = 0)
	{
		AiStateMachineHelper.AppendDepthSpace(outBuilder, depth);
	}
}
