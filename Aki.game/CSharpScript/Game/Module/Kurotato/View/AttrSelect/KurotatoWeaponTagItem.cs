using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Kurotato.View.AttrSelect;

public class KurotatoWeaponTagItem : UiPanelBase
{
	private class ETagChildComp
	{
		public const int PanelOffset = 0;

		public const int TextName = 1;

		public const int Toggle = 2;

		public const int TextName2 = 3;

		public const int SpriteLine = 4;
	}

	private List<IKurotatoWeaponBuildData>? DataList;

	private Action<List<IKurotatoWeaponBuildData>, EToggleState>? ClickCb;

	public bool IsOutside;

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUISprite));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (2, new Action<EToggleState>(OnClickTag));
		BtnBindInfo = list2;
	}

	private void OnClickTag(EToggleState state)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		ClickCb?.Invoke(DataList, state);
	}

	public void Refresh(List<IKurotatoWeaponBuildData> dataList)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		DataList = dataList;
		KurotatoConfig instance = KurotatoConfig.Instance;
		KurotatoModel instance2 = KurotatoModel.Instance;
		IKurotatoWeaponBuildData kurotatoWeaponBuildData = dataList[0];
		KurotatoWeaponBuild value = instance.GetWeaponBuildById(kurotatoWeaponBuildData.BuildId).Value;
		string text = ConfigMultiTextLang.GetLocalTextNew(value.Name, (string)null) ?? "";
		int weaponBuildLevelByBuildId = instance2.GetWeaponBuildLevelByBuildId(kurotatoWeaponBuildData.BuildId);
		string text2 = (IsOutside ? text : $"{text} ({weaponBuildLevelByBuildId})");
		GetText(1).SetText(text2, true);
		bool flag = dataList.Count > 1;
		((UUIItem)GetText(3)).SetUIActive(flag);
		((UUIItem)GetSprite(4)).SetUIActive(flag);
		if (flag)
		{
			IKurotatoWeaponBuildData kurotatoWeaponBuildData2 = dataList[1];
			KurotatoWeaponBuild value2 = instance.GetWeaponBuildById(kurotatoWeaponBuildData2.BuildId).Value;
			string text3 = ConfigMultiTextLang.GetLocalTextNew(value2.Name, (string)null) ?? "";
			int weaponBuildLevelByBuildId2 = instance2.GetWeaponBuildLevelByBuildId(kurotatoWeaponBuildData2.BuildId);
			string text4 = (IsOutside ? text3 : $"{text3} ({weaponBuildLevelByBuildId2})");
			GetText(3).SetText(text4, true);
		}
	}

	public void SetClickCb(Action<List<IKurotatoWeaponBuildData>, EToggleState> cb)
	{
		ClickCb = cb;
	}

	public void SetChecked(bool isChecked)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		EToggleState val = (EToggleState)(isChecked ? 1 : 0);
		GetExtendToggle(2).SetToggleStateForce(val, false, false, false);
	}

	public bool IsChecked()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Invalid comparison between Unknown and I4
		return (int)GetExtendToggle(2).GetToggleState() == 1;
	}

	public List<IKurotatoWeaponBuildData>? GetDataList()
	{
		return DataList;
	}
}
