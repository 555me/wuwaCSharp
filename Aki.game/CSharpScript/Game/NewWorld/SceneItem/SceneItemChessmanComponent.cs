using System;
using Aki.TDConfigMgr.Component;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.LevelGamePlay;
using CSharpScript.Game.NewWorld.Common.Component;
using CSharpScript.Game.NewWorld.SceneItem.Common.Component;
using CSharpScript.Game.NewWorld.SceneItem.Jigsaw;
using UnrealEngine;

namespace CSharpScript.Game.NewWorld.SceneItem;

public class SceneItemChessmanComponent : EntityComponent
{
	private const int CHESSMAN_SETLOCATION_PERFORMANCE_TIME = 1000;

	private SceneItemJigsawItemComponent? ItemComponent;

	private SceneItemMoveComponent? MoveComponent;

	private SceneItemActorComponent? ActorComponent;

	private LevelTagComponent? TagComponent;

	private ChessmanComponent? Config;

	private Action? SceneInteractionLoadCompletedCallback;

	private Action<AActor, SceneItemJigsawItemComponent, JigsawIndex>? OnPieceMoveEnd;

	private JigsawIndex? TargetJigsawIndex;

	private Vector? TargetLocation;

	private TimerHandle? SetLocationPerformanceTimerHandle;

	private Action<AActor>? RefreshPickBoundsEvent;

	public override bool NeedStartInternal => true;

	public override bool NeedEndInternal => true;

	protected override bool OnInitData(IEntityArgs? args = null)
	{
		object? param = args.GetP1<CreateEntityData>().GetParam<SceneItemChessmanComponent>();
		ChessmanComponent config = (ChessmanComponent)((param is ChessmanComponent) ? param : null);
		Config = config;
		return true;
	}

	protected override bool OnStart()
	{
		ItemComponent = ((EntityComponent)this).Entity.GetComponent<SceneItemJigsawItemComponent>();
		MoveComponent = ((EntityComponent)this).Entity.GetComponent<SceneItemMoveComponent>();
		ActorComponent = ((EntityComponent)this).Entity.GetComponent<SceneItemActorComponent>();
		TagComponent = ((EntityComponent)this).Entity.GetComponent<LevelTagComponent>();
		MoveComponent?.AddStopMoveCallback(OnTicTacToePieceMoveEnd);
		EventSystem.Instance.AddWithTarget(((EntityComponent)this).Entity, EEventName.OnSceneInteractionShowCompleted, OnSceneInteractionLoadCompleted);
		return true;
	}

	protected override bool OnEnd()
	{
		EventSystem.Instance.RemoveWithTarget(((EntityComponent)this).Entity, EEventName.OnSceneInteractionShowCompleted, OnSceneInteractionLoadCompleted);
		MoveComponent?.RemoveStopMoveCallback(OnTicTacToePieceMoveEnd);
		return true;
	}

	public bool RegisterOnSceneInteractionLoadCompleted(Action callback)
	{
		SceneItemActorComponent? actorComponent = ActorComponent;
		if (actorComponent != null && actorComponent.GetIsSceneInteractionLoadCompleted())
		{
			return false;
		}
		SceneInteractionLoadCompletedCallback = callback;
		return true;
	}

	private void OnSceneInteractionLoadCompleted()
	{
		if (SceneInteractionLoadCompletedCallback != null)
		{
			SceneInteractionLoadCompletedCallback();
		}
	}

	private void OnPieceMoveStart()
	{
		TagComponent?.AddTag(GameplayTagDefine.EGameplayTagId["关卡.Common.表现.棋子.移动中"]);
		ChessmanComponent? config = Config;
		if (((config != null) ? config.StartMovingActions : null) != null)
		{
			EntityContext context = EntityContext.Create(((ObjectBase)((EntityComponent)this).Entity).Id);
			LevelGeneralController.Instance.ExecuteActionsNew(Config.StartMovingActions, context);
		}
	}

