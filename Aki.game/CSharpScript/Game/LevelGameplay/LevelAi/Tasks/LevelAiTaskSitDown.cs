using System;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.NewWorld.Pawn.Component;
using CSharpScript.Game.NewWorld.Pawn.Controllers;
using CSharpScript.Game.NewWorld.SceneItem;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelAi.Tasks;

public class LevelAiTaskSitDown : LevelAiTask
{
	private const float NEARBY_CHAIR_OFFSET = 100f;

	private const float MOVE_TO_NEARBY_CHAIR_SPEED = 100f;

	private const float MOVE_TO_CHAIR_SPEED = 70f;

	public bool CanRecordPlanProgress;

	public int Cost;

	private bool IsInit;

	private EntityHandle? ItemEntity;

	private bool ChairNeedSetMorph;

	public override void MakePlanExpansions(PlanningContext context, LevelAiWorldState worldState)
	{
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("LevelIndex", context.CurrentLevelIndex);
		buffer[1] = ("StepIndex", context.CurrentStepIndex);
		PrintDescription("Sit Down Task Make Plan Expansions", buffer);
		if (!IsInit)
		{
			Init();
		}
		CreatePlanSteps(context, worldState.MakeCopy());
	}

	public void Init()
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Expected I4, but got Unknown
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Expected Obj, but got Unknown
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Expected Obj, but got Unknown
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Expected Obj, but got Unknown
		if (IsInit)
		{
			return;
		}
		ActionParams? val = Params;
		NpcLeisureInteract val2 = (NpcLeisureInteract)(object)((val is NpcLeisureInteract) ? val : null);
		if (val2 != null)
		{
			NotifyTick = false;
			NotifyTaskFinished = false;
			ENpcLeisureInteract type = val2.Option.Type;
			switch ((int)type)
			{
			case 0:
				SitDown((INpcSitDown)val2.Option);
				NotifyTick = ChairNeedSetMorph;
				NotifyTaskFinished = ChairNeedSetMorph;
				break;
			case 1:
				Swing((INpcSwing)val2.Option);
				break;
			case 2:
				SwingGetUp((INpcSwingGetUp)val2.Option);
				break;
			}
		}
	}

	private void Swing(INpcSwing option)
	{
		WorldEntity? worldEntity = CreatureModel.Instance.GetEntityByPbDataId(option.TargetNpcId)?.Entity;
		if (worldEntity != null)
		{
			((Entity)worldEntity).GetComponent<CharacterSwingComponent>()?.StartSwing(option.SwingDa, option.EntityId, option.SkipSitDown == true);
		}
	}

	private void SwingGetUp(INpcSwingGetUp option)
	{
		WorldEntity? worldEntity = CreatureModel.Instance.GetEntityByPbDataId(option.TargetNpcId)?.Entity;
		if (worldEntity != null)
		{
			((Entity)worldEntity).GetComponent<CharacterSwingComponent>()?.ExitLoopSwing();
		}
	}

	private void SitDown(INpcSitDown option)
	{
		//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_028f: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ba: Unknown result type (might be due to invalid IL or missing references)
		int posEntityId = option.PosEntityId;
		ItemEntity = CreatureModel.Instance.GetEntityByPbDataId(posEntityId);
		if (ItemEntity == null)
		{
			Log.Instance.Info((ELogModule)96, (ELogAuthor)51, $"[LevelAiTaskSitDown] Cannot Find Corresponding Item Entity for: {posEntityId}", default(ReadOnlySpan<(string, object)>));
			return;
		}
		PawnInteractNewComponent component = ((Entity)ItemEntity.Entity).GetComponent<PawnInteractNewComponent>();
		if (component == null)
		{
			Log.Instance.Error((ELogModule)96, (ELogAuthor)51, $"[LevelAiTaskSitDown] Item Entity {posEntityId} has no PawnInteractNewComponent", default(ReadOnlySpan<(string, object)>));
		}
		else
		{
			if (!(component.GetSubEntityInteractLogicController() is PawnChairController pawnChairController) || !pawnChairController.IsSceneInteractionLoadCompleted())
			{
				return;
			}
			BaseActorComponent component2 = ((EntityComponent)CreatureDataComponent).Entity.GetComponent<BaseActorComponent>();
			int pbDataId = CreatureDataComponent.GetPbDataId();
			LevelAiTaskSuccess levelAiTaskSuccess = new LevelAiTaskSuccess();
			levelAiTaskSuccess.Serialize(CharacterPlanComponent, CreatureDataComponent, Description);
			pawnChairController.Possess(((EntityComponent)CreatureDataComponent).Entity);
			Vector sitLocation = pawnChairController.GetSitLocation();
			Vector forwardDirection = pawnChairController.GetForwardDirection();
			Vector val = Vector.Create();
			Vector val2 = Vector.Create();
			forwardDirection.Multiply(100.0, val);
			sitLocation.Addition(val, val2);
			LevelAiTaskMoveTo levelAiTaskMoveTo = new LevelAiTaskMoveTo();
			levelAiTaskMoveTo.Serialize(CharacterPlanComponent, CreatureDataComponent, Description + " Move To Nearby Chair Location: " + ((object)val2).ToString());
			levelAiTaskMoveTo.Target = Vector.Create();
			levelAiTaskMoveTo.Target.DeepCopy(val2);
			levelAiTaskMoveTo.MoveState = (EMoveSpeed)1;
			levelAiTaskMoveTo.MoveSpeed = 100f;
			levelAiTaskSuccess.NextNodes.Add(levelAiTaskMoveTo);
			LevelAiTaskSetItemCollision levelAiTaskSetItemCollision = new LevelAiTaskSetItemCollision();
			levelAiTaskSetItemCollision.Serialize(CharacterPlanComponent, CreatureDataComponent, Description + " Ignore Actor Collision");
			levelAiTaskSetItemCollision.ItemEntity = ItemEntity;
			levelAiTaskSetItemCollision.IsIgnore = true;
			levelAiTaskMoveTo.NextNodes.Add(levelAiTaskSetItemCollision);
			Vector actorLocationProxy = component2.ActorLocationProxy;
			Vector val3 = Vector.Create(sitLocation.X, sitLocation.Y, actorLocationProxy.Z);
			LevelAiTaskMoveTo levelAiTaskMoveTo2 = new LevelAiTaskMoveTo();
			levelAiTaskMoveTo2.Serialize(CharacterPlanComponent, CreatureDataComponent, Description + " Move To Interact Location: " + ((object)val3).ToString());
			levelAiTaskMoveTo2.Target = Vector.Create();
			levelAiTaskMoveTo2.Target.DeepCopy(val3);
			levelAiTaskMoveTo2.MoveState = (EMoveSpeed)1;
			levelAiTaskMoveTo2.MoveSpeed = 70f;
			levelAiTaskSetItemCollision.NextNodes.Add(levelAiTaskMoveTo2);
			Vector val4 = Vector.Create();
			Vector val5 = Vector.Create();
			forwardDirection.Multiply(200.0, val5);
			val2.Addition(val5, val4);
			TurnAndPlayMontageParam turnAndPlayMontageParam = new TurnAndPlayMontageParam
			{
				EntityId = pbDataId,
				Pos = (IVector)(object)val4,
				MontageId = option.MontageId.MontageId,
				IsAbpMontage = option.MontageId.IsAbp,
				LoopDuration = option.Duration
			};
			LevelAiTaskTurnAndPlayMontage levelAiTaskTurnAndPlayMontage = new LevelAiTaskTurnAndPlayMontage();
			levelAiTaskTurnAndPlayMontage.Serialize(CharacterPlanComponent, CreatureDataComponent, Description + " Turn To Chair And Play Sit Down Montage", (ActionParams?)(object)turnAndPlayMontageParam);
			levelAiTaskMoveTo2.NextNodes.Add(levelAiTaskTurnAndPlayMontage);
			pawnChairController.UnPossess(((EntityComponent)CreatureDataComponent).Entity);
			LevelAiTaskMoveTo levelAiTaskMoveTo3 = new LevelAiTaskMoveTo();
			levelAiTaskMoveTo3.Serialize(CharacterPlanComponent, CreatureDataComponent, Description + " Move Back To Nearby Chair Location: " + ((object)val2).ToString());
			levelAiTaskMoveTo3.Target = Vector.Create();
			levelAiTaskMoveTo3.Target.DeepCopy(val2);
			levelAiTaskMoveTo3.MoveState = (EMoveSpeed)1;
			levelAiTaskMoveTo3.MoveSpeed = 70f;
			levelAiTaskTurnAndPlayMontage.NextNodes.Add(levelAiTaskMoveTo3);
			LevelAiTaskSetItemCollision levelAiTaskSetItemCollision2 = new LevelAiTaskSetItemCollision();
			levelAiTaskSetItemCollision2.Serialize(CharacterPlanComponent, CreatureDataComponent, Description + " Reset Actor Collision");
			levelAiTaskSetItemCollision2.ItemEntity = ItemEntity;
			levelAiTaskSetItemCollision2.IsIgnore = false;
			levelAiTaskMoveTo3.NextNodes.Add(levelAiTaskSetItemCollision2);
			if (NextNodes.Count > 0)
			{
				foreach (LevelAiStandaloneNode nextNode in NextNodes)
				{
					levelAiTaskSetItemCollision2.NextNodes.Add(nextNode);
				}
				NextNodes.Clear();
			}
			NextNodes.Add(levelAiTaskSuccess);
			IsInit = true;
			EntityHandle? itemEntity = ItemEntity;
			bool? flag;
			if (itemEntity == null)
			{
				flag = null;
			}
			else
			{
				WorldEntity? entity = itemEntity.Entity;
				flag = ((entity == null) ? ((bool?)null) : ((Entity)entity).GetComponent<SceneItemProceduralMaterialComponent>()?.HasCustomType(SceneItemProceduralMaterialComponent.ECustomPrimitiveDataSceneItemType.Chair));
			}
			bool? flag2 = flag;
			ChairNeedSetMorph = flag2 == true;
		}
	}

	protected override void TickTask(float deltaTime)
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		base.TickTask(deltaTime);
		if (ChairNeedSetMorph)
		{
			CharacterAnimationComponent component = ((EntityComponent)CreatureDataComponent).Entity.GetComponent<CharacterAnimationComponent>();
			float? num;
			if (component == null)
			{
				num = null;
			}
			else
			{
				UAnimInstance? animInstance = component.GetAnimInstance();
				num = ((animInstance != null) ? new float?(animInstance.GetCurveValue(CharacterNameDefines.Instance.SEAT_MORPH)) : ((float?)null));
			}
			float? num2 = num;
			float valueOrDefault = num2.GetValueOrDefault();
			AnimController.Instance.SetSeatMorph((Entity)(object)ItemEntity.Entity, ((ObjectBase)((EntityComponent)CreatureDataComponent).Entity).Id, valueOrDefault);
		}
	}

	protected override void OnTaskFinished(ELevelAiNodeResult result)
	{
		base.OnTaskFinished(result);
		if (ChairNeedSetMorph)
		{
			ChairNeedSetMorph = false;
			if (ItemEntity?.Entity != null)
			{
				AnimController.Instance.SetSeatMorph((Entity)(object)ItemEntity.Entity, ((ObjectBase)((EntityComponent)CreatureDataComponent).Entity).Id, 0.0);
			}
		}
	}
}
