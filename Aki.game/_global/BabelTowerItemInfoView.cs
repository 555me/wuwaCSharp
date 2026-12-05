using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class BabelTowerItemInfoView : UiViewBase
{
	private class EComponentDefine
	{
		public const int BackBtn = 0;

		public const int DeTermItem = 1;

		public const int BuffItem = 2;

		public const int DeTermTexture = 3;

		public const int DeTermStarText = 4;

		public const int BuffTexture = 5;

		public const int TitleText = 6;

		public const int DesText = 7;

		public const int JumpToItem = 8;

		public const int JumpToScrollView = 9;

		public const int JumpToBtn = 10;

		public const int NameSprite = 11;

		public const int NameText = 12;

		public const int ExitBtn = 13;
	}

	private IBabelTowerItemInfoViewInfo? Data;

	private GenericScrollViewNew<JumpToItem, IJumpToItemData>? ScrollView;

	public BabelTowerItemInfoView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 14;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUITexture));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUITexture));
		num2++;
		span[num2] = (6, typeof(UUIText));
		num2++;
		span[num2] = (7, typeof(UUIText));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (10, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (11, typeof(UUISprite));
		num2++;
		span[num2] = (12, typeof(UUIText));
		num2++;
		span[num2] = (13, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnClickBackBtn));
		num++;
		span2[num] = (13, new Action(OnClickBackBtn));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		ScrollView = new GenericScrollViewNew<JumpToItem, IJumpToItemData>(GetScrollViewWithScrollbar(9), InitItem);
	}

	protected override void OnBeforeShow()
	{
		IBabelTowerItemInfoViewInfo babelTowerItemInfoViewInfo = (Data = OpenParam as IBabelTowerItemInfoViewInfo);
		GetItem(1).SetUIActive(babelTowerItemInfoViewInfo.IsDeTerm);
		GetItem(2).SetUIActive(!babelTowerItemInfoViewInfo.IsDeTerm);
		if (babelTowerItemInfoViewInfo.IsDeTerm)
		{
			RefreshViewByDeTerm();
		}
		else
		{
			RefreshViewByBuff();
		}
	}

	private void RefreshViewByDeTerm()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		IBabelTowerItemInfoViewInfo data = Data;
		BabelTowerDeTerm babelTowerDeTerm = BabelTowerConfig.Instance.GetBabelTowerDeTerm(data.ConfigId);
		LguiUtil.Instance.SetLocalTextNew(GetText(12), babelTowerDeTerm.NameText);
		LguiUtil.Instance.SetLocalTextNew(GetText(7), babelTowerDeTerm.DesText);
		LguiUtil.Instance.SetLocalTextNew(GetText(6), "BabelTowerUnlockTtitleDebuff");
		UUISprite sprite = GetSprite(11);
		Nullable val = ((UUIItem)sprite).changeColor;
		((UUIItem)sprite).SetChangeColor(false, ref val);
		SetTextureByPath(babelTowerDeTerm.Texture, GetTexture(3));
		GetText(4).SetText(babelTowerDeTerm.Star.ToString() ?? "", true);
		GetItem(8).SetUIActive(data.ShowWays);
		if (!data.ShowWays)
		{
			return;
		}
		List<IJumpToItemData> list = new List<IJumpToItemData>();
		BabelTowerData babelTowerData = BabelTowerController.Instance.GetBabelTowerData();
		for (int i = 0; i < babelTowerDeTerm.DifficultPreLevelStarLength; i++)
		{
			Nullable val2 = babelTowerDeTerm.DifficultPreLevelStar(i);
			if (val2.HasValue)
			{
				DicIntInt value = val2.Value;
				int key = value.Key;
				value = val2.Value;
				int value2 = value.Value;
				double serverTimeStamp = TimeUtil.Instance.GetServerTimeStamp();
				BabelTowerLevel babelTowerLevelConfig = BabelTowerConfig.Instance.GetBabelTowerLevelConfig(key);
				(babelTowerLevelConfig.IsDifficult ? babelTowerData.HardLevelDataMap : babelTowerData.NormalLevelDataMap).TryGetValue(key, out BabelActivityLevelInfo value3);
				long num = MathUtils.Instance.LongToNumber((value3 != null) ? value3.UnlockTime : 0);
				bool isUnlock = num <= 0 || (double)num <= serverTimeStamp;
				list.Add(new JumpToItemData
				{
					LevelId = key,
					Done = (value3 != null && value3.IsFinished && ((value3 != null) ? value3.MaxPassStar : 0) >= value2),
					IsUnlock = isUnlock,
					StarNumber = value2
				});
			}
		}
		ScrollView?.RefreshByData(list);
	}

	private void RefreshViewByBuff()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		IBabelTowerItemInfoViewInfo data = Data;
		BabelTowerBuff babelTowerBuff = BabelTowerConfig.Instance.GetBabelTowerBuff(data.ConfigId);
		LguiUtil.Instance.SetLocalTextNew(GetText(12), babelTowerBuff.NameText);
		LguiUtil.Instance.SetLocalTextNew(GetText(7), babelTowerBuff.DesText);
		LguiUtil.Instance.SetLocalTextNew(GetText(6), "BabelTowerUnlockTtitlebuff");
		UUISprite sprite = GetSprite(11);
		Nullable val = ((UUIItem)sprite).changeColor;
		((UUIItem)sprite).SetChangeColor(true, ref val);
		SetTextureByPath(babelTowerBuff.Texture, GetTexture(5));
		GetItem(8).SetUIActive(data.ShowWays);
		if (!data.ShowWays)
		{
			return;
		}
		List<IJumpToItemData> list = new List<IJumpToItemData>();
		BabelTowerData babelTowerData = BabelTowerController.Instance.GetBabelTowerData();
		for (int i = 0; i < babelTowerBuff.DifficultPreLevelStarLength; i++)
		{
			Nullable val2 = babelTowerBuff.DifficultPreLevelStar(i);
			if (val2.HasValue)
			{
				DicIntInt value = val2.Value;
				int key = value.Key;
				value = val2.Value;
				int value2 = value.Value;
				double serverTimeStamp = TimeUtil.Instance.GetServerTimeStamp();
				BabelTowerLevel babelTowerLevelConfig = BabelTowerConfig.Instance.GetBabelTowerLevelConfig(key);
				(babelTowerLevelConfig.IsDifficult ? babelTowerData.HardLevelDataMap : babelTowerData.NormalLevelDataMap).TryGetValue(key, out BabelActivityLevelInfo value3);
				long num = MathUtils.Instance.LongToNumber((value3 != null) ? value3.UnlockTime : 0);
				bool isUnlock = num <= 0 || (double)num <= serverTimeStamp;
				list.Add(new JumpToItemData
				{
					LevelId = key,
					Done = (value3 != null && value3.IsFinished && ((value3 != null) ? value3.MaxPassStar : 0) >= value2),
					IsUnlock = isUnlock,
					StarNumber = value2
				});
			}
		}
		ScrollView?.RefreshByData(list);
	}

	private void OnClickBackBtn()
	{
		CloseMe();
	}

	private void OnClickJumpTo(int levelId)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		CloseMe();
		BabelTowerModel.Instance.LevelChoseHandle = levelId;
		BabelTowerLevel babelTowerLevelConfig = BabelTowerConfig.Instance.GetBabelTowerLevelConfig(levelId);
		if (babelTowerLevelConfig.IsDifficult)
		{
			if (UiManager.Instance.IsViewHide(EUiViewName.BabelTowerHardLevelChoseView))
			{
				UiManager.Instance.NormalResetToView(EUiViewName.BabelTowerHardLevelChoseView);
				return;
			}
			UiManager.Instance.NormalResetToView(EUiViewName.BabelTowerMainView, (bool _) =>
			{
				UiManager.Instance.OpenView(EUiViewName.BabelTowerHardLevelChoseView);
			});
		}
		else if (UiManager.Instance.IsViewHide(EUiViewName.BabelTowerNormalLevelChoseView))
		{
			UiManager.Instance.NormalResetToView(EUiViewName.BabelTowerNormalLevelChoseView);
		}
		else
		{
			UiManager.Instance.NormalResetToView(EUiViewName.BabelTowerMainView, (bool _) =>
			{
				UiManager.Instance.OpenView(EUiViewName.BabelTowerNormalLevelChoseView);
			});
		}
	}

	private JumpToItem InitItem()
	{
		return new JumpToItem
		{
			OnClickButtonCallBack = OnClickJumpTo
		};
	}
}
