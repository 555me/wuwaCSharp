using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Core.Common;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Kurotato.View.AttrSelect;

internal class KurotatoAttrSelectCardItem : UiPanelBase
{
	private class ECardItemComp
	{
		public const int TextureQuality = 0;

		public const int TextureCircleLight = 1;

		public const int TextureCircleQuality = 2;

		public const int SpriteQualityFrame = 3;

		public const int TextureQualityLine = 4;

		public const int TextureIcon = 5;

		public const int TextName = 6;

		public const int PanelRecommend = 7;

		public const int ScrollAttrList = 8;

		public const int Toggle = 11;
	}

	private GenericScrollViewNew<AttrListItem, string>? AttrScrollList;

	private IKurotatoAttrSelectCardData? Data;

	private Action<bool, IReadOnlyList<IKurotatoAttrPreviewDelta>>? AttrPreviewCb;

	protected override void OnRegisterComponent()
	{
		int num = 10;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUITexture));
		num2++;
		span[num2] = (3, typeof(UUISprite));
		num2++;
		span[num2] = (4, typeof(UUITexture));
		num2++;
		span[num2] = (5, typeof(UUITexture));
		num2++;
		span[num2] = (6, typeof(UUIText));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (11, typeof(UUIExtendToggle));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (11, new Action<EToggleState>(OnTogglePreviewState));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		AttrScrollList = new GenericScrollViewNew<AttrListItem, string>(GetScrollViewWithScrollbar(8), () => new AttrListItem());
		UUIExtendToggle? extendToggle = GetExtendToggle(11);
		if (extendToggle != null)
		{
			extendToggle.OnPointEnterCallBack.Bind((Action<EToggleState>)OnPreviewHoverEnter);
		}
		if (extendToggle != null)
		{
			extendToggle.OnPointExitCallBack.Bind((Action<EToggleState>)OnPreviewHoverExit);
		}
	}

	protected override void OnBeforeDestroy()
	{
		AttrPreviewCb?.Invoke(arg1: false, new List<IKurotatoAttrPreviewDelta>());
	}

	public void SetAttrPreviewCb(Action<bool, IReadOnlyList<IKurotatoAttrPreviewDelta>> cb)
	{
		AttrPreviewCb = cb;
	}

	public void ClearAttrPreviewSelection()
	{
		UUIExtendToggle? extendToggle = GetExtendToggle(11);
		if (extendToggle != null)
		{
			extendToggle.SetToggleStateForce((EToggleState)0, false, false, false);
		}
	}

	public void Refresh(IKurotatoAttrSelectCardData data)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		Data = data;
		KurotatoConfig instance = KurotatoConfig.Instance;
		KurotatoItem value = instance.GetItemConfigByItemId(data.ItemId).Value;
		KurotatoQuality value2 = instance.GetQualityByQuality(value.Quality).Value;
		SetTextureByPath(value2.AttrSelectQualityBg, GetTexture(0));
		((UUIItem)GetTexture(1)).SetColor(FColor.FromHex(value2.AttrSelectCircleLight));
		((UUIItem)GetTexture(2)).SetColor(FColor.FromHex(value2.AttrSelectCircle));
		((UUIItem)GetSprite(3)).SetColor(FColor.FromHex(value2.AttrSelectFrame));
		SetTextureByPath(value2.AttrSelectLineTexture, GetTexture(4));
		SetTextureByPath(value.Icon, GetTexture(5));
		GetText(6).ShowTextNew(value.Name);
		((UUIItem)GetText(6)).SetColor(FColor.FromHex(value2.AttrSelectCircleLight));
		List<IKurotatoAttrDisplay> itemAttrDisplayList = KurotatoUtil.GetItemAttrDisplayList(new List<int>(value.EffectIter()));
		List<string> list = new List<string>(itemAttrDisplayList.Count);
		foreach (IKurotatoAttrDisplay item in itemAttrDisplayList)
		{
			list.Add(item.Text);
		}
		AttrScrollList.RefreshByData(list);
		GetItem(7).SetUIActive(data.IsRecommend);
	}

	public override UUIItem[]? GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		if (configParams.Length == 0 || configParams[0] != "UpgradeRecommend")
		{
			return null;
		}
		UUIItem item = GetItem(7);
		if (item == null)
		{
			return null;
		}
		return new UUIItem[2] { item, item };
	}

	private void OnTogglePreviewState(EToggleState state)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Invalid comparison between Unknown and I4
		if (Info.Instance.IsInTouch())
		{
			if ((int)state == 1)
			{
				AttrPreviewCb?.Invoke(arg1: true, BuildPreviewDeltas());
			}
			else
			{
				AttrPreviewCb?.Invoke(arg1: false, new List<IKurotatoAttrPreviewDelta>());
			}
		}
	}

	private void OnPreviewHoverEnter(EToggleState state)
	{
		if (!Info.Instance.IsInTouch())
		{
			AttrPreviewCb?.Invoke(arg1: true, BuildPreviewDeltas());
		}
	}

	private void OnPreviewHoverExit(EToggleState state)
	{
		if (!Info.Instance.IsInTouch())
		{
			AttrPreviewCb?.Invoke(arg1: false, new List<IKurotatoAttrPreviewDelta>());
		}
	}

	private IReadOnlyList<IKurotatoAttrPreviewDelta> BuildPreviewDeltas()
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		List<IKurotatoAttrPreviewDelta> list = new List<IKurotatoAttrPreviewDelta>();
		if (Data == null)
		{
			return list;
		}
		Nullable itemConfigByItemId = KurotatoConfig.Instance.GetItemConfigByItemId(Data.ItemId);
		if (!itemConfigByItemId.HasValue)
		{
			return list;
		}
		KurotatoItem value = itemConfigByItemId.Value;
		foreach (IKurotatoAttrDisplay itemAttrPreview in KurotatoUtil.GetItemAttrPreviewList(new List<int>(value.EffectIter())))
		{
			list.Add(new KurotatoAttrPreviewDelta
			{
				PropertyId = itemAttrPreview.PropertyId,
				ValueStr = itemAttrPreview.Text
			});
		}
		return list;
	}
}
