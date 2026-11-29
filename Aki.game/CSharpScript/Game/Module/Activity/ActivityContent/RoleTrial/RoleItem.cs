using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.RoleTrial;

internal class RoleItem : GridProxyAbstract<int>
{
	private class ERoleComponents
	{
		public const int Toggle = 0;

		public const int SpriteNormal = 1;

		public const int SpriteHold = 2;

		public const int RoleIcon = 3;

		public const int RedDot = 4;

		public const int RoleIconMask = 5;

		public const int PanelDone = 6;

		public const int PanelNew = 7;
	}

	protected int RoleId;

	protected UUIExtendToggle? Toggle;

	public Func<int, bool>? CanToggleExecuteChange;

	public Action<int, bool>? ToggleCallBack;

	private ActivityRoleTrialData? ActivityData;

	public RoleItem(ActivityRoleTrialData activityData)
	{
		ActivityData = activityData;
	}

	protected override void OnRegisterComponent()
	{
		int num = 8;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		num2++;
		span[num2] = (2, typeof(UUISprite));
		num2++;
		span[num2] = (3, typeof(UUITexture));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUITexture));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action<EToggleState>(ToggleCallBackInternal));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		Toggle = GetExtendToggle(0);
		if (Toggle != null)
		{
			((FScriptDelegate)Toggle.CanExecuteChange).Unbind();
			Toggle.CanExecuteChange.Bind((Func<bool>)CanToggleExecuteChangeInternal);
		}
	}

	public override void Refresh(int roleId, bool isSelected, int gridIndex)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		RoleId = roleId;
		Nullable roleTrialInfoConfigByRoleId = ActivityRoleTrialConfig.Instance.GetRoleTrialInfoConfigByRoleId(RoleId);
		RoleModel instance = RoleModel.Instance;
		RoleTrialInfo value = roleTrialInfoConfigByRoleId.Value;
		RoleDataBase roleDataById = instance.GetRoleDataById(value.TrialRoleId);
		ActivityRoleTrialConfig instance2 = ActivityRoleTrialConfig.Instance;
		value = roleTrialInfoConfigByRoleId.Value;
		Nullable roleTrialRoleConfigByRoleId = instance2.GetRoleTrialRoleConfigByRoleId(value.RoleId);
		RoleTrialRoleConfig value2 = roleTrialRoleConfigByRoleId.Value;
		if (!string.IsNullOrEmpty(value2.RoleIcon))
		{
			value2 = roleTrialRoleConfigByRoleId.Value;
			SetTextureShowUntilLoaded(value2.RoleIcon, GetTexture(3));
			value2 = roleTrialRoleConfigByRoleId.Value;
			SetTextureShowUntilLoaded(value2.RoleIcon, GetTexture(5));
		}
		RoleInfo roleConfig = roleDataById.GetRoleConfig();
		RefreshQualitySprite(roleConfig.QualityId);
		RefreshRedDotAndNew();
	}

	private void RefreshQualitySprite(int qualityId)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		UUISprite? sprite = GetSprite(1);
		Nullable qualityConfig = ItemConfig.Instance.GetQualityConfig(qualityId);
		object obj;
		if (!qualityConfig.HasValue)
		{
			obj = null;
		}
		else
		{
			QualityInfo valueOrDefault = qualityConfig.GetValueOrDefault();
			obj = valueOrDefault.RoleTrialQualityColor;
		}
		if (obj == null)
		{
			obj = "";
		}
		((UUIItem)sprite).SetColor(FColor.FromHex((string)obj));
	}

	private void RefreshRedDotAndNew()
	{
		ERoleTrialRewardState rewardStateByRoleId = ActivityData.GetRewardStateByRoleId(RoleId);
		GetItem(4).SetUIActive(rewardStateByRoleId == ERoleTrialRewardState.FinishedAndUnClaimed);
		GetItem(6).SetUIActive(rewardStateByRoleId == ERoleTrialRewardState.FinishedAndClaimed);
		bool isNewByRoleId = ActivityData.GetIsNewByRoleId(RoleId);
		GetItem(7).SetUIActive(isNewByRoleId && rewardStateByRoleId == ERoleTrialRewardState.InActive);
	}

	public void SetToggleState(bool bSelectOn, bool bFireEvent = false)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle? toggle = Toggle;
		if (toggle != null)
		{
			toggle.SetToggleState((EToggleState)(bSelectOn ? 1 : 0), bFireEvent, false, false);
		}
	}

	public bool IsToggleChecked()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Invalid comparison between Unknown and I4
		UUIExtendToggle? toggle = Toggle;
		if (toggle == null)
		{
			return false;
		}
		return (int)toggle.GetToggleState() == 1;
	}

	public void MarkAsOld()
	{
		GetItem(7).SetUIActive(false);
	}

	private bool CanToggleExecuteChangeInternal()
	{
		if (CanToggleExecuteChange == null)
		{
			return true;
		}
		return CanToggleExecuteChange(RoleId);
	}

	private void ToggleCallBackInternal(EToggleState _)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Invalid comparison between Unknown and I4
		if (ToggleCallBack != null)
		{
			ToggleCallBack(RoleId, (int)Toggle.GetToggleState() == 1);
		}
	}
}
