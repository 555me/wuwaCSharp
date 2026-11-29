using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.CiacconaGal;

public class CiacconaGalReChooseChoiceList : UiPanelBase
{
	public class EChoiceListComponentDefine
	{
		public const int LayoutList = 0;

		public const int ItemChoice = 1;
	}

	private GenericLayout<CiacconaGalReChooseChoiceItem, ICiacconaGalReChooseChoiceParam>? Layout;

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		Layout = new GenericLayout<CiacconaGalReChooseChoiceItem, ICiacconaGalReChooseChoiceParam>((UUILayoutBase)(object)GetVerticalLayout(0), GetChoiceItem);
	}

	public void Refresh(Action onRestart, Action onReturn)
	{
		Layout.RefreshByData(new _003C_003Ez__ReadOnlyArray<ICiacconaGalReChooseChoiceParam>(new ICiacconaGalReChooseChoiceParam[2]
		{
			new CiacconaGalReChooseChoiceParam
			{
				Text = "Xkjsx_Option_Reselection",
				TogState = (EToggleState)0,
				IconResId = "T_PlotReasoningIcon03",
				OnClick = onRestart
			},
			new CiacconaGalReChooseChoiceParam
			{
				Text = "Xkjsx_Option_Cancel",
				TogState = (EToggleState)0,
				IconResId = "T_PlotReasoningIcon05",
				OnClick = onReturn
			}
		}));
	}

	private CiacconaGalReChooseChoiceItem GetChoiceItem()
	{
		return new CiacconaGalReChooseChoiceItem();
	}
}
