using System;
using System.Collections.Generic;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class SpecialEnergyBaIconHandle
{
	private UUITexture[]? IconTextureList;

	private UUIItem? AnimItem;

	private int LoadIconId = -1;

	private bool IsPlayingEndAnim;

	private List<ULGUIPlayTweenComponent>? AnimationList;

	public void Init(UUITexture[] iconTextureList, UUIItem? animItem = null)
	{
		IconTextureList = iconTextureList;
		AnimItem = animItem;
	}

	public void SetIcon(string? iconPath)
	{
		UUITexture[] iconTextureList = IconTextureList;
		for (int i = 0; i < iconTextureList.Length; i++)
		{
			((UUIItem)iconTextureList[i]).SetUIActive(false);
		}
		if (string.IsNullOrEmpty(iconPath))
		{
			return;
		}
		LoadIconId = ResourceSystem.Instance.LoadAsync<UTexture2D>(iconPath, (Action<UTexture2D, string>)((UTexture2D? iconTextureData, string _) =>
		{
			LoadIconId = -1;
			if (iconTextureData != null)
			{
				UUITexture[] iconTextureList2 = IconTextureList;
				foreach (UUITexture obj in iconTextureList2)
				{
					((UUIItem)obj).SetUIActive(true);
					((UUITextureBase)obj).SetTexture((UTexture)(object)iconTextureData);
				}
			}
		}), 103, "js_undefined");
	}

	public void PlayEndAnim(bool isPlay)
	{
		if (IsPlayingEndAnim == isPlay)
		{
			return;
		}
		IsPlayingEndAnim = isPlay;
		InitTweenAnim();
		if (isPlay)
		{
			foreach (ULGUIPlayTweenComponent animation in AnimationList)
			{
				animation.Play();
			}
			return;
		}
		foreach (ULGUIPlayTweenComponent animation2 in AnimationList)
		{
			animation2.Stop();
		}
		UUITexture[] iconTextureList = IconTextureList;
		for (int i = 0; i < iconTextureList.Length; i++)
		{
			((UUIItem)iconTextureList[i]).SetAlpha(1f);
		}
	}

	private void InitTweenAnim()
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		if (AnimationList != null)
		{
			return;
		}
		AnimationList = new List<ULGUIPlayTweenComponent>();
		if (AnimItem != null)
		{
			TArray<UActorComponent> val = ((UActorComponent)AnimItem).GetOwner().K2_GetComponentsByClass(TSubclassOf<UActorComponent>.op_Implicit(ULGUIPlayTweenComponent.StaticClass()));
			for (int i = 0; i < val.Num(); i++)
			{
				UActorComponent val2 = val.Get(i);
				ULGUIPlayTweenComponent item = (ULGUIPlayTweenComponent)(object)((val2 is ULGUIPlayTweenComponent) ? val2 : null);
				AnimationList.Add(item);
			}
		}
	}

	public void OnBeforeDestroy()
	{
		PlayEndAnim(isPlay: false);
		if (LoadIconId != -1)
		{
			ResourceSystem.Instance.CancelAsyncLoad(LoadIconId);
			LoadIconId = -1;
		}
	}
}
