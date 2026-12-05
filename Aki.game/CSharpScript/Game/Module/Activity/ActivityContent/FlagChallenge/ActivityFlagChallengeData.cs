using System;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.FlagChallenge;

namespace CSharpScript.Game.Module.Activity.ActivityContent.FlagChallenge;

public class ActivityFlagChallengeData : ActivityBaseData
{
	protected override void PhraseEx(ActivityData data)
	{
		FlagChallengeActivityInfo flagChallengeActivityInfo = data.FlagChallengeActivityInfo;
		if (flagChallengeActivityInfo != null)
		{
			int id = data.Id;
			FlagChallengeModel.Instance.ParseActivityData(id, flagChallengeActivityInfo);
			EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, id);
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("id", data.Id);
			buffer[1] = ("data", flagChallengeActivityInfo);
			instance.Info((ELogModule)330, (ELogAuthor)98, "Activity Data PhraseEx", (ReadOnlySpan<(string, object)>)buffer);
		}
	}

	public override bool GetExDataRedPointShowState()
	{
		return FlagChallengeModel.Instance.CheckActivityTabRedoDotState(Id);
	}

	protected override bool GetExDataFinishShowState()
	{
		if (!IsUnLock())
		{
			return false;
		}
		FlagChallengeData flagChallengeData = FlagChallengeModel.Instance.GetFlagChallengeData(Id);
		if (flagChallengeData.IsAllTaskReceived())
		{
			return flagChallengeData.IsAllLevelPass();
		}
		return false;
	}
}
