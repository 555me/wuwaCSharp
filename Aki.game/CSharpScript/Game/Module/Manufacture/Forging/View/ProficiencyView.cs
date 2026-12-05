using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Manufacture.Forging.View;

public class ProficiencyView : UiPanelBase
{
	public class EProficiencyViewComponents
	{
		public const int TxtAddNum = 0;

		public const int TexRole = 1;

		public const int BtnChange = 2;

		public const int TxtType = 3;
	}

	private Action? ChangeClickCall;

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (3, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (2, new Action(OnChangeRoleClick));
		BtnBindInfo = list2;
	}

	public void OnChangeRoleClick()
	{
		if (ChangeClickCall != null)
		{
			ChangeClickCall();
		}
	}

	public void BindChangeRoleClick(Action func)
	{
		ChangeClickCall = func;
	}

	public void SetExpNumVisible(bool visible)
	{
		((UUIItem)GetText(0)).SetUIActive(visible);
	}

	public void SetExpNum(int count, int single, int sum, int times)
	{
		int num = single * sum;
		int num2 = count * single;
		if (num2 != num)
		{
			string text = StringUtils.Format(TextConfig.Instance.GetTextById("AddProficiency"), new string[1] { $"+{single * times}" });
			string text2 = StringUtils.Format(TextConfig.Instance.GetTextById("CumulativeProficiency"), new string[2]
			{
				num2.ToString(),
				num.ToString()
			});
			_003C_003Ey__InlineArray5<string> buffer = default;
			buffer[0] = text;
			buffer[1] = " ";
			buffer[2] = "(";
			buffer[3] = text2;
			buffer[4] = ")";
			string text3 = string.Concat((ReadOnlySpan<string?>)buffer);
			GetText(0).SetText(text3, true);
		}
		else
		{
			LguiUtil.Instance.SetLocalText(GetText(0), "Proficiency");
		}
	}

	public void SetRoleTexture(int roleId)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		RoleDataBase roleDataById = RoleModel.Instance.GetRoleDataById(roleId);
		RoleInfo roleConfig = roleDataById.GetRoleConfig();
		SetRoleIcon(roleConfig.RoleHeadIconLarge, GetTexture(1), roleId);
	}
}
