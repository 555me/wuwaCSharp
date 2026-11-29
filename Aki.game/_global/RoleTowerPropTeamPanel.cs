using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class RoleTowerPropTeamPanel : UiPanelBase
{
	private static class EChildType
	{
		public const int TxtTitle = 0;

		public const int PnlStar = 1;

		public const int UiItemStarPrefab = 2;

		public const int LevelBuffScroll = 3;

		public const int PnlDescItem = 4;
	}

	private GenericLayout<RoleTowerPauseStarItem, bool>? StarLayout;

	private GenericScrollViewNew<RoleTowerPropBuffItem, RoleTowerPropBuffData>? BuffScroll;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIHorizontalLayout)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIScrollViewWithScrollbarComponent)),
			(4, typeof(UUIItem))
		};
	}

	protected override void OnStart()
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		UUIHorizontalLayout horizontalLayout = GetHorizontalLayout(1);
		object obj;
		if (horizontalLayout == null)
		{
			obj = null;
		}
		else
		{
			UUIItem val = ((ULGUIBehaviour)horizontalLayout).RootUIComp.Get();
			obj = ((val != null) ? val.GetAttachUIChild(0) : null);
		}
		if (obj != null)
		{
			StarLayout = new GenericLayout<RoleTowerPauseStarItem, bool>((UUILayoutBase)(object)horizontalLayout, () => new RoleTowerPauseStarItem());
		}
		BuffScroll = new GenericScrollViewNew<RoleTowerPropBuffItem, RoleTowerPropBuffData>(GetScrollViewWithScrollbar(3), () => new RoleTowerPropBuffItem());
	}

	public void Refresh(int curStar, int starLimit, List<RoleTowerPropBuffData> buffList)
	{
		List<bool> list = new List<bool>();
		for (int i = 0; i < starLimit; i++)
		{
			list.Add(i < curStar);
		}
		StarLayout?.RefreshByData(list);
		BuffScroll?.RefreshByData(buffList);
	}
}
