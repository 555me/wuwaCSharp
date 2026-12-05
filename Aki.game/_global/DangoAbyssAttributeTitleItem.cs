using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using UnrealEngine;

public class DangoAbyssAttributeTitleItem : UiPanelBase
{
	private enum ETitleItemComponent
	{
		TextTitle,
		SpriteTitle
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUISprite))
		};
	}

	public void Initialize(UUIItem uiItem)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget(CreateByActorAsync(((UActorComponent)uiItem).GetOwner()));
	}

	public void Refresh(DangoAbyssDefine.EquipViewAttributeData data)
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		UUIText text = GetText(0);
		UUISprite sprite = GetSprite(1);
		string textStringId = (data.IsValid ? "Text_AttributeValid_Text" : "Text_AttributeNotValid_Text");
		LguiUtil.Instance.SetLocalTextNew(text, textStringId);
		bool flag = !data.IsValid;
		Nullable val = ((UUIItem)text).changeColor;
		((UUIItem)text).SetChangeColor(flag, ref val);
		bool flag2 = !data.IsValid;
		val = ((UUIItem)sprite).changeColor;
		((UUIItem)sprite).SetChangeColor(flag2, ref val);
		SetUiActive(visibility: true);
	}
}
