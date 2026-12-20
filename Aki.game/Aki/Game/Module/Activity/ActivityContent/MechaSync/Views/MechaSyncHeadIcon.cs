using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace Aki.Game.Module.Activity.ActivityContent.MechaSync.Views;

public class MechaSyncHeadIcon : UiPanelBase
{
	private enum EComponents
	{
		BtnSelf,
		TexIcon,
		PnlTag
	}

	private int RoleId;

	private string IconPath;

	private Action? OnClickAction;

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnClickSelf));
		BtnBindInfo = list2;
	}

	public void SetData(string path, Action? onClickAction, int roleId = 0)
	{
		IconPath = path;
		OnClickAction = onClickAction;
		RoleId = roleId;
	}

	protected override void OnAfterShow()
	{
		RefreshView();
	}

	public void RefreshView()
	{
		bool flag = !string.IsNullOrEmpty(IconPath);
		UUITexture texture = GetTexture(1);
		if (flag)
		{
			TrySetTextureByPath(IconPath, texture);
		}
		if (texture != null)
		{
			((UUIItem)texture).SetUIActive(flag);
		}
		RefreshSkillBranch();
	}

	private void RefreshSkillBranch()
	{
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		UUIItem item = GetItem(2);
		if (item == null)
		{
			return;
		}
		if (string.IsNullOrEmpty(IconPath) || RoleId <= 0 || !RoleModel.Instance.IsRoleHasBranch(RoleId))
		{
			item.SetUIActive(false);
			return;
		}
		int roleCurrentBranchId = RoleModel.Instance.GetRoleCurrentBranchId(RoleId);
		int roleBranchIndexById = RoleModel.Instance.GetRoleBranchIndexById(RoleId, roleCurrentBranchId);
		bool flag = roleBranchIndexById == 0 || roleBranchIndexById == 1;
		item.SetUIActive(flag);
		if (flag)
		{
			int num = ((roleBranchIndexById != 0) ? 180 : 0);
			FVector val = new FVector(0f, (float)num, 0f);
			FRotator val2 = FRotator.MakeFromEuler(ref val);
			item.SetUIRelativeRotation(ref val2);
		}
	}

	private void OnClickSelf()
	{
		OnClickAction?.Invoke();
	}
}
