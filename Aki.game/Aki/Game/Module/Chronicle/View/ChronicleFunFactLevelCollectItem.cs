using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnrealEngine;

namespace Aki.Game.Module.Chronicle.View;

public class ChronicleFunFactLevelCollectItem : SyncGridProxyAbstract<ChronicleFunFactCollectItemData>
{
	private enum ECollectComponent
	{
		BtnRecordCollection,
		SprCollectionIcon,
		TexPic,
		PnlDeliveryTag,
		TxtCanDelivery,
		TxtContent,
		TxtCollectProgress
	}

	private ChronicleFunFactCollectItemData? CollectData;

	public Action<ChronicleFunFactCollectItemData>? OnCollectItemClick;

	protected override void OnRegisterComponent()
	{
		int num = 7;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		num2++;
		span[num2] = (2, typeof(UUITexture));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnClickBtnCollection));
		BtnBindInfo = list2;
	}

	public override void Refresh(ChronicleFunFactCollectItemData data)
	{
		CollectData = data;
		SetSpriteByPath(data.Icon, GetSprite(1), setSize: false);
		SetTextureByPath(data.BgTexture, GetTexture(2));
		LguiUtil.Instance.SetLocalTextNew(GetText(4), "WanderingTrails_Module5_2_3");
		LguiUtil.Instance.SetLocalTextNew(GetText(5), data.Name);
		string text = ((data.VersionCollectNum > 0 && data.HasCollectNum >= data.VersionCollectNum) ? "#5cc5a0" : "#eff5f5");
		LguiUtil.Instance.SetLocalTextNew(GetText(6), "WanderingTrails_Common_6", new _003C_003Ez__ReadOnlyArray<object>(new object[4]
		{
			text,
			data.HasCollectNum,
			"#8e9595",
			(data.VersionCollectNum > 0) ? data.VersionCollectNum.ToString() : "--"
		}));
		UUIItem? item = GetItem(3);
		if (item != null)
		{
			item.SetUIActive(data.CanDelivery);
		}
	}

	private void OnClickBtnCollection()
	{
		if (CollectData != null)
		{
			OnCollectItemClick?.Invoke(CollectData);
		}
	}
}
