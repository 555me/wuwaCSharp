using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class BabelTowerDesRightItem : UiPanelBase
{
	private class EComponentDefine
	{
		public const int ItemNumText = 0;

		public const int EmptyTextTips = 1;

		public const int LoopScrollView = 2;

		public const int BuffInfoItem = 3;

		public const int BuffLevelTextArt = 4;

		public const int TexBgColor = 5;

		public const int TxtDiffTitle = 6;

		public const int TxtBestStar = 7;

		public const int BtnConfirmB = 8;

		public const int BottomTips = 9;

		public const int TxtTipInfo = 10;
	}

	public Action? OnClickGoBtn;

	public Action<int>? OnBuffClick;

	private GenericScrollViewNew<DesRightBuffGridItem, int>? BuffScrollView;

	private Dictionary<int, int> MonstMaxLifeAddRatioMap = new Dictionary<int, int>();

	public void SetLevelId(int levelId)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigBabelTowerLevelById.GetConfig(levelId, true);
		if (config.HasValue)
		{
			BabelTowerLevel valueOrDefault = config.GetValueOrDefault();
			MonstMaxLifeAddRatioMap = new Dictionary<int, int>();
			for (int i = 0; i < valueOrDefault.MonstMaxLifeAddRatioLength; i++)
			{
				Nullable val = valueOrDefault.MonstMaxLifeAddRatio(i);
				if (val.HasValue)
				{
					DicIntInt valueOrDefault2 = val.GetValueOrDefault();
					MonstMaxLifeAddRatioMap[valueOrDefault2.Key] = valueOrDefault2.Value;
				}
			}
		}
		else
		{
			MonstMaxLifeAddRatioMap = new Dictionary<int, int>();
		}
		if (MonstMaxLifeAddRatioMap.Count <= 0)
		{
			UUIItem? item = GetItem(9);
			if (item != null)
			{
				item.SetUIActive(false);
			}
		}
	}

	protected override void OnRegisterComponent()
	{
		int num = 11;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIArtText));
		num2++;
		span[num2] = (5, typeof(UUITexture));
		num2++;
		span[num2] = (6, typeof(UUIText));
		num2++;
		span[num2] = (7, typeof(UUIText));
		num2++;
		span[num2] = (8, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (8, new Action(OnClickGoBtnHandler));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		UUIScrollViewWithScrollbarComponent? scrollViewWithScrollbar = GetScrollViewWithScrollbar(2);
		Func<DesRightBuffGridItem> gridProxyCreateFunction = InitBuffItem;
		AActor owner = ((UActorComponent)GetItem(3)).GetOwner();
		BuffScrollView = new GenericScrollViewNew<DesRightBuffGridItem, int>(scrollViewWithScrollbar, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
	}

	private DesRightBuffGridItem InitBuffItem()
	{
		return new DesRightBuffGridItem
		{
			SkipDestroyActor = true,
			OnClickCallBack = (int deTermId) =>
			{
				OnBuffClick?.Invoke(deTermId);
			}
		};
	}

	public void RefreshBuffList(int scrollToDeTermId = 0)
	{
		List<int> list = BuildDeTermIdList();
		BuffScrollView?.RefreshByData(list, () =>
		{
			if (scrollToDeTermId > 0)
			{
				foreach (DesRightBuffGridItem item2 in BuffScrollView.GetScrollItemList())
				{
					if (item2.DeTermId == scrollToDeTermId)
					{
						BuffScrollView.LateScrollTo(item2.GetRootItem(), () =>
						{
							item2.PlayStartSequence();
						});
						break;
					}
				}
			}
		});
		int count = list.Count;
		SetDeBuffItemNum(count);
		UUIItem? item = GetItem(1);
		if (item != null)
		{
			item.SetUIActive(list.Count <= 0);
		}
		UpdateTipInfo(list);
	}

	private void UpdateTipInfo(List<int> deTermIdList)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		if (deTermIdList.Count <= 0)
		{
			SetTipInfoText("");
			return;
		}
		int num = 0;
		foreach (int deTermId in deTermIdList)
		{
			Nullable config = ConfigBabelTowerDeTermById.GetConfig(deTermId, true);
			if (config.HasValue)
			{
				BabelTowerDeTerm valueOrDefault = config.GetValueOrDefault();
				num += valueOrDefault.Star;
			}
		}
		int? ratioValue = GetRatioValue(num);
		if (ratioValue.HasValue)
		{
			SetTipInfoText(((float)ratioValue.Value / 100f + 100f).ToString() ?? "");
		}
		else
		{
			SetTipInfoText("");
		}
	}

	private int? GetRatioValue(int starNum)
	{
		if (MonstMaxLifeAddRatioMap.TryGetValue(starNum, out var value))
		{
			return value;
		}
		int num = int.MinValue;
		foreach (int key in MonstMaxLifeAddRatioMap.Keys)
		{
			if (key > num)
			{
				num = key;
			}
		}
		if (num != int.MinValue && starNum > num)
		{
			return MonstMaxLifeAddRatioMap[num];
		}
		return null;
	}

	private void SetTipInfoText(string text)
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(10), "Babelstar_xueliang", new _003C_003Ez__ReadOnlySingleElementList<object>(text));
	}

	public void ScrollToDeTerm(int deTermId)
	{
		if (BuffScrollView != null && deTermId != 0)
		{
			int num = BuildDeTermIdList().IndexOf(deTermId);
			if (num >= 0)
			{
				BuffScrollView.ScrollToTopByIndex(num);
			}
		}
	}

	private List<int> BuildDeTermIdList()
	{
		Dictionary<int, IBabelTowerSelectInfo> map = BabelTowerModel.Instance.DeTermSelectInfo;
		List<int> list = new List<int>();
		foreach (KeyValuePair<int, IBabelTowerSelectInfo> item in map)
		{
			int key = item.Key;
			IBabelTowerSelectInfo value = item.Value;
			if (key != 0 && (value.State == EBabelTowerDeTermState.Select || value.State == EBabelTowerDeTermState.StaticSelect))
			{
				list.Add(key);
			}
		}
		list.Sort((int a, int b) =>
		{
			IBabelTowerSelectInfo valueOrDefault = map.GetValueOrDefault(a);
			IBabelTowerSelectInfo valueOrDefault2 = map.GetValueOrDefault(b);
			return (valueOrDefault != null && valueOrDefault2 != null) ? (valueOrDefault2.SelectIndex - valueOrDefault.SelectIndex) : 0;
		});
		return list;
	}

	public void SetStarNum(int starNum)
	{
		UUIArtText artText = GetArtText(4);
		if (artText != null)
		{
			artText.SetText(((starNum < 10) ? "0" : "") + starNum);
		}
	}

	public void SetMaxRecordText(int starNum)
	{
		UUIText text = GetText(7);
		if (text != null)
		{
			text.SetText(starNum.ToString() ?? "", true);
		}
	}

	public void SetColorBg(FColor color)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		UUITexture? texture = GetTexture(5);
		if (texture != null)
		{
			((UUIItem)texture).SetColor(color);
		}
	}

	public void SetDifficultyText(string textKey)
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(6), textKey);
	}

	private void SetDeBuffItemNum(int count)
	{
		UUIText text = GetText(0);
		if (text != null)
		{
			LguiUtil.Instance.SetLocalTextNew(text, "BabelLoad_Quantity", new _003C_003Ez__ReadOnlySingleElementList<object>(count));
		}
	}

	private void OnClickGoBtnHandler()
	{
		OnClickGoBtn?.Invoke();
	}
}
