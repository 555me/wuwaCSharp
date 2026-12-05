using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Birthday.View;

public class BirthdayRoleHeadItem : GridProxyAbstract<int>
{
	private class EComponents
	{
		public const int ToggleRoot = 0;

		public const int TextureRoleIcon = 1;
	}

	private int RoleId;

	public Action<int, int>? OnToggleClickCallBack;

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action<EToggleState>(OnToggleClick));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		GetExtendToggle(0).CanExecuteChange.Bind((Func<bool>)(() => true));
	}

	public override void Refresh(int data, bool isSelected, int gridIndex)
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		RoleId = data;
		int? num = RoleModel.Instance.GetRoleDataById(RoleId)?.GetRoleSkinId();
		if (!num.HasValue)
		{
			RoleInfo value = ConfigRoleInfoById.GetConfig(RoleId, true).Value;
			num = value.SkinId;
		}
		Nullable config = ConfigRoleSkinById.GetConfig(num.Value, true);
		if (config.HasValue)
		{
			RoleSkin value2 = config.Value;
			string roleHeadIconCircle = value2.RoleHeadIconCircle;
			SetTextureByPath(roleHeadIconCircle, GetTexture(1));
		}
		SetToggleState(isSelected);
	}

	private void OnToggleClick(EToggleState state)
	{
		if (OnToggleClickCallBack != null)
		{
			OnToggleClickCallBack(GridIndex, RoleId);
		}
	}

	public void SetToggleState(bool state)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		EToggleState val = (EToggleState)(state ? 1 : 0);
		GetExtendToggle(0).SetToggleState(val, false, false, false);
	}

	public override void OnSelected(bool fireEvent)
	{
		SetToggleState(state: true);
	}

	public override void OnDeselected(bool fireEvent)
	{
		SetToggleState(state: false);
	}
}
