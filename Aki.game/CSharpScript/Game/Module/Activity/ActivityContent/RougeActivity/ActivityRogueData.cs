using System;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;

namespace CSharpScript.Game.Module.Activity.ActivityContent.RougeActivity;

public class ActivityRogueData : ActivityBaseData
{
	private bool FunctionBtnRedDotInternal;

	private RogueSeasonData? SeasonDataInternal;

	public bool FunctionBtnRedDot
	{
		get
		{
			return FunctionBtnRedDotInternal;
		}
		set
		{
			FunctionBtnRedDotInternal = value;
			EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, Id);
		}
	}

	public RogueSeasonData? SeasonData => SeasonDataInternal;

	public override bool RedPointShowState
	{
		get
		{
			if (GetRogueActivityState() == ERogueActivityState.Close)
			{
				return false;
			}
			if (GetIfFirstOpen())
			{
				return true;
			}
			if (!IsUnLock())
			{
				return false;
			}
			if (GetExDataRedPointShowState())
			{
				return true;
			}
			return false;
		}
	}

	protected override void PhraseEx(ActivityData data)
	{
		RoguelikeActivityData roguelikeActivityData = data.RoguelikeActivityData;
		if (roguelikeActivityData == null)
		{
			Log.Instance.Error((ELogModule)220, (ELogAuthor)59, "ActivityRougeData无肉鸽额外数据", default(ReadOnlySpan<(string, object)>));
			return;
		}
		SeasonDataInternal = roguelikeActivityData.RogueSeasonData;
		RoguelikeModel instance = RoguelikeModel.Instance;
		RogueSeasonData rogueSeasonData = roguelikeActivityData.RogueSeasonData;
		instance.TempCountdown = ((rogueSeasonData != null) ? new long?(rogueSeasonData.EndTime) : ((long?)null));
		FunctionBtnRedDotInternal = GetIfFirstOpen();
	}

	public override bool NeedSelfControlFirstRedPoint()
	{
		return false;
	}

	public Nullable GetExtraConfig()
	{
		return ActivityRogueConfig.Instance?.GetActivityUniversalConfig(Id);
	}

	public override bool GetExDataRedPointShowState()
	{
		if (!GetPreGuideQuestFinishState())
		{
			return false;
		}
		if (!FunctionBtnRedDotInternal && !RoguelikeModel.Instance.GetRoguelikeAchievementRedDot() && !RoguelikeModel.Instance.CheckHasCanUnlockSkill())
		{
			return RoguelikeModel.Instance.CheckRoguelikeShopRedDot();
		}
		return true;
	}

	public ERogueActivityState GetRogueActivityState()
	{
		if (CheckIfInOpenTime())
		{
			return ERogueActivityState.Open;
		}
		return ERogueActivityState.Close;
	}

	public void OnQuestStateChange(int questId, QuestState state)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Invalid comparison between Unknown and I4
		Activity value = LocalConfig.Value;
		if (Array.IndexOf(value.PreShowGuideQuest(), questId) >= 0 && (int)state == 3)
		{
			EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, Id);
		}
	}
}
