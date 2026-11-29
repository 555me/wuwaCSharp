using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.PhantomArena.Prepare.Entrance;

public class EntranceGymItem : GymItemBase
{
	private class EComponent
	{
		public const int BtnLevel = 0;

		public const int TextName = 1;

		public const int LayoutStar = 2;

		public const int ItemStar = 3;

		public const int SpriteBg = 4;

		public const int SpriteBgLock = 5;

		public const int SpriteIcon = 6;

		public const int SpriteLock = 7;

		public const int SpriteLight = 8;

		public const int SpriteGray = 9;

		public const int SpriteRoman = 10;

		public const int PanelUnlock = 11;

		public const int ItemRedDot = 12;
	}

	private GenericLayout<GymStarItem, GymChallengeData>? LayoutStar;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIButtonComponent)),
			(1, typeof(UUIText)),
			(2, typeof(UUIHorizontalLayout)),
			(3, typeof(UUIItem)),
			(4, typeof(UUISprite)),
			(5, typeof(UUISprite)),
			(6, typeof(UUISprite)),
			(7, typeof(UUISprite)),
			(8, typeof(UUISprite)),
			(9, typeof(UUISprite)),
			(10, typeof(UUISprite)),
			(11, typeof(UUIItem)),
			(12, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action(OnClickLevel)) };
	}

	protected override void OnStart()
	{
		SequencePlayer = new UiSequencePlayer(RootItem);
		LayoutStar = new GenericLayout<GymStarItem, GymChallengeData>((UUILayoutBase)(object)GetHorizontalLayout(2), CreateStarItem);
		((UUISelectableComponent)GetButton(0)).SetSelectionState((EUISelectableSelectionState)0);
		((UUISelectableComponent)GetButton(0)).FocusListenerDelegate.Bind((Action)OnFocus);
	}

	private GymStarItem CreateStarItem()
	{
		return new GymStarItem();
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
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		if (Level < 0)
		{
			return;
		}
		PhantomArenaModel instance = PhantomArenaModel.Instance;
		bool flag = instance.IsGymLock(Level, ActivityId) || !instance.IsGymUnlockChecked(Level, ActivityId);
		Nullable phantomBattleGymConfigByLevel = instance.GetPhantomBattleGymConfigByLevel(Level, ActivityId);
		if (phantomBattleGymConfigByLevel.HasValue)
		{
			((UUIItem)GetSprite(4)).SetUIActive(!flag);
			((UUIItem)GetSprite(5)).SetUIActive(flag);
			PhantomBattleGym val = phantomBattleGymConfigByLevel.Value;
			SetSpriteByPath(val.IconBg, GetSprite(4), setSize: false);
			((UUIItem)GetSprite(7)).SetUIActive(flag);
			((UUIItem)GetSprite(8)).SetUIActive(!flag);
			((UUIItem)GetSprite(9)).SetUIActive(flag);
			GetItem(11).SetUIActive(!flag);
			string text;
			if (!flag)
			{
				val = phantomBattleGymConfigByLevel.Value;
				text = val.Icon;
			}
			else
			{
				val = phantomBattleGymConfigByLevel.Value;
				text = val.IconLock;
			}
			string path = text;
			SetSpriteByPath(path, GetSprite(6), setSize: false);
			val = phantomBattleGymConfigByLevel.Value;
			SetSpriteByPath(val.IconRoman, GetSprite(10), setSize: false);
			LguiUtil instance2 = LguiUtil.Instance;
			UUIText? text2 = GetText(1);
			object textStringId;
			if (!phantomBattleGymConfigByLevel.HasValue)
			{
				textStringId = null;
			}
			else
			{
				val = phantomBattleGymConfigByLevel.GetValueOrDefault();
				textStringId = val.Name;
			}
			instance2.TrySetLocalTextNew(text2, (string?)textStringId);
			List<GymChallengeData> challengeStateListByGymLevel = instance.GetChallengeStateListByGymLevel(Level, ActivityId);
			LayoutStar.RefreshByData(challengeStateListByGymLevel);
			LayoutStar.SetActive(!flag);
			RefreshRedDot();
		}
	}

	public override void RefreshRedDot()
	{
		GetItem(12).SetUIActive(GetRedDotState());
	}
}
