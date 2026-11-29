using System;
using Aki.Config;
using CSharpScript.Game.Module.SkipInterface;

public class PhantomInteractDetailViewModel
{
	public int MonsterId { get; set; }

	public string? IconPath { get; set; }

	public string? Name { get; set; }

	public bool IsSpecial { get; set; }

	public bool IsInArea { get; set; }

	public bool IsUnlocked { get; set; }

	public string? SkillPicturePath { get; set; }

	public string? SkillName { get; set; }

	public string? SkillDescription { get; set; }

	public IGetWayItemData? GetWayItemData { get; set; }

	public bool NeedGetWay
	{
		get
		{
			if (IsSpecial)
			{
				return !IsUnlocked;
			}
			return false;
		}
	}

	private int GetWayConfigId { get; set; }

	public void RefreshData(IPhantomInteractGridViewModel? gridViewModel)
	{
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		if (gridViewModel == null)
		{
			return;
		}
		MonsterId = gridViewModel.MonsterId;
		Nullable calabashDevelopRewardByMonsterId = CalabashConfig.Instance.GetCalabashDevelopRewardByMonsterId(MonsterId);
		if (!calabashDevelopRewardByMonsterId.HasValue)
		{
			return;
		}
		Name = gridViewModel.Name;
		IconPath = gridViewModel.IconPath;
		IsSpecial = gridViewModel.IsSpecial;
		IsInArea = gridViewModel.IsInArea;
		IsUnlocked = gridViewModel.IsUnlocked;
		CalabashDevelopReward value = calabashDevelopRewardByMonsterId.Value;
		SkillPicturePath = value.SpecialSkillPicturePath;
		value = calabashDevelopRewardByMonsterId.Value;
		SkillName = value.SpecialSkillName;
		value = calabashDevelopRewardByMonsterId.Value;
		SkillDescription = value.SpecialSkillDescription;
		if (!NeedGetWay || GetWayConfigId == gridViewModel.GetWayConfigId)
		{
			return;
		}
		GetWayItemData = null;
		GetWayConfigId = gridViewModel.GetWayConfigId;
		if (GetWayConfigId <= 0)
		{
			return;
		}
		Nullable getWayConfig = GetWayConfig.Instance.GetConfigById(GetWayConfigId);
		if (getWayConfig.HasValue)
		{
			AccessPath value2 = getWayConfig.Value;
			GetWayItemData = new GetWayItemData(value2.Id, EGetWayItemType.CanJump, "PhantomDisplay_AccessTips", 0, () =>
			{
				//IL_0006: Unknown result type (might be due to invalid IL or missing references)
				//IL_000b: Unknown result type (might be due to invalid IL or missing references)
				AccessPath value3 = getWayConfig.Value;
				SkipTaskManager.RunByConfigId(value3.Id);
			});
		}
	}
}
