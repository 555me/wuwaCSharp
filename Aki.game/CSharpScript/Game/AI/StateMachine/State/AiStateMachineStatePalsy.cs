using System;
using System.Text;
using AkiClient.Game.Aki.Character.BaseCharacter;
using CSharpScript.Game.Camera;
using CSharpScript.Game.NewWorld.Pawn.Component;
using CSharpScript.Game.Utils.CombatStateMachine;
using UnrealEngine;

namespace CSharpScript.Game.AI.StateMachine.State;

public class AiStateMachineStatePalsy(AiStateMachineBase stateMachineNode, CombatStateMachineDefine.Fsm.State state) : AiStateMachineState(stateMachineNode, state)
{
	private string CounterAttackEffect = "";

	private string CounterAttackCamera = "";

	public override void OnActivate(AiStateMachineBase? lastState = null, long? contextId = null)
	{
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0327: Unknown result type (might be due to invalid IL or missing references)
		//IL_032c: Unknown result type (might be due to invalid IL or missing references)
		//IL_033d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0342: Unknown result type (might be due to invalid IL or missing references)
		//IL_0346: Unknown result type (might be due to invalid IL or missing references)
		//IL_017d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0183: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ee: Unknown result type (might be due to invalid IL or missing references)
		if (!string.IsNullOrEmpty(CounterAttackCamera))
		{
			CounterAttackCameraData loadedAsset = ResourceSystem.Instance.GetLoadedAsset<CounterAttackCameraData>(CounterAttackCamera);
			if (loadedAsset != null)
			{
				bool flag = loadedAsset.CameraData.摄像机配置.IsAiControlModifier || !CameraUtility.CheckIsAiControlRole(GetCounterAttacker());
				if (flag)
				{
					CameraController.Instance.MainModel.FightCamera.LogicComponent.ApplyCameraModify(loadedAsset.CameraData.Tag, loadedAsset.CameraData.持续时间, loadedAsset.CameraData.淡入时间, loadedAsset.CameraData.淡出时间, loadedAsset.CameraData.摄像机配置, null, loadedAsset.CameraData.打断淡出时间, null, null, default, loadedAsset.CameraData.CameraAttachSocket);
				}
				Node?.TimeScaleComponent?.SetTimeScale(loadedAsset.VictimTimeScale.优先级, loadedAsset.VictimTimeScale.时间膨胀值, loadedAsset.VictimTimeScale.时间膨胀变化曲线, loadedAsset.VictimTimeScale.时间膨胀时长, ETimeScaleSourceType.BeCountered);
				EntityHandle currentTarget = Node.AiController.AiHateList.GetCurrentTarget();
				if (currentTarget != null)
				{
					((Entity)currentTarget.Entity).GetComponent<PawnTimeScaleComponent>().SetTimeScale(loadedAsset.AttackerTimeScale.优先级, loadedAsset.AttackerTimeScale.时间膨胀值, loadedAsset.AttackerTimeScale.时间膨胀变化曲线, loadedAsset.AttackerTimeScale.时间膨胀时长, ETimeScaleSourceType.BeCountered);
				}
				if (((loadedAsset.CameraShake != TSubclassOf<UCameraShakeBase>.op_Implicit((UClass)null)) & flag) && !CameraController.Instance.MainModel.IsModeEnabled(ECustomCameraMode.Widget) && !CameraController.Instance.MainModel.IsModeEnabled(ECustomCameraMode.Sequence))
				{
					FVectorDouble value = ((AActor)((Entity)CameraModel.Instance.MainModel.FightCamera).GetComponent<FightCameraDisplayComponent>().CameraActor).D_K2_GetActorLocation();
					CameraController.Instance.PlayWorldCameraShake(loadedAsset.CameraShake, value, 0f, 100f, 1f, shakeTowardsEpicenter: false);
				}
			}
			else
			{
				CreatureDataComponent component = Node.Entity.GetComponent<CreatureDataComponent>();
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray3<(string, object)> buffer = default;
				ref(string, object) reference = ref buffer[0];
				CharacterActorComponent? actorComponent = Node.ActorComponent;
				reference = ("actorName", (actorComponent != null) ? ((UnrealUObject)actorComponent.Actor).GetName() : null);
				buffer[1] = ("pbDataId", component.GetPbDataId());
				buffer[2] = ("path", CounterAttackCamera);
				instance.Error((ELogModule)20, (ELogAuthor)14, "AiStateMachineStatePalsy Camera 资源加载资产为空", (ReadOnlySpan<(string, object)>)buffer);
			}
		}
		if (string.IsNullOrEmpty(CounterAttackEffect))
		{
			return;
		}
		CounterAttackEffectData loadedAsset2 = ResourceSystem.Instance.GetLoadedAsset<CounterAttackEffectData>(CounterAttackEffect);
		if (loadedAsset2 != null)
		{
			HitInformation hitInformation = Node?.HitComponent?.LastHitData;
			if (hitInformation == null)
			{
				return;
			}
			AiStateMachineBase? node = Node;
			if (node != null)
			{
				CharacterHitComponent? hitComponent = node.HitComponent;
				if (hitComponent != null)
				{
					string? effectPath = ((object)loadedAsset2.EffectDA.AssetPathName/*cast due to constrained. prefix*/).ToString();
					FVector scale = loadedAsset2.Scale;
					hitComponent.PlayCounterAttackEffect(hitInformation, effectPath, new FVectorDouble(ref scale));
				}
			}
		}
		else
		{
			CreatureDataComponent component2 = Node.Entity.GetComponent<CreatureDataComponent>();
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
			ref(string, object) reference2 = ref buffer2[0];
			CharacterActorComponent? actorComponent2 = Node.ActorComponent;
			reference2 = ("actorName", (actorComponent2 != null) ? ((UnrealUObject)actorComponent2.Actor).GetName() : null);
			buffer2[1] = ("pbDataId", component2.GetPbDataId());
			buffer2[2] = ("path", CounterAttackEffect);
			instance2.Error((ELogModule)20, (ELogAuthor)14, "AiStateMachineStatePalsy Effect 资源加载资产为空", (ReadOnlySpan<(string, object)>)buffer2);
		}
	}

	public override void OnDeactivate(AiStateMachineBase? nextState = null, long? contextId = null)
	{
	}

	private Entity? GetCounterAttacker()
	{
		Entity val = Node?.HitComponent?.LastHitData?.Attacker;
		if (val != null && ((ObjectBase)val).Valid)
		{
			return val;
		}
		return (Entity?)(object)Node?.AiController?.AiHateList.GetCurrentTarget()?.Entity;
	}

	protected override bool OnInit(CombatStateMachineDefine.Fsm.State state)
	{
		CounterAttackEffect = state.BindPalsy.CounterAttackEffect;
		CounterAttackCamera = state.BindPalsy.CounterAttackCamera;
		return true;
	}

	public override void ToString(StringBuilder outBuilder, int depth = 0)
	{
		AiStateMachineHelper.AppendDepthSpace(outBuilder, depth);
	}
}
