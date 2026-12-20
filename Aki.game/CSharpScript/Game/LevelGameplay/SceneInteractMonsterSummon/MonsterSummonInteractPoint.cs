using System;
using System.Collections.Generic;
using Aki.Game.LevelGamePlay.SceneInteract.Point;
using Aki.Game.LevelGamePlay.SceneInteract.SearchStrategy;
using Aki.Game.LevelGamePlay.SceneInteractExplore;
using Aki.TDConfigMgr.Action;
using Aki.TDConfigMgr.Component;
using CSharpScript.Game.NewWorld.Character.Custom.Components;

namespace CSharpScript.Game.LevelGamePlay.SceneInteractMonsterSummon;

public class MonsterSummonInteractPoint : ExploreInteractPoint, IScenePointInteractState
{
	private enum EInteractState
	{
		Locked,
		Unlocked,
		CanInteract,
		Interacting
	}

	private float Range;

	private EInteractState InteractState;

	public MonsterSummonInteractPoint(ExploreInteractPointContext context)
		: base(context)
	{
	}

	public override ESceneInteractSearchStrategyType? GetPointStrategyType()
	{
		return ESceneInteractSearchStrategyType.CombatGameplayInteractPoint;
	}

	protected override bool AllowMechaWithoutGround()
	{
		return true;
	}

	protected override bool AllowInteractUnderwater()
	{
		return true;
	}

	protected override void OnInit()
	{
		IExploreSkillInteractType option = Context.Config.Option;
		IMonsterSummonInteractPoint val = (IMonsterSummonInteractPoint)(object)((option is IMonsterSummonInteractPoint) ? option : null);
		Range = ((val != null) ? val.Range : 0f);
	}

	protected override bool ShouldCheckInRange()
	{
		WorldEntity? entity = GetEntityHandle().Entity;
		if (((entity != null) ? ((Entity)entity).GetComponent<RangeComponent>() : null) == null)
		{
			return false;
		}
		return true;
	}

	protected override bool OnCheckPointCondition(IEntitySceneInteractPointConditionParam conditionParam)
	{
		if (IsInActive())
		{
			return IsInInteractDistance(conditionParam.PlayerLocation);
		}
		return false;
	}

	private bool IsInActive()
	{
		WorldEntity entity = GetEntityHandle().Entity;
		if (entity != null && ((ObjectBase)entity).Valid)
		{
			return ((Entity)entity).Active;
		}
		return false;
	}

	private bool IsInInteractDistance(Vector playerLocation)
	{
		if (Range <= 0f)
		{
			return false;
		}
		Vector location = GetLocation();
		if (location == null)
		{
			return false;
		}
		return Vector.DistSquared(playerLocation, location) <= (double)(Range * Range);
	}

	public List<ActionInfo>? GetActions()
	{
		IExploreSkillInteractType option = Context.Config.Option;
		return ((IMonsterSummonInteractPoint)((option is IMonsterSummonInteractPoint) ? option : null)).Actions;
	}

	public void SetInteractState(ScenePointInteractStateContext context)
	{
		if (context.IsInteracting)
		{
			InteractState = EInteractState.Interacting;
			return;
		}
		if (!context.IsContextValid || !Context.CheckContextAndCheckExploreSkillInteractEntityCondition() || !IsInActive())
		{
			InteractState = EInteractState.Locked;
			return;
		}
		if (!IsInInteractDistance(context.PlayerLocation) || GetLockWeight(context.PlayerLocation) <= -3.402823466E+38)
		{
			InteractState = EInteractState.Unlocked;
			return;
		}
		if (context.IsBestInteractPoint)
		{
			InteractState = EInteractState.CanInteract;
			return;
		}
		Func<ISceneInteractPoint, bool>? checkBlocked = context.CheckBlocked;
		InteractState = ((checkBlocked == null || !checkBlocked(this)) ? EInteractState.Unlocked : EInteractState.Locked);
	}

	public int GetInteractStateTag()
	{
		return InteractState switch
		{
			EInteractState.Locked => GameplayTagDefine.EGameplayTagId["关卡.Common.表现.伴生物交互.锁定"], 
			EInteractState.Unlocked => GameplayTagDefine.EGameplayTagId["关卡.Common.表现.伴生物交互.解锁"], 
			EInteractState.CanInteract => GameplayTagDefine.EGameplayTagId["关卡.Common.表现.伴生物交互.可交互"], 
			EInteractState.Interacting => GameplayTagDefine.EGameplayTagId["关卡.Common.表现.伴生物交互.交互中"], 
			_ => GameplayTagDefine.EGameplayTagId["关卡.Common.表现.伴生物交互.锁定"], 
		};
	}
}
