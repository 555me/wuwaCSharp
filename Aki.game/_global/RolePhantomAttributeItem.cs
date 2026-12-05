using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class RolePhantomAttributeItem : UiPanelBase
{
	private enum EPhantomAttributeItemDefine
	{
		AttrNameText,
		AttrAddValue,
		AttrIconTexture
	}

	public RolePhantomAttributeItem(UUIItem uiItem)
	{
		CreateThenShowByActor(((UActorComponent)uiItem).GetOwner());
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIText)),
			(2, typeof(UUITexture))
		};
	}

	public void ShowTemp(ConfigPropValue attrData)
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		Nullable propertyIndexInfo = PropertyIndexConfig.Instance.GetPropertyIndexInfo(attrData.Id);
		if (!propertyIndexInfo.HasValue)
		{
			Log.Instance.Error((ELogModule)63, (ELogAuthor)59, "属性表中找不到对应的属性ID配置数据", default(ReadOnlySpan<(string, object)>));
			return;
		}
		UUIText? text = GetText(0);
		PropertyIndex value = propertyIndexInfo.Value;
		text.ShowTextNew(value.Name);
		value = propertyIndexInfo.Value;
		SetTextureByPath(value.Icon, GetTexture(2));
		GetText(1).SetText(AttributeModel.Instance.GetFormatAttributeValueString(attrData.Id, attrData.Value), true);
	}
}
