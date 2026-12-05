using System.Collections.Generic;
using CSharpScript.Game.Module.BattleUi;

namespace CSharpScript.Game.Module.SkillButtonUi;

public class SkillButtonFormationData
{
	private const int FOLLOWER_ID = 658700001;

	private readonly Dictionary<ESkillButtonType, SkillButtonTypeFormationData> SkillButtonTypeDataMap = new Dictionary<ESkillButtonType, SkillButtonTypeFormationData>();

	private bool IsFollowerAiming;

	private string? FollowerAimIconPath;

	public void Init()
	{
	}

	public void Clear()
	{
		foreach (SkillButtonTypeFormationData value in SkillButtonTypeDataMap.Values)
		{
			value.Clear();
		}
	}

	public SkillButtonTypeFormationData GetSkillButtonTypeFormationData(ESkillButtonType skillButtonType)
	{
		if (!SkillButtonTypeDataMap.TryGetValue(skillButtonType, out SkillButtonTypeFormationData value))
		{
			value = new SkillButtonTypeFormationData();
			SkillButtonTypeDataMap[skillButtonType] = value;
		}
		return value;
	}

	public void RefreshOnFollowerAimStateChange(bool isAiming)
	{
		if (isAiming == IsFollowerAiming)
		{
			return;
		}
		IsFollowerAiming = isAiming;
		if (!isAiming)
		{
			SetSkillIconPath(ESkillButtonType.幻象1, null);
		}
		else
		{
			EntityHandle? entityHandle = BattleUiModel.Instance?.FormationData?.GetFollowerEntityHandle();
			if (entityHandle != null && entityHandle.PbDataId == 658700001)
			{
				if (string.IsNullOrEmpty(FollowerAimIconPath))
				{
					FollowerAimIconPath = GetIconPathByName("SP_IconT35");
				}
				SetSkillIconPath(ESkillButtonType.幻象1, FollowerAimIconPath, 210020);
			}
			else
			{
				SetSkillIconPath(ESkillButtonType.幻象1, null);
			}
		}
		SkillButtonUiModel.Instance?.GetCurSkillButtonFollowerEntityData()?.SetEnable(isAiming);
	}

	private void SetSkillIconPath(ESkillButtonType skillButtonType, string? path, int skillId = 0)
	{
		SkillButtonTypeFormationData skillButtonTypeFormationData = GetSkillButtonTypeFormationData(skillButtonType);
		if (!(skillButtonTypeFormationData.SkillIconPath == path) || skillButtonTypeFormationData.EnableSkillId != skillId)
		{
			skillButtonTypeFormationData.SkillIconPath = path;
			skillButtonTypeFormationData.EnableSkillId = skillId;
			(SkillButtonUiModel.Instance?.GetCurSkillButtonEntityData())?.RefreshSkillTexturePath(skillButtonType);
		}
	}

	private string GetIconPathByName(string iconName)
	{
		return UiResourceConfig.Instance.GetResourcePath(iconName);
	}
}
