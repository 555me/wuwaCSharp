using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Roverlike;

public class RoverlikeBlessingRoleItem : GridProxyAbstract<IRoverlikeBlessingRoleData>
{
	private class EComponents
	{
		public const int TogCommon = 0;

		public const int TexRole = 1;
	}

	private IRoverlikeBlessingRoleData? CurrentData;

	private Action<IRoverlikeBlessingRoleData>? OnRoleClick;

	public void BindOnRoleClick(Action<IRoverlikeBlessingRoleData> callback)
	{
		OnRoleClick = callback;
	}

	public override void OnSelected(bool fireEvent)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		GetExtendToggle(0).SetToggleState((EToggleState)1, false, false, false);
	}

	public override void OnDeselected(bool fireEvent)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		GetExtendToggle(0).SetToggleState((EToggleState)0, false, false, false);
	}

	public override object GetKey(IRoverlikeBlessingRoleData data, int displayIndex)
	{
		return data.RoleId;
	}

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
		span2[num] = (0, new Action<EToggleState>(OnTogCommonStateChanged));
		BtnBindInfo = list2;
	}

	public override void Refresh(IRoverlikeBlessingRoleData data, bool isSelected, int gridIndex)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		CurrentData = data;
		Nullable blessRoleConfig = RoverlikeConfig.Instance.GetBlessRoleConfig(data.RoleId);
		if (blessRoleConfig.HasValue)
		{
			RoverRogueBlessRole value = blessRoleConfig.Value;
			SetTextureByPath(value.RoleIcon, GetTexture(1));
		}
		GetExtendToggle(0).SetToggleState((EToggleState)(isSelected ? 1 : 0), false, false, false);
	}

	private void OnTogCommonStateChanged(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)state == 1 && CurrentData != null)
		{
			OnRoleClick?.Invoke(CurrentData);
		}
	}
}
