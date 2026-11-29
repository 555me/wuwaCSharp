using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

internal class HandBookTab : GridProxyAbstract<int>
{
	private class EHandBookTabDefine
	{
		public const int Sprite = 0;

		public const int Toggle = 1;

		public const int RedDotItem = 2;
	}

	private int CurrentType;

	public Action<UUIExtendToggle, int>? OnClickCallBack;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUISprite)),
			(1, typeof(UUIExtendToggle)),
			(2, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (1, new Action<EToggleState>(OnToggleClick)) };
	}

	public override void Refresh(int data, bool isSelected, int gridIndex)
	{
		if (data == 0)
		{
			string resourcePath = UiResourceConfig.Instance.GetResourcePath("WeaponHandBookTabSprite");
			SetSpriteByPath(resourcePath, GetSprite(0), setSize: false, null, (bool _) =>
			{
				//IL_000c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0011: Unknown result type (might be due to invalid IL or missing references)
				UActorComponent componentByClass = ((UActorComponent)GetSprite(0)).GetOwner().GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIExtendToggleSpriteTransition.StaticClass()));
				((UUIExtendToggleSpriteTransition)((componentByClass is UUIExtendToggleSpriteTransition) ? componentByClass : null)).SetAllStateSprite(((UUISpriteBase)GetSprite(0)).GetSprite());
			});
		}
		if (data == 1)
		{
			string resourcePath2 = UiResourceConfig.Instance.GetResourcePath("WeaponSkinHandBookTabSprite");
			SetSpriteByPath(resourcePath2, GetSprite(0), setSize: false, null, (bool _) =>
			{
				//IL_000c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0011: Unknown result type (might be due to invalid IL or missing references)
				UActorComponent componentByClass = ((UActorComponent)GetSprite(0)).GetOwner().GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIExtendToggleSpriteTransition.StaticClass()));
				((UUIExtendToggleSpriteTransition)((componentByClass is UUIExtendToggleSpriteTransition) ? componentByClass : null)).SetAllStateSprite(((UUISpriteBase)GetSprite(0)).GetSprite());
			});
		}
		CurrentType = data;
	}

	private void OnToggleClick(EToggleState toggleState)
	{
		OnClickCallBack?.Invoke(GetExtendToggle(1), CurrentType);
	}

	public void SelectToggle()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		GetExtendToggle(1).SetToggleState((EToggleState)1, true, false, false);
	}
}
