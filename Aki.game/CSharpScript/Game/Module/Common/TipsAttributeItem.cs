using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Common;

public class TipsAttributeItem : UiPanelBase
{
	private enum ETipsAttributeItemDefine
	{
		AttributeName,
		AttributeValue
	}

	public TipsAttributeItem(UUIItem uiItem)
	{
		CreateThenShowByActor(((UActorComponent)uiItem).GetOwner());
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIText))
		};
	}

	public void UpdateItem(CommonComponentDefine.TipsAttributeData data)
	{
		string propertyIndexName = PropertyIndexConfig.Instance.GetPropertyIndexName(data.Id);
		GetText(0).ShowTextNew(propertyIndexName);
		GetText(1).SetText(AttributeModel.Instance.GetFormatAttributeValueString(data.Id, data.Value, data.IsRatio), true);
	}
}
