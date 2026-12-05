using CSharpScript.Game.Module.Common.NumberSelect;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl;

public class DangoBrawlShopNumSelectComponent : NumberSelectComponent
{
	private enum ENumComponents
	{
		SprFillNormal = 8,
		SprFillBan
	}

	public DangoBrawlShopNumSelectComponent(UUIItem uiItem)
		: base(uiItem)
	{
	}

	protected override void OnRegisterComponent()
	{
		base.OnRegisterComponent();
		ComponentRegisterInfos.Add((8, typeof(UUISprite)));
		ComponentRegisterInfos.Add((9, typeof(UUISprite)));
	}

	public override void SetComponentLimitState(bool isLimit)
	{
		base.SetComponentLimitState(isLimit);
		RefreshFillSprites(isLimit);
	}

	private void RefreshFillSprites(bool isBan)
	{
		UUISprite? sprite = GetSprite(8);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(!isBan);
		}
		UUISprite? sprite2 = GetSprite(9);
		if (sprite2 != null)
		{
			((UUIItem)sprite2).SetUIActive(isBan);
		}
	}
}
