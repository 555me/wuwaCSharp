using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.PhantomArena.Prepare.Entrance;

public class EntranceGymRepeatItem : GymItemBase
{
	private class EComponentRepeat
	{
		public const int BtnLevel = 0;

		public const int TextName = 1;

		public const int LayoutStar = 2;

		public const int ItemStar = 3;

		public const int SpriteBg = 4;

		public const int TextureBgLock = 5;

		public const int IconMain = 6;

		public const int SpriteLock = 7;

		public const int SpriteLight = 8;

		public const int SpriteGray = 9;

		public const int SpriteRoman = 10;

		public const int TextNameLock = 11;

		public const int ItemRedDot = 12;
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIButtonComponent)),
			(1, typeof(UUIText)),
			(2, typeof(UUIHorizontalLayout)),
			(3, typeof(UUIItem)),
			(4, typeof(UUISprite)),
			(5, typeof(UUITexture)),
			(6, typeof(UUITexture)),
			(7, typeof(UUISprite)),
			(8, typeof(UUISprite)),
			(9, typeof(UUISprite)),
			(10, typeof(UUISprite)),
			(11, typeof(UUIText)),
			(12, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action(OnClickLevel)) };
	}

	protected override void OnStart()
	{
		SequencePlayer = new UiSequencePlayer(RootItem);
		((UUISelectableComponent)GetButton(0)).FocusListenerDelegate.Bind((Action)OnFocus);
	}

	protected override void OnBeforeShow()
	{
		UUIButtonComponent? button = GetButton(0);
		button.OnPointEnterCallBack.Bind((Action)OnHover);
		button.OnPointExitCallBack.Bind((Action)OnUnHover);
		Refresh();
	}

	public override void Refresh()
	{
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		if (Level >= 0)
		{
			PhantomArenaModel instance = PhantomArenaModel.Instance;
			bool flag = instance.IsGymLock(Level, ActivityId) || !instance.IsGymUnlockChecked(Level, ActivityId);
			Nullable phantomBattleGymConfigByLevel = instance.GetPhantomBattleGymConfigByLevel(Level, ActivityId);
			((UUIItem)GetSprite(4)).SetUIActive(!flag);
			((UUIItem)GetTexture(5)).SetUIActive(flag);
			((UUIItem)GetTexture(6)).SetUIActive(!flag);
			((UUIItem)GetSprite(7)).SetUIActive(flag);
			((UUIItem)GetSprite(8)).SetUIActive(!flag);
			((UUIItem)GetSprite(9)).SetUIActive(flag);
			LguiUtil instance2 = LguiUtil.Instance;
			UUIText? text = GetText(1);
			object textStringId;
			PhantomBattleGym valueOrDefault;
			if (!phantomBattleGymConfigByLevel.HasValue)
			{
				textStringId = null;
			}
			else
			{
				valueOrDefault = phantomBattleGymConfigByLevel.GetValueOrDefault();
				textStringId = valueOrDefault.Name;
			}
			instance2.TrySetLocalTextNew(text, (string?)textStringId);
			LguiUtil instance3 = LguiUtil.Instance;
			UUIText? text2 = GetText(11);
			object textStringId2;
			if (!phantomBattleGymConfigByLevel.HasValue)
			{
				textStringId2 = null;
			}
			else
			{
				valueOrDefault = phantomBattleGymConfigByLevel.GetValueOrDefault();
				textStringId2 = valueOrDefault.Name;
			}
			instance3.TrySetLocalTextNew(text2, (string?)textStringId2);
			RefreshRedDot();
		}
	}

	public override void RefreshRedDot()
	{
		GetItem(12).SetUIActive(GetRedDotState());
	}
}
