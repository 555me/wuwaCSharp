using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.AutoAttach;
using UnrealEngine;

namespace CSharpScript.Game.Module.PhantomArena.Prepare.Entrance;

public class MasterLevelItem : AutoAttachItem<MasterLevelData>, IStaticVariableResetter
{
	private class EComponent
	{
		public const int PanelAnchor = 0;

		public const int SpriteBarBg = 1;

		public const int SpriteBar = 2;

		public const int SpriteStar = 3;

		public const int SpriteStarBg = 4;

		public const int BtnMain = 5;

		public const int IconBg1 = 6;

		public const int IconBg2 = 7;

		public const int IconBg4 = 8;

		public const int TextLv = 9;

		public const int TextLevel = 10;

		public const int TextLevelGray = 11;

		public const int IconNormal = 12;

		public const int IconSelect = 13;

		public const int PanelSelect = 14;

		public const int IconBg3 = 15;

		public const int ItemRedDot = 16;
	}

	private MasterLevelData? Data;

	public int ActivityId;

	public Action<int, MasterLevelItem>? CallbackOnSelect;

	public static UCurveFloat? ScaleCurve;

	public static UCurveFloat? AlphaCurve;

	private LevelSequencePlayer? LevelSequencePlayer;

	static MasterLevelItem()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		ScaleCurve = null;
		AlphaCurve = null;
	}

	public static void ResetStaticDefaultValue()
	{
		ScaleCurve = null;
		AlphaCurve = null;
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUISprite)),
			(2, typeof(UUISprite)),
			(3, typeof(UUISprite)),
			(4, typeof(UUISprite)),
			(5, typeof(UUIButtonComponent)),
			(6, typeof(UUITexture)),
			(7, typeof(UUITexture)),
			(8, typeof(UUITexture)),
			(9, typeof(UUIText)),
			(10, typeof(UUIText)),
			(11, typeof(UUIText)),
			(12, typeof(UUITexture)),
			(13, typeof(UUITexture)),
			(14, typeof(UUIItem)),
			(15, typeof(UUITexture)),
			(16, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (5, new Action(SelectItem)) };
	}

	protected override void OnRefreshItem(MasterLevelData? data)
	{
		if (data != null)
		{
			Data = data;
			if (LevelSequencePlayer == null)
			{
				LevelSequencePlayer = new LevelSequencePlayer(RootItem);
			}
			Refresh(data);
		}
	}

	private void Refresh(MasterLevelData data)
	{
		int level = data.Level;
		int masterLevelMax = PhantomArenaModel.Instance.GetMasterLevelMax(ActivityId);
		GetText(10).SetText(level.ToString(), true);
		GetText(11).SetText(level.ToString(), true);
		bool flag = PhantomArenaModel.Instance.GetMasterLevel(ActivityId) < level;
		((UUIItem)GetSprite(3)).SetUIActive(!flag);
		((UUIItem)GetText(10)).SetUIActive(!flag);
		((UUIItem)GetText(11)).SetUIActive(flag);
		((UUIItem)GetTexture(15)).SetUIActive(!flag);
		((UUIItem)GetTexture(8)).SetUIActive(!flag);
		((UUIBatchGeometryRenderable)GetTexture(7)).SetIsGray(flag);
		GetItem(14).SetUIActive(!flag);
		bool flag2 = PhantomArenaModel.Instance.GetMasterLevelRewardList(level, ActivityId).Count == 0;
		bool masterLevelRewardIfTaken = PhantomArenaModel.Instance.GetMasterLevelRewardIfTaken(level, ActivityId);
		bool masterLevelRewardCanTake = PhantomArenaModel.Instance.GetMasterLevelRewardCanTake(level, ActivityId);
		GetItem(16).SetUIActive((!masterLevelRewardIfTaken & masterLevelRewardCanTake) && !flag2);
		((UUIItem)GetSprite(1)).SetUIActive(level < masterLevelMax);
		((UUIItem)GetSprite(2)).SetUIActive(level < masterLevelMax);
		if (!data.IsMax)
		{
			int masterExpNow = PhantomArenaModel.Instance.GetMasterExpNow(ActivityId);
			GetSprite(2).SetFillAmount((float)(masterExpNow - data.ExpLevel) / (float)data.ExpNext);
		}
	}

	private void SelectItem()
	{
		if (CallbackOnSelect != null && Data != null)
		{
			CallbackOnSelect(Data.Level, this);
		}
	}

	public override void OnSelect()
	{
		SelectItem();
	}

	protected override void OnUnSelect()
	{
	}

	protected override void OnMoveItem()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		float currentMovePercentage = GetCurrentMovePercentage();
		float floatValue = ScaleCurve.GetFloatValue(currentMovePercentage);
		GetItem(0).SetUIItemScale(new FVector(floatValue, floatValue, 1f));
		UUIItem? item = GetItem(16);
		if (item != null)
		{
			item.SetUIItemScale(new FVector(1f / floatValue, 1f / floatValue, 1f));
		}
		float floatValue2 = AlphaCurve.GetFloatValue(currentMovePercentage);
		GetItem(14).SetAlpha(floatValue2);
	}

	public MasterLevelItem()
		: base((AActor?)null)
	{
	}
}
