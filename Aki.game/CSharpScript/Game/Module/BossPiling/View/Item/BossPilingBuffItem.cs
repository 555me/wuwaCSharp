using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using Cysharp.Threading.Tasks;
using UnrealEngine;

namespace CSharpScript.Game.Module.BossPiling.View.Item;

public class BossPilingBuffItem : SyncGridProxyAbstract<BossPilingBuffCountInfo>
{
	private enum EBuff
	{
		QualitySprite,
		ItemTexture,
		BottomText,
		BottomTextBgSprite,
		TopAdditionItem,
		BottomAdditionItem,
		ExtendToggle,
		UnderTextAdditionItem,
		SkinQualitySprite
	}

	public Action<BossPilingBuffCountInfo>? OnToggleClicked;

	public Func<int, bool>? IsSelectedCb;

	protected BossPilingBuffCountItem? CountItem;

	protected BossPilingBuffCountInfo CurInfo;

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
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUISprite));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUISprite));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		GetExtendToggle(6).SetToggleState((EToggleState)0, false, false, false);
		GetExtendToggle(6).bLockStateOnSelect = true;
		GetExtendToggle(6).OnStateChange.Add((Action<EToggleState>)OnToggleStateChange);
		CountItem = new BossPilingBuffCountItem();
		UniTaskExtensions.ContinueWith(CountItem.CreateByResourceIdAsync("UiItem_ItemAMult", GetItem(4)), (Action)(() =>
		{
			if (CurInfo.Count > 0)
			{
				CountItem.Refresh(CurInfo.Count);
			}
		}));
	}

	public override void Refresh(BossPilingBuffCountInfo data)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		CurInfo = data;
		if (CountItem.IsShowOrShowing)
		{
			CountItem.Refresh(data.Count);
		}
		BossPilingBuff value = BossPilingConfig.Instance.GetBuffInfo(data.BuffId).Value;
		SetQualityIconById(GetSprite(0), value.Quality);
		SetTextureByPath(value.Icon, GetTexture(1));
		GetText(2).ShowTextNew(value.Name);
		if (IsSelectedCb != null)
		{
			SetSelected(IsSelectedCb(data.BuffId));
		}
	}

	protected void SetSelected(bool isSelected)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		EToggleState val = (EToggleState)(isSelected ? 1 : 0);
		UUIExtendToggle? extendToggle = GetExtendToggle(6);
		if (extendToggle != null)
		{
			extendToggle.SetToggleState(val, false, false, false);
		}
	}

	private void OnToggleStateChange(EToggleState _)
	{
		if (OnToggleClicked != null)
		{
			OnToggleClicked(CurInfo);
		}
	}
}
