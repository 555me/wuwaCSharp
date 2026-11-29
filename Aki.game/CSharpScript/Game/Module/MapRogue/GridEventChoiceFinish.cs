using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.MapRogue;

public class GridEventChoiceFinish : UiPanelBase
{
	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUISprite)),
			(2, typeof(UUIExtendToggleSpriteTransition)),
			(3, typeof(UUIItem))
		};
	}

	public void Refresh(IToggleItemData data)
	{
		UUIText text = GetText(0);
		if (!StringUtils.IsEmpty(data.Icon))
		{
			UUISprite spriteIcon = GetSprite(1);
			SetSpriteByPath(data.Icon, spriteIcon, setSize: false, null, (bool _) =>
			{
				GetUiExtendToggleSpriteTransition(2).SetAllStateSprite(((UUISpriteBase)spriteIcon).GetSprite());
			});
		}
		LguiUtil.Instance.SetLocalTextNew(text, data.TitleId);
	}
}
