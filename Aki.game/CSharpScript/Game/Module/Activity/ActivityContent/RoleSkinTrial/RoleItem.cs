using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.RoleSkinTrial;

internal class RoleItem : GridProxyAbstract<RoleItemData>
{
	private class ERoleComponents
	{
		public const int Toggle = 0;

		public const int SpriteNormal = 1;

		public const int SpriteHold = 2;

		public const int RoleIcon = 3;

		public const int RedDot = 4;

		public const int RoleIconMask = 5;

		public const int FinishItem = 6;
	}

	protected int RoleId;

	private RoleItemData Data;

	protected UUIExtendToggle Toggle;

	public Func<int, bool> CanToggleExecuteChange;

	public Action<RoleItemData> ToggleCallBack;

	protected override void OnRegisterComponent()
	{
		int num = 7;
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
		EventSystem.Instance.Add<int>(EEventName.RefreshCommonActivityRedDot, OnStateChange);
	}

	protected override void OnBeforeDestroy()
	{
		EventSystem.Instance.Remove(EEventName.RefreshCommonActivityRedDot, (Delegate)new Action<int>(OnStateChange));
	}

	private void OnStateChange(int id)
	{
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Invalid comparison between Unknown and I4
		if (id == Data?.ActivityId)
		{
			RefreshRedDot(Data);
			RefreshFinishItem((int)Data.RoleSkinTrialData.GetRewardStateById(Data.RoleId) == 2);
		}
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
		if (ToggleCallBack != null)
		{
			ToggleCallBack(Data);
		}
	}

	public override void Refresh(RoleItemData data, bool isSelected, int gridIndex)
	{
		RoleId = data.RoleId;
		Data = data;
		RefreshRoleIcon(RoleId);
		RefreshQualitySprite(RoleId);
		RefreshRedDot(data);
		RefreshToggleState(data.SelectState);
		RefreshFinishItem(data.FinishState);
	}

	private void RefreshToggleState(bool selectState)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		GetExtendToggle(0).SetToggleState((EToggleState)(selectState ? 1 : 0), false, false, false);
	}

	private void RefreshFinishItem(bool finishState)
	{
		GetItem(6).SetUIActive(finishState);
	}

	private void RefreshRoleIcon(int roleId)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		RoleSkinTrialInfo value = RoleSkinTrialConfig.Instance.GetRoleSkinTrialInfoById(roleId).Value;
		if (!string.IsNullOrEmpty(value.RoleIcon))
		{
			SetTextureShowUntilLoaded(value.RoleIcon, GetTexture(3));
			SetTextureShowUntilLoaded(value.RoleIcon, GetTexture(5));
		}
	}

	private void RefreshQualitySprite(int roleId)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		Nullable roleSkinTrialInfoById = RoleSkinTrialConfig.Instance.GetRoleSkinTrialInfoById(roleId);
		RoleModel instance = RoleModel.Instance;
		RoleSkinTrialInfo value = roleSkinTrialInfoById.Value;
		RoleInfo roleConfig = instance.GetRoleDataById(value.TrialRoleId).GetRoleConfig();
		int qualityId = roleConfig.QualityId;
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

	public void RefreshRedDot(RoleItemData data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Invalid comparison between Unknown and I4
		int activityId = data.ActivityId;
		RoleSkinTrialData obj = ActivityModel.Instance.GetActivityById(activityId) as RoleSkinTrialData;
		int selectIdByIndex = obj.GetSelectIdByIndex(data.Index);
		ChallengeState rewardStateById = obj.GetRewardStateById(selectIdByIndex);
		GetItem(4).SetUIActive((int)rewardStateById == 1);
	}
}
