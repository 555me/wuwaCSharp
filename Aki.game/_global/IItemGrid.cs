using System;
using CSharpScript.Game.Module.Inventory;
using UnrealEngine;

public interface IItemGrid
{
	bool IsItemGrid { get; }

	void RefreshQualitySprite();

	void RefreshTextureIcon();

	void RefreshTextDown(bool showState, string text);

	void SetToggleClickEvent(Action<int, ItemConfig> call);

	void SetToggleClickStateEvent(Action<EToggleState> call);

	UUIExtendToggle? GetClickToggle();

	UUIText? GetDownText();

	void BindRedPointWithKeyAndId(ERedDotName name, int uid);

	void RefreshCdPanel(bool showState, float cdFillAmount, string cdText);

	void RefreshDarkSprite(bool showState);

	void RefreshLockSprite(bool showState);
}
