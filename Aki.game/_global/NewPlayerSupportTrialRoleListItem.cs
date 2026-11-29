using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class NewPlayerSupportTrialRoleListItem : UiPanelBase
{
	private static class EComponentType
	{
		public const int RoleItem = 0;

		public const int RoleBg = 1;

		public const int RoleLockBg = 2;

		public const int RoleTex = 3;

		public const int NormalItem = 4;

		public const int LockItem = 5;

		public const int RedDotItem = 6;
	}

	private Action<NewPlayerSupportTrialRoleListItem, int>? OnSelectCallback;

	private Func<bool>? CanSelectCallback;

	private readonly TrialRoleGroupData? TrialRoleData;

	private UUIExtendToggle? ExtendToggle;

	public NewPlayerSupportTrialRoleListItem(TrialRoleGroupData trialRoleData)
	{
		TrialRoleData = trialRoleData;
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIItem)),
			(3, typeof(UUITexture)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action<EToggleState>(OnSelectItem)) };
	}

	protected override void OnStart()
	{
		ExtendToggle = GetExtendToggle(0);
		ExtendToggle.CanExecuteChange.Bind((Func<bool>)CanExecuteChange);
		RefreshView();
		RedDotController.Instance.BindRedDot(ERedDotName.RedDotTrialRoleGroup, GetItem(6), null, TrialRoleData.TrialRoleGroupId);
	}

	protected override void OnBeforeDestroy()
	{
		RedDotController.Instance.UnBindGivenUi(ERedDotName.RedDotTrialRoleGroup, GetItem(6), TrialRoleData.TrialRoleGroupId);
	}

	private void RefreshView()
	{
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		bool flag = TrialRoleData.IsLocked();
		UUIItem? item = GetItem(1);
		if (item != null)
		{
			item.SetUIActive(!flag);
		}
		UUIItem? item2 = GetItem(4);
		if (item2 != null)
		{
			item2.SetUIActive(!flag);
		}
		UUIItem? item3 = GetItem(2);
		if (item3 != null)
		{
			item3.SetUIActive(flag);
		}
		UUIItem? item4 = GetItem(5);
		if (item4 != null)
		{
			item4.SetUIActive(flag);
		}
		UUITexture texture = GetTexture(3);
		bool flag2 = flag;
		Nullable val = ((UUIItem)texture).changeColor;
		((UUIItem)texture).SetChangeColor(flag2, ref val);
		Nullable val2 = RoleConfig.Instance?.GetRoleConfig(TrialRoleData.RealRoleId);
		object obj;
		if (!val2.HasValue)
		{
			obj = null;
		}
		else
		{
			RoleInfo valueOrDefault = val2.GetValueOrDefault();
			obj = valueOrDefault.FormationRoleCard;
		}
		if (obj == null)
		{
			obj = "";
		}
		string path = (string)obj;
		SetTextureByPath(path, texture);
	}

	public void SetSelectCallback(Action<NewPlayerSupportTrialRoleListItem, int> callback)
	{
		OnSelectCallback = callback;
	}

	public void SetSelected(bool selected)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		EToggleState val = (EToggleState)(selected ? 1 : 0);
		UUIExtendToggle? extendToggle = ExtendToggle;
		if (extendToggle != null)
		{
			extendToggle.SetToggleState(val, false, false, false);
		}
		if (selected)
		{
			TrialRoleModel.Instance.SaveTrialRoleUnlockRedDotById(TrialRoleData.TrialRoleGroupId, isUnlock: false);
		}
	}

	public void SelectItem()
	{
		if (OnSelectCallback != null)
		{
			OnSelectCallback(this, TrialRoleData.TrialRoleGroupId);
		}
	}

	private void OnSelectItem(EToggleState state)
	{
		SelectItem();
	}

	public void SetCanSelectCallback(Func<bool> callback)
	{
		CanSelectCallback = callback;
	}

	private bool CanExecuteChange()
	{
		if (CanSelectCallback != null)
		{
			return CanSelectCallback();
		}
		return true;
	}
}
