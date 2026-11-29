using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Module.Util.Layout;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Vision.View;

public class AttributeItem : UiPanelBase
{
	private enum EAttributeItemComponent
	{
		Title,
		ItemLayout,
		Desc,
		StateItem1,
		StateItem2,
		StateItem3,
		StateItem4
	}

	protected GenericLayoutNew<AttributePhantomItem>? Layout;

	private Nullable CurrentFetter;

	public AttributeItem(UUIItem uiItem)
	{
		CreateThenShowByActor(((UActorComponent)uiItem).GetOwner());
	}

	protected override void OnRegisterComponent()
	{
		int num = 7;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUILayoutBase));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		Layout = new GenericLayoutNew<AttributePhantomItem>(GetLayoutBase(1), InitItem);
	}

	private ILayoutItem<AttributePhantomItem> InitItem(object data, UUIItem uiItem, int index)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		AttributePhantomItem attributePhantomItem = new AttributePhantomItem(uiItem);
		attributePhantomItem.Update((int)data, CurrentFetter.Value);
		return new LayoutItem<AttributePhantomItem>
		{
			Key = index,
			Value = attributePhantomItem
		};
	}

	protected override void OnBeforeDestroy()
	{
		Layout.ClearChildren();
	}

	public void Update(VisionAttributeVariantTwoData data)
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		GetItem(3).SetUIActive(false);
		GetItem(4).SetUIActive(false);
		GetItem(5).SetUIActive(false);
		GetItem(6).SetUIActive(false);
		PhantomFetter phantomFetterById = PhantomBattleConfig.Instance.GetPhantomFetterById(data.FetterId);
		CurrentFetter = phantomFetterById;
		LguiUtil.Instance.SetLocalTextNew(GetText(0), phantomFetterById.Name);
		LguiUtil.Instance.SetLocalTextNew(GetText(2), phantomFetterById.EffectDescription, phantomFetterById.EffectDescriptionParam());
		string text = "AEAEABFF";
		if (data.State == EFetterCompare.Decrease)
		{
			text = "D05656FF";
			GetItem(6).SetUIActive(true);
		}
		else if (data.State == EFetterCompare.Add)
		{
			text = "87C583FF";
			GetItem(5).SetUIActive(true);
		}
		else
		{
			int? curSelectMainRoleId = RoleModel.Instance.GetCurSelectMainRoleId();
			if (PhantomBattleController.Instance.CheckFetterActivate(data.FetterId, curSelectMainRoleId.GetValueOrDefault()))
			{
				text = "87C583FF";
				GetItem(4).SetUIActive(true);
			}
			else
			{
				GetItem(3).SetUIActive(true);
			}
		}
		FColor color = FColor.FromHex(text);
		((UUIItem)GetText(0)).SetColor(color);
		((UUIItem)GetText(2)).SetColor(color);
	}
}
