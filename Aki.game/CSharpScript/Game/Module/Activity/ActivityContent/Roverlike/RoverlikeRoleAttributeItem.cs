using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Common;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Roverlike;

public class RoverlikeRoleAttributeItem : GridProxyAbstract<CSharpScript.Game.Module.Common.AttributeData>
{
	private enum EComponents
	{
		TexIcon,
		TxtAttributeTxt,
		TxtNumber,
		Sprite1,
		Sprite2,
		Bg
	}

	protected override void OnRegisterComponent()
	{
		int num = 6;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	public override void Refresh(CSharpScript.Game.Module.Common.AttributeData data, bool isSelected, int gridIndex)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		Nullable propertyIndexInfo = PropertyIndexConfig.Instance.GetPropertyIndexInfo(data.Id);
		if (!propertyIndexInfo.HasValue)
		{
			return;
		}
		RoverlikeActivityData roverlikeActivityData = RoverlikeActivityController.Instance?.GetCurrentActivityData();
		string priorityAttributeName = GetPriorityAttributeName(roverlikeActivityData.GetParamConfig().Value, data.Id);
		PropertyIndex value;
		if (!StringUtils.IsEmpty(priorityAttributeName))
		{
			UUIText? text = GetText(1);
			if (text != null)
			{
				text.ShowTextNew(priorityAttributeName);
			}
		}
		else
		{
			UUIText? text2 = GetText(1);
			if (text2 != null)
			{
				value = propertyIndexInfo.Value;
				text2.ShowTextNew(value.Name);
			}
		}
		UUITexture texture = GetTexture(0);
		if (texture != null)
		{
			value = propertyIndexInfo.Value;
			SetTextureByPath(value.Icon, texture);
		}
		string formatAttributeValueString = AttributeModel.Instance.GetFormatAttributeValueString(data.Id, data.CurValue, data.IsRatio);
		UUIText? text3 = GetText(2);
		if (text3 != null)
		{
			text3.SetText(formatAttributeValueString, true);
		}
		SetBgActive(data.BgActive == true);
	}

	private void SetBgActive(bool bActive)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		UUIItem item = GetItem(5);
		bool flag = !bActive;
		Nullable val = item.changeColor;
		item.SetChangeColor(flag, ref val);
	}

	private string? GetPriorityAttributeName(RoverRogueActivity activityConfig, int attrId)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		for (int i = 0; i < activityConfig.AttributeNameLength; i++)
		{
			Nullable val = activityConfig.AttributeName(i);
			if (val.HasValue)
			{
				DicIntString val2 = val.GetValueOrDefault();
				if (val2.Key == attrId)
				{
					val2 = val.Value;
					return val2.Value;
				}
			}
		}
		return null;
	}
}
