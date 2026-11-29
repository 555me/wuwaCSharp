using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Geograph;

public class GeographLevelItem : GridProxyAbstract<ActivityGeographDefine.GeographLevelSnapshot>
{
	public Action<int>? OnClickLevelCallBack;

	public int LevelId { get; private set; }

	protected override void OnRegisterComponent()
	{
		int num = 9;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUISprite));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUISprite));
		num2++;
		span[num2] = (7, typeof(UUITexture));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action<EToggleState>(OnClickToggle));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		UUIExtendToggle extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.bLockStateOnSelect = true;
		}
	}

	public override void Refresh(ActivityGeographDefine.GeographLevelSnapshot data, bool isSelected, int gridIndex)
	{
		LevelId = data.LevelId;
		bool flag = data.State == EGeographLevelState.Locked;
		bool flag2 = data.State == EGeographLevelState.Unlock;
		bool flag3 = !flag && !flag2;
		UUIItem? item = GetItem(3);
		if (item != null)
		{
			item.SetUIActive(flag);
		}
		UUIItem? item2 = GetItem(1);
		if (item2 != null)
		{
			item2.SetUIActive(flag2);
		}
		RefreshTargetThumbnail(data, flag3);
		RefreshChapterNumber(data, flag);
		EGeographLevelState state = data.State;
		bool flag4 = (uint)(state - 4) <= 1u;
		bool uIActive = flag4;
		UUISprite? sprite = GetSprite(6);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(uIActive);
		}
		UUIItem? item3 = GetItem(5);
		if (item3 != null)
		{
			item3.SetUIActive(!flag && data.CanTakeReward);
		}
		UUIItem? item4 = GetItem(8);
		if (item4 != null)
		{
			item4.SetUIActive(!flag && (data.HasUnlockRedDot || data.CanTakeReward));
		}
		UUIItem? item5 = GetItem(4);
		if (item5 != null)
		{
			item5.SetUIActive(flag3);
		}
		SetSelectState(isSelected);
	}

	public override void Clear()
	{
		LevelId = 0;
		UUIItem? item = GetItem(8);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		UUITexture? texture = GetTexture(7);
		if (texture != null)
		{
			((UUIItem)texture).SetUIActive(false);
		}
		UUISprite? sprite = GetSprite(2);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(false);
		}
		SetSelectState(isSelected: false);
	}

	public override void OnSelected(bool fireEvent)
	{
		SetSelectState(isSelected: true);
	}

	public override void OnDeselected(bool fireEvent)
	{
		SetSelectState(isSelected: false);
	}

	private void RefreshTargetThumbnail(ActivityGeographDefine.GeographLevelSnapshot data, bool canShow)
	{
		UUITexture texture = GetTexture(7);
		if (texture == null)
		{
			return;
		}
		if (!canShow)
		{
			((UUIItem)texture).SetUIActive(false);
			return;
		}
		string targetThumbnailPath = ActivityGeographConfig.Instance.GetTargetThumbnailPath(data.LevelId);
		if (string.IsNullOrEmpty(targetThumbnailPath))
		{
			((UUIItem)texture).SetUIActive(false);
		}
		else
		{
			TrySetTextureByPath(targetThumbnailPath, texture);
		}
	}

	private void RefreshChapterNumber(ActivityGeographDefine.GeographLevelSnapshot data, bool isLocked)
	{
		UUISprite sprite = GetSprite(2);
		if (isLocked)
		{
			if (sprite != null)
			{
				((UUIItem)sprite).SetUIActive(false);
			}
		}
		else
		{
			TrySetSpriteByPath(ActivityGeographDefine.GetTogANumSpritePath(data.Chapter), sprite, setSize: false);
		}
	}

	private void SetSelectState(bool isSelected)
	{
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleStateForce((EToggleState)(isSelected ? 1 : 0), false, false, true);
		}
	}

	private void OnClickToggle(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)state == 1)
		{
			OnClickLevelCallBack?.Invoke(GridIndex);
		}
	}
}
