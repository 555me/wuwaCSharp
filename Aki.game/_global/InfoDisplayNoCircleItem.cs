using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnrealEngine;

public class InfoDisplayNoCircleItem(AActor uiActor) : AutoAttachExhibitionItemAbstract(uiActor)
{
	private class EInfoDisplayNoCircleItemComponents
	{
		public const int Btn = 0;

		public const int Texture = 1;
	}

	private const int FRONT_HIERACHY = 1;

	private const float ANIMAL_SCALE = 0.8f;

	private const float LEFT_RANGE = 0.4f;

	private const float MIDDLE_RANGE = 0.5f;

	private const float RIGHT_RANGE = 0.6f;

	private string[]? Data;

	private string CurrentItemData = "";

	private readonly FVector DefaultScale = new FVector(0.8f, 0.8f, 0.8f);

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnClickItem));
		BtnBindInfo = list2;
	}

	public void RefreshItem()
	{
		if (Data == null)
		{
			return;
		}
		int showItemIndex = GetShowItemIndex();
		if (showItemIndex < 0 || showItemIndex >= Data.Length)
		{
			return;
		}
		CurrentItemData = Data[showItemIndex];
		if (!string.IsNullOrEmpty(CurrentItemData))
		{
			RefreshTexture();
			UUIItem rootItem = GetRootItem();
			if (rootItem != null)
			{
				rootItem.SetHierarchyIndex(0);
			}
		}
	}

	public override void SetData(object? param)
	{
		Data = param as string[];
	}

	private void RefreshTexture()
	{
		if (CurrentItemData != "")
		{
			UUITexture texture = GetTexture(1);
			if (texture != null)
			{
				SetTextureByPath(CurrentItemData, texture);
			}
		}
	}

	public override void OnMoveItem(float vectorX)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		UUIItem rootItem = GetRootItem();
		if (rootItem == null)
		{
			return;
		}
		AutoAttachExhibitionItem attachItem = GetAttachItem();
		if (attachItem?.ExhibitionView == null)
		{
			return;
		}
		Number width = attachItem.ExhibitionView.GetWidth();
		Number val = (Number.op_Implicit(rootItem.GetAnchorOffsetX()) + width / Number.op_Implicit(2)) / width;
		FVector relativeScale3D = ((USceneComponent)rootItem).RelativeScale3D;
		float num = 0f;
		if (val >= Number.op_Implicit(0.4f) && val <= Number.op_Implicit(0.6f))
		{
			if (val >= Number.op_Implicit(0.4f) && val <= Number.op_Implicit(0.5f))
			{
				num = Number.op_Implicit(val - Number.op_Implicit(0.4f));
				float num2 = MathUtils.Instance.Lerp(0.8f, 1f, num * 10f);
				FVector uIItemScale = new FVector(num2, num2, num2);
				rootItem.SetUIItemScale(uIItemScale);
			}
			else
			{
				num = Number.op_Implicit(val - Number.op_Implicit(0.5f));
				float num3 = MathUtils.Instance.Lerp(1f, 0.8f, num * 10f);
				FVector uIItemScale2 = new FVector(num3, num3, num3);
				rootItem.SetUIItemScale(uIItemScale2);
			}
			UUIItem rootItem2 = GetRootItem();
			if (rootItem2 != null)
			{
				rootItem2.SetHierarchyIndex(1);
			}
		}
		else if (relativeScale3D.X != DefaultScale.X)
		{
			rootItem.SetUIItemScale(DefaultScale);
		}
	}

	private void OnClickItem()
	{
		AutoAttachExhibitionItem attachItem = GetAttachItem();
		if (attachItem?.ExhibitionView?.ItemActor == null)
		{
			return;
		}
		float width = attachItem.ExhibitionView.ItemActor.GetWidth();
		UUIItem rootItem = GetRootItem();
		if (rootItem != null)
		{
			float num = (rootItem.GetAnchorOffsetX() + width / 2f) / width;
			if (num >= 0.4f && num <= 0.6f)
			{
				InfoDisplayModel.Instance.SetCurrentOpenInformationTexture(CurrentItemData);
				InfoDisplayController.Instance.OpenInfoDisplayImgView();
			}
		}
	}
}
