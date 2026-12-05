using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl;

public class DangoBrawlHandBookItem : SyncGridProxyAbstract<DangoBrawlHandBookItemData>
{
	private enum EHandBookItemComponent
	{
		SprFrameSelect,
		TexQuality,
		TexIcon,
		TxtName,
		GridContent,
		SprGrid,
		UnlockItem,
		TogItem,
		NewItem,
		CostItem,
		UniqueWeaponItem
	}

	private DangoBrawlHandBookItemData? ItemData;

	private LevelSequencePlayer? SeqPlayer;

	private bool? SeqIsLocked;

	private readonly List<UUIItem> BlurGridPool = new List<UUIItem>();

	public Action<DangoBrawlHandBookItemData>? OnClickCb;

	public Action<int>? OnUnlockAnimPlayed;

	public Func<int, bool>? IsSelected = (int _) => false;

	protected override void OnRegisterComponent()
	{
		int num = 9;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUITexture));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUISprite));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (7, new Action<EToggleState>(OnToggleClick));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		SeqPlayer = new LevelSequencePlayer(RootItem);
		UUISprite? sprite = GetSprite(5);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(false);
		}
	}

	protected override void OnBeforeDestroy()
	{
		SeqPlayer?.Clear();
		SeqPlayer = null;
		BlurGridPool.Clear();
	}

	public override void Refresh(DangoBrawlHandBookItemData data)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0201: Unknown result type (might be due to invalid IL or missing references)
		ItemData = data;
		Nullable itemQualityConfigById = DangoBrawlConfig.Instance.GetItemQualityConfigById(data.ItemQuality);
		DangoBrawlItemQuality value = itemQualityConfigById.Value;
		SetTextureByPath(value.HandBookItemIcon, GetTexture(1));
		UUITexture texture = GetTexture(2);
		SetTextureByPath(data.ItemIcon, texture);
		Nullable dangoBrawlItemById = DangoBrawlConfig.Instance.GetDangoBrawlItemById(data.ItemId);
		if (dangoBrawlItemById.HasValue)
		{
			DangoBrawlItem value2 = dangoBrawlItemById.Value;
			float iconHandBookScale = value2.IconHandBookScale;
			((USceneComponent)texture).SetRelativeScale3D(new FVector(iconHandBookScale, iconHandBookScale, iconHandBookScale));
			value2 = dangoBrawlItemById.Value;
			bool isSpeItem = value2.IsSpeItem;
			UUIItem? item = GetItem(10);
			if (item != null)
			{
				item.SetUIActive(isSpeItem);
			}
		}
		LguiUtil.Instance.SetLocalTextNew(GetText(3), data.ItemName);
		UUIItem? item2 = GetItem(6);
		bool flag = !data.IsUnlocked;
		bool valueOrDefault = data.IsNew == true;
		if (item2 != null)
		{
			item2.SetUIActive(flag | valueOrDefault);
		}
		string sequenceName = (flag ? "Lock" : "Unlock");
		if (valueOrDefault)
		{
			SeqPlayer?.PlayOrReplaySequenceByName(sequenceName);
			SeqIsLocked = flag;
			data.IsNew = false;
			OnUnlockAnimPlayed?.Invoke(data.ItemId);
		}
		else if (SeqIsLocked.HasValue && SeqIsLocked != flag)
		{
			SeqPlayer?.PlayOrReplaySequenceByName(sequenceName);
			SeqPlayer?.EndSequenceLastFrame(sequenceName);
			SeqIsLocked = flag;
		}
		EToggleState val = (EToggleState)(IsSelected(data.ItemId) ? 1 : 0);
		UUIExtendToggle? extendToggle = GetExtendToggle(7);
		if (extendToggle != null)
		{
			extendToggle.SetToggleStateForce(val, false, false, false);
		}
		PanelPos[] posList = DangoBrawlUtil.RotatePanelPosList(data.ItemId, EDangoBrawlRotate.Direction0);
		RefreshBlurGrids(posList);
	}

	private void RefreshBlurGrids(PanelPos[] posList)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		UUISprite sprite = GetSprite(5);
		UUIItem item = GetItem(4);
		if (sprite == null || item == null)
		{
			return;
		}
		float height = ((UUIItem)sprite).GetHeight();
		FVector relativeLocation = ((USceneComponent)sprite).RelativeLocation;
		(int MinRow, int MinCol, int MaxRow, int MaxCol) panelPosBound = DangoBrawlUtil.GetPanelPosBound(posList);
		int item2 = panelPosBound.MinCol;
		int item3 = panelPosBound.MaxRow;
		FVector val = new FVector((float)(-item2) * height, (float)item3 * height, 0f);
		((UUIItem)sprite).SetUIActive(false);
		for (int i = 0; i < posList.Length; i++)
		{
			PanelPos panelPos = posList[i];
			FVector val2 = new FVector((float)panelPos.ColIndex * height, (float)(-panelPos.RowIndex) * height, 0f);
			FVector val3 = (ref relativeLocation) + (ref val2);
			FVector uIRelativeLocation = (ref val3) + (ref val);
			UUIItem val4 = ((i < BlurGridPool.Count) ? BlurGridPool[i] : null);
			if (val4 == null)
			{
				val4 = LguiUtil.Instance.CopyItem((UUIItem)(object)sprite, (USceneComponent?)(object)item);
				BlurGridPool.Add(val4);
			}
			val4.SetUIActive(true);
			val4.SetUIRelativeLocation(uIRelativeLocation);
		}
		for (int j = posList.Length; j < BlurGridPool.Count; j++)
		{
			BlurGridPool[j].SetUIActive(false);
		}
	}

	private void OnToggleClick(EToggleState state)
	{
		if (ItemData != null)
		{
			OnClickCb?.Invoke(ItemData);
		}
	}

	public UUIItem? GetNavigationItem()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle? extendToggle = GetExtendToggle(7);
		if (extendToggle == null)
		{
			return null;
		}
		return ((ULGUIBehaviour)extendToggle).RootUIComp.Get();
	}
}
