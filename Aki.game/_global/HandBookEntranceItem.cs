using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class HandBookEntranceItem : GridProxyAbstract<HandBookEntrance>
{
	private class EHandBookEntranceItemDefine
	{
		public const int NameText = 0;

		public const int Texture = 1;

		public const int CollectCountText = 2;

		public const int Button = 3;

		public const int RedDotItem = 4;

		public const int NewCollectCountText = 5;
	}

	private Nullable HandBookEntrance;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUITexture)),
			(2, typeof(UUIText)),
			(3, typeof(UUIButtonComponent)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIText))
		};
		BtnBindInfo = new List<(int, Delegate)> { (3, new Action(OnButtonClicked)) };
	}

	protected override void OnStart()
	{
	}

	public override void Refresh(HandBookEntrance handBookEntrance, bool isSelected, int gridIndex)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		HandBookEntrance = handBookEntrance;
		UUIText? text = GetText(0);
		HandBookEntrance value = HandBookEntrance.Value;
		text.ShowTextNew(value.Name);
		SetTextureByPath(handBookEntrance.Texture, GetTexture(1));
		RefreshRedDot();
		RefreshCollectProgress();
	}

	public void RefreshRedDot()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		if (HandBookEntrance.HasValue)
		{
			HandBookModel instance = HandBookModel.Instance;
			HandBookEntrance value = HandBookEntrance.Value;
			bool uIActive = instance.IsShowRedDot((EHandBookTabType)value.Id);
			UUIItem item = GetItem(4);
			if (item != null)
			{
				item.SetUIActive(uIActive);
			}
		}
	}

	public void RefreshCollectProgress()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		HandBookController instance = HandBookController.Instance;
		HandBookEntrance value = HandBookEntrance.Value;
		int[] collectProgress = instance.GetCollectProgress((EHandBookTabType)value.Id);
		value = HandBookEntrance.Value;
		if (value.Id == 3)
		{
			UUIText? text = GetText(5);
			if (text != null)
			{
				text.SetText(collectProgress[0].ToString(), true);
			}
		}
		else
		{
			LguiUtil.Instance.SetLocalText(GetText(5), "CollectProgress", new _003C_003Ez__ReadOnlyArray<object>(new object[2]
			{
				collectProgress[0],
				collectProgress[1]
			}));
		}
	}

	private void OnButtonClicked()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		HandBookEntrance value = HandBookEntrance.Value;
		switch ((EHandBookTabType)value.Id)
		{
		case EHandBookTabType.Monster:
			UiManager.Instance.OpenView(EUiViewName.MonsterHandBookView);
			return;
		case EHandBookTabType.Phantom:
			UiManager.Instance.OpenView(EUiViewName.PhantomHandBookView);
			return;
		case EHandBookTabType.Geography:
			UiManager.Instance.OpenView(EUiViewName.GeographyHandBookView);
			return;
		case EHandBookTabType.Weapon:
			UiManager.Instance.OpenView(EUiViewName.WeaponHandBookView);
			return;
		case EHandBookTabType.Animal:
			UiManager.Instance.OpenView(EUiViewName.AnimalHandBookView);
			return;
		case EHandBookTabType.Item:
			UiManager.Instance.OpenView(EUiViewName.ItemHandBookView);
			return;
		case EHandBookTabType.Chip:
			UiManager.Instance.OpenView(EUiViewName.ChipHandBookView);
			return;
		case EHandBookTabType.Quest:
			UiManager.Instance.OpenView(EUiViewName.QuestHandBookView);
			return;
		case EHandBookTabType.Role:
			UiManager.Instance.OpenView(EUiViewName.HandBookRoleView);
			return;
		case EHandBookTabType.Noun:
			UiManager.Instance.OpenView(EUiViewName.NounHandBookView);
			return;
		}
		Log instance = Log.Instance;
		value = HandBookEntrance.Value;
		(string, object) reference = ("this.HandBookEntrance.Id", value.Id);
		instance.Error((ELogModule)186, (ELogAuthor)5, "没有找到图鉴入口类型，请检查", new ReadOnlySpan<(string, object)>(in reference));
	}
}
