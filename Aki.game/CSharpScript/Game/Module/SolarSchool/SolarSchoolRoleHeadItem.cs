using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolRoleHeadItem : UiPanelBase
{
	private class EComponents
	{
		public const int Btn = 0;

		public const int TexRoleIcon = 1;

		public const int RedDot = 2;
	}

	private int RoleId;

	private Action<int>? ClickCallback;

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
		span2[num] = (0, new Action(OnBtnClick));
		BtnBindInfo = list2;
	}

	public void SetClickCallback(Action<int> callback)
	{
		ClickCallback = callback;
	}

	public void SetRole(int roleId)
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		RoleId = roleId;
		SetUiActive(roleId != 0);
		if (roleId == 0)
		{
			return;
		}
		UUIItem? item = GetItem(2);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		Nullable role = SolarSchoolConfig.Instance.GetRole(roleId);
		if (role.HasValue)
		{
			SolarSchoolRole value = role.Value;
			if (!string.IsNullOrEmpty(value.HeadIcon))
			{
				value = role.Value;
				SetTextureShowUntilLoaded(value.HeadIcon, GetTexture(1));
			}
		}
	}

	private void OnBtnClick()
	{
		if (RoleId != 0)
		{
			ClickCallback?.Invoke(RoleId);
		}
	}
}
