using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Pinball.View.Role;

public class PinballAttributeDetailItem : GridProxyAbstract<IPinballAttributeDetailItemData>
{
	private enum EComponent
	{
		ItemToggle,
		BgSprite,
		AttrIconTexture,
		AttrNameText,
		AttrValueText,
		AttrAdditionValueText,
		ArrowSprite,
		DescLayout,
		DescText
	}

	protected IPinballAttributeDetailItemData? Data;

	protected bool HasDesc;

	protected override void OnRegisterComponent()
	{
		int num = 9;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		num2++;
		span[num2] = (2, typeof(UUITexture));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUISprite));
		num2++;
		span[num2] = (7, typeof(UUILayoutBase));
		num2++;
		span[num2] = (8, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action<EToggleState>(OnItemToggleClick));
		BtnBindInfo = list2;
	}

	public override void Refresh(IPinballAttributeDetailItemData data, bool isSelected, int gridIndex)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		Data = data;
		PinballPropertyIndex attributeConfig = data.AttributeConfig;
		SetTextureByPath(attributeConfig.Icon, GetTexture(2));
		LguiUtil.Instance.SetLocalTextNew(GetText(3), attributeConfig.Name);
		string formatAttributeValueString = PinballModel.Instance.GetFormatAttributeValueString(attributeConfig, data.AttributeValue);
		GetText(4).SetText(formatAttributeValueString, true);
		((UUIItem)GetSprite(1)).SetUIActive(data.IsBgShow);
		((UUIItem)GetText(5)).SetUIActive(false);
		HasDesc = !StringUtils.IsBlank(attributeConfig.Desc);
		((UUIItem)GetSprite(6)).SetUIActive(HasDesc);
		if (HasDesc)
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(8), attributeConfig.Desc);
		}
		GetExtendToggle(0).SetToggleState((EToggleState)(data.IsExpanded ? 1 : 0), false, false, false);
		RefreshExpanded();
	}

	public void RefreshExpanded()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		((ULGUIBehaviour)GetLayoutBase(7)).RootUIComp.Get().SetUIActive(HasDesc && Data.IsExpanded);
	}

	private void OnItemToggleClick(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)state == 1)
		{
			Data.IsExpanded = true;
		}
		else
		{
			Data.IsExpanded = false;
		}
		RefreshExpanded();
	}
}
