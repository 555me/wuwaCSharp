using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using CSharpScript.Typing;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class BcView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	private enum EBcComponents
	{
		BcContainerTop,
		ItemTop,
		BcContainerBottom,
		ItemBottom,
		BcContainerLeft,
		ItemLeft,
		BcContainerRight,
		ItemRight,
		ItemMask
	}

	private enum EBcOrientation
	{
		Horizontal,
		Vertical
	}

	private const int ITEM_WIDTH_MIN = 10;

	private const int ITEM_WIDTH_MAX = 14;

	private const int ITEM_HEIGHT_1 = 5;

	private const int ITEM_HEIGHT_2 = 7;

	private CodeNBase CurrentCode = new Code54();

	protected override void OnRegisterComponent()
	{
		int num = 8;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		ComponentRegisterInfos = list;
		CurrentCode = new Code12();
	}

	protected override void OnStart()
	{
		if ((KuroApplication.IsBuildShipping() && KuroApplication.GetAppReleaseType() == "Product") || UKuroLauncherLibrary.GetAppInternalUseType() == "Marketing")
		{
			return;
		}
		string text = LoginModel.Instance.GetLoginUid();
		if (!int.TryParse(text, out var result) || result.ToString() != text)
		{
			text = "1";
			if (FunctionModel.Instance.PlayerId != 0)
			{
				text = FunctionModel.Instance.PlayerId.ToString();
			}
			else
			{
				TArray<int> val = new TArray<int>();
				UKuroStaticLibrary.GetLocalAdapterAddressesUint32(ref val);
				if (val.Num() > 0)
				{
					text = val.Get(0).ToString();
				}
			}
		}
		string contentString = text;
		UUIItem item = GetItem(0);
		UUIItem item2 = GetItem(1);
		InitContent(item, item2, contentString, EBcOrientation.Horizontal);
		UUIItem item3 = GetItem(2);
		UUIItem item4 = GetItem(3);
		InitContent(item3, item4, contentString, EBcOrientation.Horizontal);
		UUIItem item5 = GetItem(4);
		UUIItem item6 = GetItem(5);
		InitContent(item5, item6, contentString, EBcOrientation.Vertical);
		UUIItem item7 = GetItem(6);
		UUIItem item8 = GetItem(7);
		InitContent(item7, item8, contentString, EBcOrientation.Vertical);
	}

	private void InitContent(UUIItem parentItem, UUIItem barItem, string contentString, EBcOrientation orientation)
	{
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		parentItem.SetAlpha(0.4f);
		float num = ((orientation == EBcOrientation.Horizontal) ? UiLayer.Instance.UiRootItem.GetWidth() : UiLayer.Instance.UiRootItem.GetHeight());
		string text = "+" + contentString + "-";
		int num2 = CurrentCode.SingleCodeLength();
		int num3 = text.Length * num2;
		int num4 = num3 * 14;
		int num5 = (int)Math.Floor(num / (float)num4);
		int num6 = 1;
		int num8;
		if (num5 > 1)
		{
			int num7 = (int)Math.Floor(num / (float)(num3 * 10));
			if (num7 > 1)
			{
				int val = (int)Math.Floor(num / (float)(num3 * num7));
				num8 = Math.Max(10, val);
				num6 = num7;
			}
			else
			{
				num8 = 14;
				num6 = num5;
			}
		}
		else
		{
			num8 = (int)Math.Floor(num / (float)num3);
		}
		if (orientation == EBcOrientation.Horizontal)
		{
			barItem.SetWidth((float)num8);
		}
		else
		{
			barItem.SetHeight((float)num8);
		}
		int num9 = num6 * num3;
		List<UUIItem> list = new List<UUIItem>();
		list.Add(barItem);
		for (int i = 1; i < num9; i++)
		{
			AActor val2 = LguiUtil.Instance.DuplicateActor(((UActorComponent)barItem).GetOwner(), (USceneComponent?)(object)parentItem);
			UActorComponent componentByClass = val2.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIItem.StaticClass()));
			list.Add((UUIItem)(object)((componentByClass is UUIItem) ? componentByClass : null));
		}
		Dictionary<string, int[]> codeTable = CurrentCode.GetCodeTable();
		for (int j = 0; j < num6; j++)
		{
			for (int k = 0; k < num3; k++)
			{
				UUIItem val3 = list[k + j * num3];
				string key = text[(int)Math.Floor((float)k / (float)num2)].ToString();
				int num10 = k % num2;
				int[] array = codeTable[key];
				int num11 = ((num10 <= num2 - 1) ? array[num10] : 0);
				val3.SetAlpha((float)((num11 > 0) ? 1 : 0));
				int num12 = 0;
				switch (num11)
				{
				case 1:
					num12 = 5;
					break;
				case 2:
					num12 = 7;
					break;
				}
				if (orientation == EBcOrientation.Horizontal)
				{
					val3.SetHeight((float)num12);
				}
				else
				{
					val3.SetWidth((float)num12);
				}
			}
		}
	}
}
