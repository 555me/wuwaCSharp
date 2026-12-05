using System;
using Aki.Config;
using Aki.Protocol;

public class ActivityRoleGiveData : ActivityBaseData
{
	public bool IsGetReward;

	protected override void PhraseEx(ActivityData data)
	{
		TraceMoonPhaseData traceMoonPhaseData = data.TraceMoonPhaseData;
		ActivityRoleGiveController.Instance.CurrentActivityId = data.Id;
		if (traceMoonPhaseData == null)
		{
			Log.Instance.Error((ELogModule)233, (ELogAuthor)35, "ActivityRoleGiveData无数据", default(ReadOnlySpan<(string, object)>));
			return;
		}
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("IsGetReward:", traceMoonPhaseData.Reward);
		buffer[1] = ("ActivityId:", data.Id);
		instance.Info((ELogModule)233, (ELogAuthor)35, "ActivityRoleGiveData Refresh:", (ReadOnlySpan<(string, object)>)buffer);
		IsGetReward = traceMoonPhaseData.Reward;
	}

	public Nullable GetExtraConfig()
	{
		return ConfigTrackMoonPhaseActivityById.GetConfig(ActivityRoleGiveController.Instance.CurrentActivityId, true);
	}

	public override bool GetExDataRedPointShowState()
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		Nullable extraConfig = GetExtraConfig();
		int? num = MoonChasingModel.Instance?.GetPopularityValue();
		if (!num.HasValue)
		{
			return false;
		}
		if (!extraConfig.HasValue)
		{
			return false;
		}
		if (!IsGetReward)
		{
			int value = num.Value;
			TrackMoonPhaseActivity value2 = extraConfig.Value;
			return value >= value2.PopularityNeed;
		}
		return false;
	}
}
