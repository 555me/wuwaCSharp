using System;
using Aki.TDConfigMgr.Quest;
using CSharpScript.Game.Common.Event;

namespace CSharpScript.Game.Module.GeneralLogicTree.BehaviorNode.ChildQuestNode;

public class FinishArcadeGameplayNode : ChildQuestNodeBase
{
	private Nullable GameplayType;

	private int LevelId;

	public FinishArcadeGameplayNode(int nodeId)
		: base(nodeId)
	{
	}

	protected override bool OnCreate(IBtNode nodeConfig)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		if (!base.OnCreate(nodeConfig))
		{
			return false;
		}
		IChildQuestBtNode val = (IChildQuestBtNode)(object)((nodeConfig is IChildQuestBtNode) ? nodeConfig : null);
		if (val == null)
		{
			return false;
		}
		IQuestCondition condition = val.Condition;
		IFinishArcadeGameplay val2 = (IFinishArcadeGameplay)(object)((condition is IFinishArcadeGameplay) ? condition : null);
		if (val2 == null)
		{
			return false;
		}
		GameplayType = val2.ArcadeGameplay.Type;
		IArcadeGameplayBase arcadeGameplay = val2.ArcadeGameplay;
		IArcadeGameplayDropCatch val3 = (IArcadeGameplayDropCatch)(object)((arcadeGameplay is IArcadeGameplayDropCatch) ? arcadeGameplay : null);
		int levelId;
		if (val3 == null)
		{
			IArcadeGameplayTetrisBoardGame val4 = (IArcadeGameplayTetrisBoardGame)(object)((arcadeGameplay is IArcadeGameplayTetrisBoardGame) ? arcadeGameplay : null);
			levelId = ((val4 != null) ? val4.LevelId : 0);
		}
		else
		{
			levelId = val3.LevelId;
		}
		LevelId = levelId;
		return true;
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		GameplayType = null;
		LevelId = 0;
	}

	protected override void AddEventsOnChildQuestStart()
	{
		base.AddEventsOnChildQuestStart();
		EventSystem.Instance.Add<EArcadeGameplayType, int>(EEventName.OnArcadeGameplayFinish, OnGameplayFinish);
	}

	protected override void RemoveEventsOnChildQuestEnd()
	{
		EventSystem.Instance.Remove<EArcadeGameplayType, int>(EEventName.OnArcadeGameplayFinish, OnGameplayFinish);
		base.RemoveEventsOnChildQuestEnd();
	}

	private void OnGameplayFinish(EArcadeGameplayType type, int levelId)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		if (GameplayType.HasValue && GameplayType == (Nullable)type && (LevelId == 0 || levelId == LevelId))
		{
			SubmitNode();
		}
	}

	protected override void OnAfterSubmit(bool submitSuccess)
	{
		base.OnAfterSubmit(submitSuccess);
		if (submitSuccess)
		{
			GameplayType = null;
			LevelId = 0;
		}
	}
}
