using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnrealEngine;

public class SmallItemTopRightTagComponent : SmallItemGridComponent
{
	private enum EChildType
	{
		BgSprite,
		TopRightText
	}

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	protected override void OnRefresh(object? tempData)
	{
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		ISmallItemTopRightTagComponentParams smallItemTopRightTagComponentParams = (ISmallItemTopRightTagComponentParams)tempData;
		string topRightTextId = smallItemTopRightTagComponentParams.TopRightTextId;
		string topRightText = smallItemTopRightTagComponentParams.TopRightText;
		bool flag = StringUtils.IsEmpty(topRightTextId);
		bool flag2 = StringUtils.IsEmpty(topRightText);
		bool flag3 = !flag || !flag2;
		SetActive(flag3);
		if (flag3)
		{
			UUIText text = GetText(1);
			if (topRightTextId != null && !flag)
			{
				object[] topRightTextParameter = smallItemTopRightTagComponentParams.TopRightTextParameter;
				LguiUtil.Instance.SetLocalTextNew(text, topRightTextId, topRightTextParameter);
			}
			else if (topRightText != null && !flag2)
			{
				text.SetText(topRightText, true);
			}
			string topRightTextBgColor = smallItemTopRightTagComponentParams.TopRightTextBgColor;
			if (topRightTextBgColor != null)
			{
				((UUIItem)GetSprite(0)).SetColor(FColor.FromHex(topRightTextBgColor));
			}
			string topRightTextColor = smallItemTopRightTagComponentParams.TopRightTextColor;
			if (topRightTextColor != null)
			{
				((UUIItem)GetText(1)).SetColor(FColor.FromHex(topRightTextColor));
			}
		}
	}

	protected override string GetResourceId()
	{
		return "UiItem_ItemTopRightText";
	}

	public override EItemGridComponentLayoutLevel GetLayoutLevel()
	{
		return EItemGridComponentLayoutLevel.Bottom;
	}
}
