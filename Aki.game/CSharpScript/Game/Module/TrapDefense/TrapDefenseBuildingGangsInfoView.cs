using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.TrapDefense;

public class TrapDefenseBuildingGangsInfoView : UiViewBase
{
	internal class EMainDefine
	{
		public const int BtnMask = 0;

		public const int Icon = 1;

		public const int Title = 2;

		public const int Desc = 3;
	}

	public TrapDefenseBuildingGangsInfoView(UiViewInfo info)
		: base(info)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnClickedMask));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		int key = (int)OpenParam;
		TrapDefenseBdData valueOrDefault = TrapDefenseModel.Instance.RougeModeData.BdDataMap.GetValueOrDefault(key);
		if (valueOrDefault != null)
		{
			SetTextureByPath(valueOrDefault.Config.Icon, GetTexture(1));
			LguiUtil.Instance.SetLocalTextNew(GetText(2), valueOrDefault.Config.Name);
			LguiUtil.Instance.SetLocalTextNew(GetText(3), valueOrDefault.Config.Desc);
		}
	}

	private void OnClickedMask()
	{
		CloseMe();
	}
}