	private void OnTicTacToePieceMoveEnd()
	{
		if (OnPieceMoveEnd != null)
		{
			AActor val = ActorComponent?.GetInteractionMainActor();
			if (val != null)
			{
				OnPieceMoveEnd(val, ItemComponent, TargetJigsawIndex);
				TargetJigsawIndex = null;
			}
			OnPieceMoveEnd = null;
		}
		ChessmanComponent? config = Config;
		if (((config != null) ? config.EndMovingActions : null) != null)
		{
			EntityContext context = EntityContext.Create(((ObjectBase)((EntityComponent)this).Entity).Id);
			LevelGeneralController.Instance.ExecuteActionsNew(Config.EndMovingActions, context);
		}
		TagComponent?.RemoveTag(GameplayTagDefine.EGameplayTagId["关卡.Common.表现.棋子.移动中"]);
	}

	public void OnTicTacToePieceMove(JigsawIndex target, Action<AActor, SceneItemJigsawItemComponent, JigsawIndex> onPieceMoveEnd, Vector? movePoint0 = null, Vector? movePoint1 = null, Vector? movePoint2 = null)
	{
		Vector val = ItemComponent?.PutDownBase?.GetBlockLocationByIndex(target);
		if (val != null)
		{
			OnPieceMoveStart();
			if (movePoint0 == null || movePoint1 == null || movePoint2 == null)
			{
				MoveComponent?.AddMoveTarget(new SceneItemMoveComponent.MoveTarget((IVector)(object)val, 1f));
			}
			else
			{
				MoveComponent?.AddMoveTarget(new SceneItemMoveComponent.MoveTarget((IVector)(object)movePoint0, 0.25f));
				MoveComponent?.AddMoveTarget(new SceneItemMoveComponent.MoveTarget((IVector)(object)movePoint1, 0.25f));
				MoveComponent?.AddMoveTarget(new SceneItemMoveComponent.MoveTarget((IVector)(object)movePoint2, 0.25f));
				MoveComponent?.AddMoveTarget(new SceneItemMoveComponent.MoveTarget((IVector)(object)val, 0.25f));
			}
			OnPieceMoveEnd = onPieceMoveEnd;
			TargetJigsawIndex = new JigsawIndex(target.Row, target.Col);
		}
	}

	public void SetTicTacToePieceLocation(JigsawIndex target, Action<AActor>? refreshPickBoundsEvent)
	{
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Expected Obj, but got Unknown
		Vector val = ItemComponent?.PutDownBase?.GetBlockLocationByIndex(target);
		if (val != null)
		{
			MoveComponent?.StopMove();
			MoveComponent?.AddStopMoveCallback(OnTicTacToePieceMoveEnd);
			TagComponent?.RemoveTag(GameplayTagDefine.EGameplayTagId["关卡.Common.表现.棋子.出现"]);
			TagComponent?.AddTag(GameplayTagDefine.EGameplayTagId["关卡.Common.表现.棋子.消失"]);
			TargetLocation = val;
			RefreshPickBoundsEvent = refreshPickBoundsEvent;
			if (SetLocationPerformanceTimerHandle == null)
			{
				SetLocationPerformanceTimerHandle = TimerSystem.Instance.Delay((TTimerAction)ChessmanSetLocationPerformance, 1000f, (Stat)null, (string)null, true, 1f);
			}
		}
	}

	private void ChessmanSetLocationPerformance(float _)
	{
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Expected Obj, but got Unknown
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		TagComponent?.RemoveTag(GameplayTagDefine.EGameplayTagId["关卡.Common.表现.棋子.消失"]);
		TagComponent?.AddTag(GameplayTagDefine.EGameplayTagId["关卡.Common.表现.棋子.出现"]);
		TimerSystem.Instance.Delay((TTimerAction)((float num) =>
		{
			TagComponent?.RemoveTag(GameplayTagDefine.EGameplayTagId["关卡.Common.表现.棋子.出现"]);
		}), 1000f, (Stat)null, (string)null, true, 1f);
		ActorComponent?.SetActorLocation(TargetLocation.ToUeVector(false));
		AActor val = ActorComponent?.GetInteractionMainActor();
		if (val != null && RefreshPickBoundsEvent != null)
		{
			RefreshPickBoundsEvent(val);
		}
		SetLocationPerformanceTimerHandle = null;
		TargetLocation = null;
		RefreshPickBoundsEvent = null;
	}

