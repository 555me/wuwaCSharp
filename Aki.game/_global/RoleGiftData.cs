using System;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Inventory;

public class RoleGiftData : ActivityBaseData
{
	private bool RewardHadGet;

	private bool ConfigInitialized;

	private int DropIdInternal;

	private int RoleIdInternal;

	private int RoleTrialIdInternal;

	private int RoleGiftConfigIdInternal;

	protected override void OnInit(ActivityData data)
	{
		InitConfig();
	}

	private void InitConfig()
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		if (!ConfigInitialized)
		{
			ConfigInitialized = true;
			Nullable config = ConfigRoleGiftConfigByActivityId.GetConfig(Id, true);
			int? num;
			if (!config.HasValue)
			{
				num = null;
			}
			else
			{
				RoleGiftConfig valueOrDefault = config.GetValueOrDefault();
				num = valueOrDefault.DropId;
			}
			(string, object) reference = ("roleGiftConfig", num);
			RoleGiftUtil.Debug("InitConfig", new ReadOnlySpan<(string, object)>(in reference));
			if (config.HasValue)
			{
				RoleGiftConfig value = config.Value;
				DropIdInternal = value.DropId;
				ResolveRoleIdFromDrop(DropIdInternal);
				RoleGiftConfigIdInternal = value.Id;
			}
		}
	}

	private void ResolveRoleIdFromDrop(int dropId)
	{
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		RoleIdInternal = 0;
		RoleTrialIdInternal = 0;
		if (dropId == 0)
		{
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("reason", "empty_dropId");
			buffer[1] = ("dropId", dropId);
			RoleGiftUtil.Debug("ResolveRoleIdFromDrop", buffer);
			return;
		}
		Nullable config = ConfigDropPackageById.GetConfig(dropId, true);
		if (!config.HasValue)
		{
			_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
			buffer2[0] = ("reason", "no_drop_or_preview");
			buffer2[1] = ("dropId", dropId);
			RoleGiftUtil.Debug("ResolveRoleIdFromDrop", buffer2);
			return;
		}
		DropPackage value = config.Value;
		int dropPreviewLength = value.DropPreviewLength;
		if (dropPreviewLength <= 0)
		{
			_003C_003Ey__InlineArray2<(string, object)> buffer3 = default;
			buffer3[0] = ("reason", "no_drop_or_preview");
			buffer3[1] = ("dropId", dropId);
			RoleGiftUtil.Debug("ResolveRoleIdFromDrop", buffer3);
			return;
		}
		for (int i = 0; i < dropPreviewLength; i++)
		{
			Nullable val = value.DropPreview(i);
			if (val.HasValue)
			{
				DicIntInt value2 = val.Value;
				int key = value2.Key;
				if (InventoryConfig.Instance.GetItemDataTypeByConfigId(key) == InventoryDefine.EItemDataType.RoleItem)
				{
					RoleIdInternal = key;
					RoleTrialIdInternal = RoleIdToTrialId(key);
					_003C_003Ey__InlineArray4<(string, object)> buffer4 = default;
					buffer4[0] = ("reason", "resolved");
					buffer4[1] = ("dropId", dropId);
					buffer4[2] = ("roleId", RoleIdInternal);
					buffer4[3] = ("roleTrialId", RoleTrialIdInternal);
					RoleGiftUtil.Debug("ResolveRoleIdFromDrop", buffer4);
					return;
				}
			}
		}
		_003C_003Ey__InlineArray2<(string, object)> buffer5 = default;
		buffer5[0] = ("reason", "no_role_in_preview");
		buffer5[1] = ("dropId", dropId);
		RoleGiftUtil.Debug("ResolveRoleIdFromDrop", buffer5);
	}

	private static int RoleIdToTrialId(int roleId)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		Nullable gachaTextureInfo = GachaConfig.Instance.GetGachaTextureInfo(roleId);
		if (!gachaTextureInfo.HasValue)
		{
			return 0;
		}
		GachaTextureInfo valueOrDefault = gachaTextureInfo.GetValueOrDefault();
		return valueOrDefault.TrialId;
	}

	public int GetDropId()
	{
		return DropIdInternal;
	}

	public int GetRoleId()
	{
		return RoleIdInternal;
	}

	public int GetRoleTrialId()
	{
		return RoleTrialIdInternal;
	}

	public int GetRoleGiftConfigId()
	{
		return RoleGiftConfigIdInternal;
	}

	public void SetHadGetReward(bool hadGet)
	{
		RewardHadGet = hadGet;
	}

	protected override void PhraseEx(ActivityData data)
	{
		RoleGiftActivityData roleGiftActivityData = data.RoleGiftActivityData;
		if (roleGiftActivityData != null)
		{
			InitConfig();
			RewardHadGet = roleGiftActivityData.RewardHadGet;
			EventSystem.Instance.Emit(EEventName.ActivityViewRefreshCurrent, Id);
			EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, Id);
		}
	}

	public bool GetRewardHadGet()
	{
		return RewardHadGet;
	}

	public bool CanReceiveReward()
	{
		bool flag = IsUnLock();
		bool flag2 = flag && !RewardHadGet;
		_003C_003Ey__InlineArray4<(string, object)> buffer = default;
		buffer[0] = ("activityId", Id);
		buffer[1] = ("isUnLock", flag);
		buffer[2] = ("rewardHadGet", RewardHadGet);
		buffer[3] = ("canReceive", flag2);
		RoleGiftUtil.Debug("CanReceiveReward", buffer);
		return flag2;
	}

	public bool NeedSplash()
	{
		return CanReceiveReward();
	}

	public override bool GetExDataRedPointShowState()
	{
		if (!RewardHadGet)
		{
			return IsUnLock();
		}
		return false;
	}

	protected override bool GetExDataFinishShowState()
	{
		return RewardHadGet;
	}
}
