using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.PhantomArena.Prepare.Entrance;

public class MatchGymItem : GridProxyAbstract<int>
{
	private class EComponent
	{
		public const int ToggleLevel = 0;

		public const int SpriteRoman = 1;

		public const int SpriteRomanSel = 2;

		public const int SpriteGate = 3;

		public const int SpriteIcon = 4;

		public const int LayoutStar = 5;

		public const int ItemStar = 6;

		public const int SpriteGateLock = 7;

		public const int SpriteLock = 8;

		public const int SpriteGray = 9;

		public const int SpriteLight = 10;

		public const int ItemRedDot = 11;
	}

	public int Level = -1;

	public int ActivityId;

	public Action<int, int, EToggleState>? CallbackOnClick;

	private GenericLayout<GymStarItem, GymChallengeData>? LayoutStar;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUISprite)),
			(2, typeof(UUISprite)),
			(3, typeof(UUISprite)),
			(4, typeof(UUISprite)),
			(5, typeof(UUIHorizontalLayout)),
			(6, typeof(UUIItem)),
			(7, typeof(UUISprite)),
			(8, typeof(UUISprite)),
			(10, typeof(UUISprite)),
			(9, typeof(UUISprite)),
			(11, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action<EToggleState>(OnClickToggle)) };
	}

	protected override void OnStart()
	{
		GetItem(11).SetUIActive(false);
		LayoutStar = new GenericLayout<GymStarItem, GymChallengeData>((UUILayoutBase)(object)GetHorizontalLayout(5), CreateStarItem);
		GetExtendToggle(0).OnUndeterminedClicked.Add((Action)OnUndeterminedClicked);
	}

	private GymStarItem CreateStarItem()
	{
		return new GymStarItem();
	}

	public override void Refresh(int gymLevel, bool isSelected, int gridIndex)
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		Level = gymLevel;
		Nullable phantomBattleGymConfigByLevel = PhantomArenaModel.Instance.GetPhantomBattleGymConfigByLevel(gymLevel, ActivityId);
		if (phantomBattleGymConfigByLevel.HasValue)
		{
			bool flag = PhantomArenaModel.Instance.IsGymLock(Level, ActivityId);
			PhantomBattleGym value;
			string text;
			if (!flag)
			{
				value = phantomBattleGymConfigByLevel.Value;
				text = value.Icon;
			}
			else
			{
				value = phantomBattleGymConfigByLevel.Value;
				text = value.IconLock;
			}
			string path = text;
			UUISprite sprite = GetSprite(4);
			SetSpriteByPath(path, sprite, setSize: false);
			bool flag2 = flag;
			Nullable val = ((UUIItem)sprite).changeColor;
			((UUIItem)sprite).SetChangeColor(flag2, ref val);
			value = phantomBattleGymConfigByLevel.Value;
			SetSpriteByPath(value.IconRoman, GetSprite(1), setSize: false);
			value = phantomBattleGymConfigByLevel.Value;
			SetSpriteByPath(value.IconRoman, GetSprite(2), setSize: false);
			value = phantomBattleGymConfigByLevel.Value;
			SetSpriteByPath(value.IconBg, GetSprite(3), setSize: false);
			SetSelected(isSelected);
			List<GymChallengeData> challengeStateListByGymLevel = PhantomArenaModel.Instance.GetChallengeStateListByGymLevel(Level, ActivityId);
			LayoutStar.RefreshByData(challengeStateListByGymLevel);
			LayoutStar.SetActive(!flag);
			RefreshRedDot();
		}
	}

	public void RefreshRedDot()
	{
		bool uIActive = Level > 0 && PhantomArenaModel.Instance.GetGymRedDotById(Level, ActivityId);
		GetItem(11).SetUIActive(uIActive);
	}

	private void SetSelected(bool isSelected)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		bool flag = PhantomArenaModel.Instance.IsGymLock(Level, ActivityId);
		EToggleState val = (EToggleState)((!flag & isSelected) ? 1 : 0);
		EToggleState val2 = (EToggleState)(flag ? 2 : ((int)val));
		GetExtendToggle(0).SetToggleState(val2, false, false, false);
		((UUIItem)GetSprite(1)).SetUIActive(!isSelected);
		((UUIItem)GetSprite(2)).SetUIActive(isSelected);
		((UUIItem)GetSprite(3)).SetUIActive(!flag && !isSelected);
		((UUIItem)GetSprite(7)).SetUIActive(flag);
		((UUIItem)GetSprite(8)).SetUIActive(flag);
		((UUIBatchGeometryRenderable)GetSprite(1)).SetIsGray(true);
	}

	public override void OnSelected(bool fireEvent)
	{
		SetSelected(isSelected: true);
	}

	public override void OnDeselected(bool fireEvent)
	{
		SetSelected(isSelected: false);
	}

	private void OnUndeterminedClicked()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		if (CallbackOnClick != null && Level > 0)
		{
			EToggleState toggleState = GetExtendToggle(0).GetToggleState();
			CallbackOnClick(Level, GridIndex, toggleState);
		}
	}

	private void OnClickToggle(EToggleState toggleState)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		if (CallbackOnClick != null && Level > 0)
		{
			EToggleState toggleState2 = GetExtendToggle(0).GetToggleState();
			CallbackOnClick(Level, GridIndex, toggleState2);
		}
	}
}
