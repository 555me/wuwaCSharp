using System.Collections.Generic;
using UnrealEngine;

namespace CSharpScript.Game.Ui;

public class UiComponentsTween
{
	private UiComponentsTweenData UiComponentsTweenData;

	private UUIItem RootItem;

	private List<UUIItem> UnSafeItemList;

	public UiComponentsTween(UUIItem rootItem)
	{
		RootItem = rootItem;
	}

	private void PlayViewTween(bool reverse = false)
	{
		float time = UiComponentsTweenData.Time;
		float targetAlpha = UiComponentsTweenData.TargetAlpha;
		float num = (reverse ? targetAlpha : 1f);
		float num2 = (reverse ? 1f : targetAlpha);
		foreach (UUIItem unSafeItem in UnSafeItemList)
		{
			unSafeItem.PlayUIItemAlphaTween(num, num2, time);
		}
		float targetSize = UiComponentsTweenData.TargetSize;
		float num3 = (reverse ? targetSize : 1f);
		float num4 = (reverse ? 1f : targetSize);
		foreach (UUIItem unSafeItem2 in UnSafeItemList)
		{
			unSafeItem2.PlayUIItemScaleTween(num3, num4, time);
		}
	}

	protected void CollectUnSafeItem()
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		if (UnSafeItemList != null)
		{
			return;
		}
		UnSafeItemList = new List<UUIItem>();
		bool flag = false;
		TArray<UUIItem> attachUIChildren = RootItem.GetAttachUIChildren();
		int i = 0;
		for (int num = attachUIChildren.Num(); i < num; i++)
		{
			UUIItem val = attachUIChildren.Get(i);
			if (!flag)
			{
				AActor owner = ((UActorComponent)val).GetOwner();
				if (((owner != null) ? owner.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUISafeZone.StaticClass())) : null) is UUIItem)
				{
					flag = true;
					continue;
				}
			}
			UnSafeItemList.Add(val);
		}
		if (!flag)
		{
			UnSafeItemList.Clear();
			UnSafeItemList.Add(RootItem);
		}
	}

	public void SetUiComponentsTweenData(UUIViewTweenParams tweenParams)
	{
		if (tweenParams != null)
		{
			UiComponentsTweenData = new UiComponentsTweenData(tweenParams.GetTweenAlpha(), tweenParams.GetTweenSize(), tweenParams.GetTweenTime());
		}
	}

	public void PlayStartTween()
	{
		CollectUnSafeItem();
		PlayViewTween();
	}

	public void PlayCloseTween()
	{
		PlayViewTween(reverse: true);
	}

	public void Destroy()
	{
		UiComponentsTweenData = null;
		RootItem = null;
		UnSafeItemList = null;
	}
}
