using System;
using Aki.TDConfigMgr.Quest;
using CSharpScript.Game.Common.Event;

namespace CSharpScript.Game.Module.GeneralLogicTree.BehaviorNode.ChildQuestNode;

public class SpringManorGameplayCloseNode : ChildQuestNodeBase
{
	private Nullable GameplayType;

	private int LevelId;

	public SpringManorGameplayCloseNode(int nodeId)
		: base(nodeId)
	{
	}

	protected override bool OnCreate(IBtNode nodeConfig)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		IChildQuestBtNode val = (IChildQuestBtNode)(object)((nodeConfig is IChildQuestBtNode) ? nodeConfig : null);
		if (val == null)
		{
			return false;
		}
		if (!base.OnCreate(nodeConfig))
		{
			return false;
		}
		IQuestCondition condition = val.Condition;
		ICheckSpringFestivalGameplayCompleted val2 = (ICheckSpringFestivalGameplayCompleted)(object)((condition is ICheckSpringFestivalGameplayCompleted) ? condition : null);
		if (val2 == null)
		{
			return false;
		}
		GameplayType = val2.GameplayType.Type;
		ICheckSpringFestivalGameplayType gameplayType = val2.GameplayType;
		ICheckSpringFestivalMixDrinksCompleted val3 = (ICheckSpringFestivalMixDrinksCompleted)(object)((gameplayType is ICheckSpringFestivalMixDrinksCompleted) ? gameplayType : null);
		if (val3 == null)
		{
			ICheckSpringFestivalGuessJokerCompleted val4 = (ICheckSpringFestivalGuessJokerCompleted)(object)((gameplayType is ICheckSpringFestivalGuessJokerCompleted) ? gameplayType : null);
			if (val4 != null)
			{
				LevelId = val4.Id.GetValueOrDefault();
			}
			else
			{
				Log.Instance.Error((ELogModule)104, (ELogAuthor)64, $"缺少的类型{val2.GameplayType}", default(ReadOnlySpan<(string, object)>));
			}
		}
		else
		{
			LevelId = val3.Id.GetValueOrDefault();
		}
		return true;
	}

	protected override void OnStart(ENodeStatusUpdateReason reason)
	{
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
		EventSystem.Instance.Add<ESpringFestivalGameplayType, int>(EEventName.OnSpringManorGameplayFinish, OnGameplayFinish);
	}

	protected override void RemoveEventsOnChildQuestEnd()
	{
		EventSystem.Instance.Remove<ESpringFestivalGameplayType, int>(EEventName.OnSpringManorGameplayFinish, OnGameplayFinish);
		base.RemoveEventsOnChildQuestEnd();
	}

	private void OnGameplayFinish(ESpringFestivalGameplayType type, int levelId)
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