	public void OnTicTacToePieceMovingChange(bool moving)
	{
		if (moving)
		{
			TagComponent?.RemoveTag(GameplayTagDefine.EGameplayTagId["关卡.Common.表现.棋子.可操控"]);
			TagComponent?.RemoveTag(GameplayTagDefine.EGameplayTagId["关卡.Common.表现.棋子.被选中"]);
		}
		else
		{
			TagComponent?.AddTag(GameplayTagDefine.EGameplayTagId["关卡.Common.表现.棋子.可操控"]);
		}
	}

	public void OnTicTacToePieceSelect(bool select, bool controller)
	{
		if (select)
		{
			TagComponent?.AddTag(GameplayTagDefine.EGameplayTagId["关卡.Common.表现.棋子.被选中"]);
		}
		else
		{
			TagComponent?.RemoveTag(GameplayTagDefine.EGameplayTagId["关卡.Common.表现.棋子.被选中"]);
		}
		if (controller)
		{
			TagComponent?.AddTag(GameplayTagDefine.EGameplayTagId["关卡.Common.表现.棋子.可操控"]);
		}
		else
		{
			TagComponent?.RemoveTag(GameplayTagDefine.EGameplayTagId["关卡.Common.表现.棋子.可操控"]);
		}
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		SceneItemChessmanComponent sceneItemChessmanComponent = (SceneItemChessmanComponent)(object)componentTemplate;
		if (sceneItemChessmanComponent.ItemComponent == null)
		{
			ItemComponent = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ItemComponent), "ItemComponent"))
		{
			return false;
		}
		if (sceneItemChessmanComponent.MoveComponent == null)
		{
			MoveComponent = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)MoveComponent), "MoveComponent"))
		{
			return false;
		}
		if (sceneItemChessmanComponent.ActorComponent == null)
		{
			ActorComponent = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ActorComponent), "ActorComponent"))
		{
			return false;
		}
		if (sceneItemChessmanComponent.TagComponent == null)
		{
			TagComponent = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TagComponent), "TagComponent"))
		{
			return false;
		}
		if (sceneItemChessmanComponent.Config == null)
		{
			Config = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)Config), "Config"))
		{
			return false;
		}
		if (sceneItemChessmanComponent.SceneInteractionLoadCompletedCallback == null)
		{
			SceneInteractionLoadCompletedCallback = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)SceneInteractionLoadCompletedCallback), "SceneInteractionLoadCompletedCallback"))
		{
			return false;
		}
		if (sceneItemChessmanComponent.OnPieceMoveEnd == null)
		{
			OnPieceMoveEnd = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)OnPieceMoveEnd), "OnPieceMoveEnd"))
		{
			return false;
		}
		if (sceneItemChessmanComponent.TargetJigsawIndex == null)
		{
			TargetJigsawIndex = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TargetJigsawIndex), "TargetJigsawIndex"))
		{
			return false;
		}
		if (sceneItemChessmanComponent.TargetLocation == null)
		{
			TargetLocation = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TargetLocation), "TargetLocation"))
		{
			return false;
		}
		if (sceneItemChessmanComponent.SetLocationPerformanceTimerHandle == null)
		{
			SetLocationPerformanceTimerHandle = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)SetLocationPerformanceTimerHandle), "SetLocationPerformanceTimerHandle"))
		{
			return false;
		}
		if (sceneItemChessmanComponent.RefreshPickBoundsEvent == null)
		{
			RefreshPickBoundsEvent = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)RefreshPickBoundsEvent), "RefreshPickBoundsEvent"))
		{
			return false;
		}
		return true;
	}
}
