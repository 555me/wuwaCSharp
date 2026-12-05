using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.RhythmShip.View;

internal class RhythmShipChoseRoleItem : GridProxyAbstract<int>
{
	public int RoleId;

	private bool IsUnLock;

	private bool HaveRedDotItem;

	public Action<int, UUIExtendToggle?>? OnClickToggleCallBack;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUITexture)),
			(1, typeof(UUIItem)),
			(2, typeof(UUITexture)),
			(3, typeof(UUIText)),
			(4, typeof(UUIText)),
			(5, typeof(UUIItem)),
			(7, typeof(UUIItem)),
			(6, typeof(UUIExtendToggle)),
			(9, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (6, new Action<EToggleState>(OnClickToggle)) };
	}

	protected override void OnStart()
	{
		EventSystem.Instance.Add(EEventName.OnRhythmShipRedDotRefresh, (Delegate)new Action<List<int>, List<int>, List<int>>(OnRhythmShipRedDotRefresh));
	}

	protected override void OnBeforeDestroy()
	{
		EventSystem.Instance.Remove(EEventName.OnRhythmShipRedDotRefresh, (Delegate)new Action<List<int>, List<int>, List<int>>(OnRhythmShipRedDotRefresh));
	}

	public override void Refresh(int data, bool isSelected, int gridIndex)
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		RhythmShipData activityData = RhythmShipModel.Instance.ActivityData;
		if (activityData == null)
		{
			return;
		}
		RoleId = data;
		Nullable rhythmRoleById = RhythmShipConfig.Instance.GetRhythmRoleById(RoleId);
		if (rhythmRoleById.HasValue)
		{
			LguiUtil instance = LguiUtil.Instance;
			UUIText? text = GetText(3);
			RhythmRole value = rhythmRoleById.Value;
			instance.SetLocalTextNew(text, value.RoleNameText);
			LguiUtil instance2 = LguiUtil.Instance;
			UUIText? text2 = GetText(4);
			value = rhythmRoleById.Value;
			instance2.SetLocalTextNew(text2, value.RoleDesText);
			value = rhythmRoleById.Value;
			SetTextureByPath(value.RoleHeadTexture, GetTexture(0));
			value = rhythmRoleById.Value;
			if (!string.IsNullOrEmpty(value.SkillIcon))
			{
				GetItem(1).SetUIActive(true);
				value = rhythmRoleById.Value;
				SetTextureByPath(value.SkillIcon, GetTexture(2));
			}
			else
			{
				GetItem(1).SetUIActive(false);
			}
			IsUnLock = activityData.RoleUnlockList.Contains(RoleId);
			GetItem(5).SetUIActive(!IsUnLock);
			HaveRedDotItem = RhythmShipModel.Instance.GetRoleRedDotActive(RoleId);
			GetItem(9).SetUIActive(HaveRedDotItem);
		}
	}

	public void SetCurrentLevelSelectState(bool isSelected)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		GetItem(7).SetUIActive(isSelected);
		GetExtendToggle(6).SetToggleState((EToggleState)(isSelected ? 1 : 0), true, false, false);
	}

	private void OnClickToggle(EToggleState state)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		if (!IsUnLock)
		{
			Nullable rhythmRoleById = RhythmShipConfig.Instance.GetRhythmRoleById(RoleId);
			ScrollingTipsController instance = ScrollingTipsController.Instance;
			object obj;
			if (!rhythmRoleById.HasValue)
			{
				obj = null;
			}
			else
			{
				RhythmRole valueOrDefault = rhythmRoleById.GetValueOrDefault();
				obj = valueOrDefault.LockTips;
			}
			if (obj == null)
			{
				obj = "RhythmShipRoleLockTips";
			}
			instance.ShowTipsByTextId((string)obj);
			OnClickToggleCallBack?.Invoke(0, GetExtendToggle(6));
		}
		else
		{
			OnClickToggleCallBack?.Invoke(RoleId, GetExtendToggle(6));
			if (IsUnLock && HaveRedDotItem)
			{
				RhythmShipController.Instance.RhythmSetRedDotRequest(null, null, new List<int> { RoleId });
			}
		}
	}

	private void OnRhythmShipRedDotRefresh(List<int>? planet, List<int>? subLevel, List<int>? role)
	{
		if (role != null && role.Contains(RoleId))
		{
			HaveRedDotItem = false;
			GetItem(9).SetUIActive(false);
		}
	}
}
