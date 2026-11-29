using System;
using Aki.Config;
using Aki.Protocol;

public class ActivityRoleGuideData : ActivityBaseData
{
	public int RoleId;

	public int RoleQuestId;

	public int RoleTrialId;

	public int ShowQuestId;

	public Nullable RoleGuideConfig { get; set; }

	protected override void PhraseEx(ActivityData data)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		RoleGuideConfig = ActivityRoleGuideConfig.Instance.GetRoleTrialActivityConfig(Id);
		if (RoleGuideConfig.HasValue)
		{
			RoleGuideActivity value = RoleGuideConfig.Value;
			RoleId = value.RoleId;
			value = RoleGuideConfig.Value;
			RoleQuestId = value.RoleQuestId;
			value = RoleGuideConfig.Value;
			RoleTrialId = value.RoleTrialId;
			value = RoleGuideConfig.Value;
			ShowQuestId = value.ShowQuestId;
		}
	}

	public string GetRoleResourcePath()
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		RoleGuideActivity value = RoleGuideConfig.Value;
		string roleUi = value.RoleUi;
		return UiResourceConfig.Instance.GetResourcePath(roleUi) ?? "";
	}

	public override bool NeedSelfControlFirstRedPoint()
	{
		return false;
	}

	public override bool GetExDataRedPointShowState()
	{
		return false;
	}
}
