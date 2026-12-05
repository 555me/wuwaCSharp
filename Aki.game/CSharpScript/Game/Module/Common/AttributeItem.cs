using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Common;

public class AttributeItem : GridProxyAbstract<AttributeData>
{
	private class EAttributeItemDefine
	{
		public const int Name = 0;

		public const int CurrentValue = 1;

		public const int NextItem = 2;

		public const int NextValue = 3;

		public const int Icon = 4;

		public const int Bg = 5;
	}

	protected UUIItem? NextItem;

	private string CurrentValue = "";

	private int Id;

	private bool IsRatio;

	protected override void OnRegisterComponent()
	{
		int num = 6;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUITexture));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		NextItem = GetItem(2);
		UUIItem? nextItem = NextItem;
		if (nextItem != null)
		{
			nextItem.SetUIActive(false);
		}
	}

	private void InitCommon()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		Nullable propertyIndexInfo = PropertyIndexConfig.Instance.GetPropertyIndexInfo(Id);
		UUIText? text = GetText(0);
		PropertyIndex value;
		if (text != null)
		{
			value = propertyIndexInfo.Value;
			text.ShowTextNew(value.Name);
		}
		UUITexture texture = GetTexture(4);
		if (texture != null)
		{
			value = propertyIndexInfo.Value;
			SetTextureByPath(value.Icon, texture);
		}
	}

	public void UpdateParam(int id, bool isRatio)
	{
		Id = id;
		IsRatio = isRatio;
		InitCommon();
	}

	public void SetCurrentValue(float currentValue)
	{
		string formatAttributeValueString = AttributeModel.Instance.GetFormatAttributeValueString(Id, currentValue, IsRatio);
		CurrentValue = formatAttributeValueString;
		UUIText? text = GetText(1);
		if (text != null)
		{
			text.SetText(CurrentValue, true);
		}
	}

	public void SetNextValue(float nextValue)
	{
		string formatAttributeValueString = AttributeModel.Instance.GetFormatAttributeValueString(Id, nextValue, IsRatio);
		if (!string.IsNullOrEmpty(CurrentValue) && CurrentValue == formatAttributeValueString)
		{
			SetNextItemActive(bActive: false);
			return;
		}
		UUIText? text = GetText(3);
		if (text != null)
		{
			text.SetText(formatAttributeValueString, true);
		}
	}

	public void SetNextItemActive(bool bActive)
	{
		UUIItem? nextItem = NextItem;
		if (nextItem != null)
		{
			nextItem.SetUIActive(bActive);
		}
		((UUIItem)GetText(3)).SetUIActive(bActive);
	}

	public int GetAttributeId()
	{
		return Id;
	}

	public virtual void SetBgActive(bool bActive)
	{
		UUIItem item = GetItem(5);
		if (item != null)
		{
			item.SetUIActive(bActive);
		}
	}

	public void RefreshNameByAnotherName()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		Nullable propertyIndexInfo = PropertyIndexConfig.Instance.GetPropertyIndexInfo(Id);
		UUIText? text = GetText(0);
		if (text != null)
		{
			PropertyIndex value = propertyIndexInfo.Value;
			text.ShowTextNew(value.AnotherName);
		}
	}

	public override void Refresh(AttributeData data, bool isSelected, int gridIndex)
	{
		UpdateParam(data.Id, data.IsRatio);
		SetCurrentValue(data.CurValue);
		SetNextItemActive(data.ShowNext == true);
		if (data.NextValue.HasValue)
		{
			SetNextValue(data.NextValue.Value);
		}
		if (data.UseAnotherName.HasValue && data.UseAnotherName.Value)
		{
			RefreshNameByAnotherName();
		}
		SetBgActive(data.BgActive == true);
	}
}
