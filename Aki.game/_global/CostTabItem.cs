using System;
using System.Collections.Generic;
using UnrealEngine;

public class CostTabItem : CommonTabItemBase
{
	private enum EComponent
	{
		Icon,
		Toggle,
		RedDot,
		SpriteIcon,
		SpriteSubIcon
	}

	private readonly UUIItem? SourceItem;

	public CostTabItem(UUIItem uiItem)
	{
		SourceItem = uiItem;
	}

	public void Init()
	{
		SetRootActor(((UActorComponent)SourceItem).GetOwner());
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUISprite)),
			(1, typeof(UUIExtendToggle)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (1, new Action<EToggleState>(ToggleClick)) };
	}

	protected override void OnStart()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		base.OnStart();
		GetExtendToggle(1).SetToggleState((EToggleState)0, false, false, false);
	}

	private void ToggleClick(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)state == 1)
		{
			SelectedCallBack(GridIndex);
		}
	}

	protected override void OnUpdateTabIcon(string iconPath)
	{
		SetSpriteByPath(iconPath, GetSprite(0), setSize: false);
	}

	protected override void OnSetToggleState(EToggleState state, bool bFire)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		GetExtendToggle(1).SetToggleState(state, bFire, false, false);
	}

	protected override UUIExtendToggle GetTabToggle()
	{
		return GetExtendToggle(1);
	}
}
