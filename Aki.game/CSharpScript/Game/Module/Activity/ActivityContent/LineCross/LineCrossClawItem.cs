using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.LineCross;

internal class LineCrossClawItem : UiPanelBase
{
	private class EComponent
	{
		public const int TextureDesc1 = 0;

		public const int TextureDesc2 = 1;

		public const int ClawTexture1 = 2;

		public const int ClawTexture2 = 3;

		public const int SpriteDesc3 = 4;

		public const int SpriteDesc4 = 5;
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
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUITexture));
		num2++;
		span[num2] = (3, typeof(UUITexture));
		num2++;
		span[num2] = (4, typeof(UUISprite));
		num2++;
		span[num2] = (5, typeof(UUISprite));
		ComponentRegisterInfos = list;
	}

	public void Refresh(bool ifHidden, ELineCrossGroupState state)
	{
		string text = "";
		string text2 = "";
		switch (state)
		{
		case ELineCrossGroupState.Normal:
			RefreshNormal();
			text = "T_CrosslineCraw1";
			text2 = "T_CrosslineCraw";
			break;
		case ELineCrossGroupState.Passed:
			RefreshClear();
			text = "T_CrosslineCraw1";
			text2 = "T_CrosslineCraw";
			break;
		case ELineCrossGroupState.Lock:
			RefreshLock();
			text = "T_CrosslineCrawLine";
			text2 = "T_CrosslineCraw";
			break;
		default:
			RefreshNormal();
			text = "T_CrosslineCraw1";
			text2 = "T_CrosslineCraw";
			break;
		}
		if (ifHidden)
		{
			text = "T_CrosslineCrawLineMystery";
			text2 = "T_CrosslineCrawLineMystery";
		}
		string resourcePath = UiResourceConfig.Instance.GetResourcePath(text);
		string resourcePath2 = UiResourceConfig.Instance.GetResourcePath(text2);
		SetTextureByPath(resourcePath, GetTexture(2));
		SetTextureByPath(resourcePath2, GetTexture(3));
	}

	private void RefreshNormal()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		((UUIItem)GetTexture(0)).SetColor(FColor.FromHex("764372"));
		((UUIItem)GetTexture(1)).SetColor(FColor.FromHex("444dba"));
		((UUIItem)GetTexture(2)).SetColor(FColor.FromHex("c594ff"));
		((UUIItem)GetTexture(3)).SetColor(FColor.FromHex("c594ff"));
		((UUIItem)GetSprite(4)).SetColor(FColor.FromHex("582e8c"));
		((UUIItem)GetSprite(5)).SetColor(FColor.FromHex("582e8c"));
		((UUIItem)GetSprite(4)).SetUIActive(true);
		((UUIItem)GetSprite(5)).SetUIActive(true);
	}

	private void RefreshClear()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		((UUIItem)GetTexture(0)).SetColor(FColor.FromHex("764372"));
		((UUIItem)GetTexture(1)).SetColor(FColor.FromHex("6dac75"));
		((UUIItem)GetTexture(2)).SetColor(FColor.FromHex("b2ffbf"));
		((UUIItem)GetTexture(3)).SetColor(FColor.FromHex("b2ffbf"));
		((UUIItem)GetSprite(4)).SetColor(FColor.FromHex("45945b"));
		((UUIItem)GetSprite(5)).SetColor(FColor.FromHex("45945b"));
		((UUIItem)GetSprite(4)).SetUIActive(true);
		((UUIItem)GetSprite(5)).SetUIActive(true);
	}

	private void RefreshLock()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		((UUIItem)GetTexture(0)).SetColor(FColor.FromHex("4e4e4e"));
		((UUIItem)GetTexture(1)).SetColor(FColor.FromHex("5d6161"));
		((UUIItem)GetTexture(2)).SetColor(FColor.FromHex("c65959"));
		((UUIItem)GetTexture(3)).SetColor(FColor.FromHex("c65959"));
		((UUIItem)GetSprite(4)).SetUIActive(false);
		((UUIItem)GetSprite(5)).SetUIActive(false);
	}
}
