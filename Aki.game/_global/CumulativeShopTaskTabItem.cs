using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class CumulativeShopTaskTabItem : GridProxyAbstract<int>
{
	public Action<int, UUIExtendToggle>? OnClickBack;

	public int TabIndex;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUISprite)),
			(1, typeof(UUIExtendToggle)),
			(2, typeof(UUIItem)),
			(5, typeof(UUIText))
		};
		BtnBindInfo = new List<(int, Delegate)> { (1, new Action<EToggleState>(OnExtendToggleToggle)) };
	}

	private void OnExtendToggleToggle(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)state == 1)
		{
			OnClickBack(TabIndex, GetExtendToggle(1));
		}
	}

	public override void Refresh(int data, bool isSelected, int gridIndex)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		TabIndex = data;
		Nullable cumulativeShopTaskTabConfig = CumulativeShopConfig.Instance.GetCumulativeShopTaskTabConfig(TabIndex);
		ConsumptiveTaskTab value = cumulativeShopTaskTabConfig.Value;
		SetSpriteByPath(value.SpriteIcon, GetSprite(0), setSize: false, null, (bool _) =>
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			UActorComponent componentByClass = ((UActorComponent)GetSprite(0)).GetOwner().GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIExtendToggleSpriteTransition.StaticClass()));
			((UUIExtendToggleSpriteTransition)((componentByClass is UUIExtendToggleSpriteTransition) ? componentByClass : null)).SetAllStateSprite(((UUISpriteBase)GetSprite(0)).GetSprite());
		});
		LguiUtil instance = LguiUtil.Instance;
		UUIText? text = GetText(5);
		value = cumulativeShopTaskTabConfig.Value;
		instance.SetLocalTextNew(text, value.Title);
		RedDotController.Instance.BindRedDot(ERedDotName.CumulativeShopTaskTabRedDot, GetItem(2), null, TabIndex);
	}

	protected override void OnBeforeDestroy()
	{
		RedDotController.Instance.UnBindGivenUi(ERedDotName.CumulativeShopTaskTabRedDot, GetItem(2));
	}

	public override void OnSelected(bool fireEvent)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		GetExtendToggle(1).SetToggleState((EToggleState)1, true, false, false);
	}
}
