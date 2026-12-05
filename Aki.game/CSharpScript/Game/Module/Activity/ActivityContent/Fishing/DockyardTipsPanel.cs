using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Fishing;

public class DockyardTipsPanel : UiPanelBase, IDockyardLeftTipsInterface
{
	private class EComponentDefine
	{
		public const int TipsItem = 0;

		public const int EmptyItem = 1;

		public const int Title = 2;

		public const int Tag = 3;

		public const int TagBg = 4;

		public const int StarRoot = 5;

		public const int ContentRoot = 6;

		public const int SizeItem = 7;

		public const int CupIcon = 8;

		public const int SizeText = 9;

		public const int PriceItem = 10;

		public const int PriceText = 11;

		public const int PriceIcon = 12;

		public const int Description = 13;
	}

	protected int Id;

	protected SimpleGenericLayout StarLayout;

	private UiSequencePlayer SequencePlayer;

	protected Action<int> SellClick;

	public bool LockState { get; set; }

	protected override void OnRegisterComponent()
	{
		int num = 15;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUISprite));
		num2++;
		span[num2] = (5, typeof(UUILayoutBase));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUITexture));
		num2++;
		span[num2] = (9, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUIText));
		num2++;
		span[num2] = (12, typeof(UUITexture));
		num2++;
		span[num2] = (13, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		SequencePlayer = new UiSequencePlayer(RootItem);
		StarLayout = new SimpleGenericLayout(GetLayoutBase(5));
		UUIItem? item = GetItem(1);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		UUIItem? item2 = GetItem(0);
		if (item2 != null)
		{
			item2.SetUIActive(true);
		}
	}

	protected override void OnBeforeDestroy()
	{
		SequencePlayer.Clear();
	}

	private void RefreshQuality(bool isActive, int quality)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		((ULGUIBehaviour)GetLayoutBase(5)).RootUIComp.Get().SetUIActive(isActive);
		if (isActive)
		{
			StarLayout.RebuildLayout(quality);
		}
	}

	private void RefreshSize(bool isActive, int size, int cup)
	{
		GetItem(7).SetUIActive(isActive);
		if (isActive)
		{
			GetText(9).SetText($"{size}cm", true);
			UUITexture texture = GetTexture(8);
			string texturePathByCup = DockyardPanelUtil.GetTexturePathByCup(cup);
			bool flag = !StringUtils.IsBlank(texturePathByCup);
			((UUIItem)texture).SetUIActive(flag);
			if (flag)
			{
				SetTextureByPath(texturePathByCup, texture);
			}
		}
	}

	private void RefreshPrice(int price)
	{
		bool flag = price > 0;
		GetItem(10).SetUIActive(flag);
		if (flag)
		{
			GetText(11).SetText(price.ToString(), true);
		}
		SetItemIcon(GetTexture(12), 27);
	}

	public void Refresh(DockyardItemBlockOriginalData data)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		Id = data.IncId;
		Nullable fishingItemConfig = FishingConfig.Instance.GetFishingItemConfig(data.ItemId);
		FishingConfig instance = FishingConfig.Instance;
		FishingItem value = fishingItemConfig.Value;
		Nullable fishingTagConfig = instance.GetFishingTagConfig(value.Tech(0));
		LguiUtil instance2 = LguiUtil.Instance;
		UUIText? text = GetText(2);
		value = fishingItemConfig.Value;
		instance2.SetLocalTextNew(text, value.Name);
		LguiUtil instance3 = LguiUtil.Instance;
		UUIText? text2 = GetText(13);
		value = fishingItemConfig.Value;
		instance3.SetLocalTextNew(text2, value.Desc);
		LguiUtil instance4 = LguiUtil.Instance;
		UUIText? text3 = GetText(3);
		FishingTag value2 = fishingTagConfig.Value;
		instance4.SetLocalTextNew(text3, value2.Name);
		value2 = fishingTagConfig.Value;
		FColor color = FColor.FromHex(value2.Color);
		((UUIItem)GetSprite(4)).SetColor(color);
		value = fishingItemConfig.Value;
		bool isActive = value.Type == 1;
		RefreshQuality(isActive, data.Quality);
		RefreshSize(isActive, data.Size, data.Cup);
		RefreshPrice(data.Price);
	}

	public void SetPanelVisible(bool bVisible)
	{
		SetPanelVisible(bVisible, needAnim: true);
	}

	public void SetPanelVisible(bool bVisible, bool needAnim)
	{
		if (!LockState)
		{
			if (bVisible)
			{
				ShowTipsPanel(needAnim);
			}
			else
			{
				HideTipsPanel(needAnim);
			}
		}
	}

	private void ShowTipsPanel(bool needAnim = true)
	{
		if (needAnim)
		{
			SequencePlayer.StopCurrentSequenceByName("Hide", needEvent: false, toLastFrame: true);
			SequencePlayer.PlaySequencePurely("Show");
		}
		GetItem(0).SetUIActive(true);
		EventSystem.Instance.Emit(EEventName.FishingDockyardItemTipsShown, p1: true);
	}

	private void HideTipsPanel(bool needAnim = true)
	{
		if (needAnim)
		{
			SequencePlayer.StopCurrentSequenceByName("Show", needEvent: false, toLastFrame: true);
			SequencePlayer.PlaySequencePurely("Hide");
		}
		GetItem(0).SetUIActive(false);
		EventSystem.Instance.Emit(EEventName.FishingDockyardItemTipsShown, p1: false);
	}
}
