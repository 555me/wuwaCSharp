using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class RoleTowerPropVisionPanel : UiPanelBase
{
	private static class EChildType
	{
		public const int TxtTitle = 0;

		public const int BtnHelpInfo = 1;

		public const int TxtLevel = 2;

		public const int TexBarFill = 3;

		public const int VisionBuffScroll = 4;

		public const int PnlDescItem = 5;
	}

	private GenericScrollViewNew<RoleTowerPropBuffItem, RoleTowerPropBuffData>? BuffScroll;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIButtonComponent)),
			(2, typeof(UUIText)),
			(3, typeof(UUITexture)),
			(4, typeof(UUIScrollViewWithScrollbarComponent)),
			(5, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (1, new Action(OnClickHelp)) };
	}

	protected override void OnStart()
	{
		BuffScroll = new GenericScrollViewNew<RoleTowerPropBuffItem, RoleTowerPropBuffData>(GetScrollViewWithScrollbar(4), () => new RoleTowerPropBuffItem());
	}

	public void Refresh(int curLevel, int curExp, int needExp, List<RoleTowerPropBuffData> buffList)
	{
		UUIText? text = GetText(2);
		if (text != null)
		{
			text.SetText($"Lv.{curLevel}", true);
		}
		float fillAmount = ((needExp > 0) ? ((float)curExp / (float)needExp) : 0f);
		UUITexture? texture = GetTexture(3);
		if (texture != null)
		{
			texture.SetFillAmount(fillAmount);
		}
		BuffScroll?.RefreshByData(buffList);
	}

	private void OnClickHelp()
	{
		Log.Instance.Info((ELogModule)4, (ELogAuthor)5, "RoleTower.RoleProperty 声骸等级帮助说明弹窗(TODO)", default(ReadOnlySpan<(string, object)>));
	}
}
