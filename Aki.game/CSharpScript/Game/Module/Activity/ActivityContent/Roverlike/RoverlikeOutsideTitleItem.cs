using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Roverlike;

public class RoverlikeOutsideTitleItem : SyncGridProxyAbstract<RoverlikeOutsideTitleData>
{
	private enum EComponents
	{
		SprLine,
		TexElementIcon,
		TxtName
	}

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	public override void Refresh(RoverlikeOutsideTitleData data)
	{
		bool flag = !StringUtils.IsEmpty(data.IconPath);
		bool flag2 = !StringUtils.IsEmpty(data.TitleKey);
		UUIText text = GetText(2);
		if (text != null)
		{
			((UUIItem)text).SetUIActive(flag2);
			if (flag2)
			{
				LguiUtil.Instance.SetLocalTextNew(text, data.TitleKey);
			}
		}
		UUITexture texture = GetTexture(1);
		if (texture != null)
		{
			((UUIItem)texture).SetUIActive(flag);
			if (flag)
			{
				SetTextureByPath(data.IconPath, texture);
			}
		}
	}
}
