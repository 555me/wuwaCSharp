using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Dango.DangoAbyssGetDangoView;

internal class DangoGetTitlePanel : UiPanelBase
{
	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIText)),
			(2, typeof(UUISprite))
		};
	}

	public void RefreshView(DangoAbyssDefine.IDangoUnlockData data)
	{
		GetText(0).SetText(data.UnlockTitle, true);
		GetText(1).SetText(data.UnlockSubTitle, true);
		SetSpriteByPath(data.UnlockWutheringWaveTitleSpritePath, GetSprite(2), setSize: true);
	}
}
