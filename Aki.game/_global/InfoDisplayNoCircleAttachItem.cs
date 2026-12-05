using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.AutoAttach;
using UnrealEngine;

public class InfoDisplayNoCircleAttachItem(AActor actor) : AutoAttachItem<string>(actor)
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

	protected override void OnRefreshItem(string data)
	{
		CurrentItemData = data;
		RefreshTexture();
		UUIItem rootItem = GetRootItem();
		if (rootItem != null)
		{
			rootItem.SetHierarchyIndex(0);
		}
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

	protected override void OnMoveItem()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		float currentMovePercentage = GetCurrentMovePercentage();
		if (RootItem == null)
		{
			return;
		}
		FVector relativeScale3D = ((USceneComponent)RootItem).RelativeScale3D;
		float num = 0f;
		if (currentMovePercentage >= 0.4f && currentMovePercentage <= 0.6f)
		{
			if (currentMovePercentage >= 0.4f && currentMovePercentage <= 0.5f)
			{
				num = currentMovePercentage - 0.4f;
				float num2 = MathUtils.Instance.Lerp(0.8f, 1f, num * 10f);
				FVector uIItemScale = new FVector(num2, num2, num2);
				RootItem.SetUIItemScale(uIItemScale);
			}
			else
			{
				num = currentMovePercentage - 0.5f;
				float num3 = MathUtils.Instance.Lerp(1f, 0.8f, num * 10f);
				FVector uIItemScale2 = new FVector(num3, num3, num3);
				RootItem.SetUIItemScale(uIItemScale2);
			}
			UUIItem rootItem = GetRootItem();
			if (rootItem != null)
			{
				rootItem.SetHierarchyIndex(1);
			}
		}
		else if (relativeScale3D.X != DefaultScale.X)
		{
			RootItem.SetUIItemScale(DefaultScale);
		}
	}

	public override void OnSelect()
	{
	}

	protected override void OnUnSelect()
	{
	}

	private void OnClickItem()
	{
		float currentMovePercentage = GetCurrentMovePercentage();
		if (currentMovePercentage >= 0.4f && currentMovePercentage <= 0.6f)
		{
			InfoDisplayModel.Instance.SetCurrentOpenInformationTexture(CurrentItemData);
			InfoDisplayController.Instance.OpenInfoDisplayImgView();
		}
		else
		{
			EventSystem.Instance.Emit(EEventName.ClickDisplayItem, (AutoAttachItem<string>)this);
		}
	}
}
