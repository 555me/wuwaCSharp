using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.TrainingDegree;

public class TrainingItem : UiPanelBase
{
	private class EReviveTrainingItemDefine
	{
		public const int NameText = 0;

		public const int ProcessSprite = 1;

		public const int TipText = 2;

		public const int IconSprite = 3;

		public const int BgSprite = 4;
	}

	public TrainingItem(UUIItem uiItem)
	{
		CreateThenShowByActor(((UActorComponent)uiItem).GetOwner());
	}

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUISprite));
		num2++;
		span[num2] = (4, typeof(UUISprite));
		ComponentRegisterInfos = list;
	}

	public void SetData(TrainingData data)
	{
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		LguiUtil.Instance.SetLocalTextNew(GetText(0), data.NameId);
		GetSprite(1).SetFillAmount(data.FillAmount);
		string resourcePath = UiResourceConfig.Instance.GetResourcePath(data.Icon);
		SetSpriteByPath(resourcePath, GetSprite(3), setSize: false);
		UUIText text = GetText(2);
		UUISprite sprite = GetSprite(4);
		string tipsId = data.TipsId;
		bool flag = tipsId != null && tipsId != "";
		((UUIItem)text).SetUIActive(flag);
		((UUIItem)sprite).SetUIActive(flag);
		if (flag)
		{
			LguiUtil.Instance.SetLocalTextNew(text, tipsId);
			FColor color = FColor.FromHex(data.BgColor);
			((UUIItem)sprite).SetColor(color);
		}
	}
}
