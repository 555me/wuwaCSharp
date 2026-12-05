using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl;

public class DangoBrawlOccupationWeaponItem : GridProxyAbstract<DangoBrawlOccupationWeaponItemData>
{
	private enum EItemComponent
	{
		TexQuality = 0,
		TexIcon = 1,
		GridContent = 2,
		SprGrid = 3,
		TogItem = 4,
		UniqueWeaponItem = 9
	}

	private DangoBrawlOccupationWeaponItemData Data;

	private readonly List<UUIItem> BlurGridPool = new List<UUIItem>();

	public Action<int, DangoBrawlOccupationWeaponItemData>? OnClickToggleBack;

	public DangoBrawlOccupationWeaponItemData ItemData => Data;

	protected override void OnRegisterComponent()
	{
		int num = 6;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUISprite));
		num2++;
		span[num2] = (4, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (4, new Action<EToggleState>(OnToggleClick));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		UUISprite? sprite = GetSprite(3);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(false);
		}
	}

	protected override void OnBeforeDestroy()
	{
		BlurGridPool.Clear();
	}

	public override void Refresh(DangoBrawlOccupationWeaponItemData data, bool isSelected, int gridIndex)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		Data = data;
		Nullable itemConfigById = DangoBrawlConfig.Instance.GetItemConfigById(data.WeaponId);
		DangoBrawlConfig instance = DangoBrawlConfig.Instance;
		DangoBrawlItem value = itemConfigById.Value;
		Nullable itemQualityConfigById = instance.GetItemQualityConfigById(value.Quality);
		DangoBrawlItemQuality value2 = itemQualityConfigById.Value;
		SetTextureByPath(value2.HandBookSmallItemIcon, GetTexture(0));
		UUITexture texture = GetTexture(1);
		value = itemConfigById.Value;
		SetTextureByPath(value.IconHandBook, texture);
		value = itemConfigById.Value;
		float iconOccupationScale = value.IconOccupationScale2;
		((USceneComponent)texture).SetRelativeScale3D(new FVector(iconOccupationScale, iconOccupationScale, iconOccupationScale));
		value = itemConfigById.Value;
		bool isSpeItem = value.IsSpeItem;
		UUIItem? item = GetItem(9);
		if (item != null)
		{
			item.SetUIActive(isSpeItem);
		}
		PanelPos[] posList = DangoBrawlUtil.RotatePanelPosList(data.WeaponId, EDangoBrawlRotate.Direction0);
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
		UUISprite sprite = GetSprite(3);
		UUIItem item = GetItem(2);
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

	public override void OnSelected(bool fireEvent)
	{
		SetToggleState(state: true);
	}

	public override void OnDeselected(bool fireEvent)
	{
		SetToggleState(state: false);
	}

	private void SetToggleState(bool state)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		EToggleState val = (EToggleState)(state ? 1 : 0);
		UUIExtendToggle? extendToggle = GetExtendToggle(4);
		if (extendToggle != null)
		{
			extendToggle.SetToggleState(val, false, false, false);
		}
	}

	private void OnToggleClick(EToggleState state)
	{
		OnClickToggleBack?.Invoke(GridIndex, Data);
	}

	public override object GetKey(DangoBrawlOccupationWeaponItemData data, int displayIndex)
	{
		return data.PanelPos;
	}
}
