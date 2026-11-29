using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Interaction;

public class InteractionLongPressHud : UiPanelBase
{
	private class EChildType
	{
		public const int ProgressSprite = 0;

		public const int TidContentText = 1;
	}

	private UUISprite? ProgressSprite;

	private UUIText? TidContentText;

	private Entity? BoundEntity;

	private float? StartProgress;

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		ProgressSprite = GetSprite(0);
		TidContentText = GetText(1);
		SetActive(visibility: false);
	}

	protected override void OnBeforeDestroy()
	{
		UnbindEntity();
		ProgressSprite = null;
		TidContentText = null;
	}

	public void SetContentTid(string? tid)
	{
		if (string.IsNullOrEmpty(tid))
		{
			return;
		}
		string localTextNew = ConfigMultiTextLang.GetLocalTextNew(tid, (string)null);
		if (localTextNew != null)
		{
			UUIText? tidContentText = TidContentText;
			if (tidContentText != null)
			{
				tidContentText.SetText(localTextNew, true);
			}
		}
	}

	public void SetStartProgress(float? startProgress)
	{
		StartProgress = startProgress;
	}

	public void BindEntity(Entity? entity)
	{
		if (BoundEntity == entity)
		{
			return;
		}
		UnbindEntity();
		if (entity != null && ((ObjectBase)entity).Valid)
		{
			BoundEntity = entity;
			EventSystem.Instance.AddWithTarget<float>(entity, EEventName.OnInteractionLongPressProgressChange, OnInteractionLongPressProgressChange);
			UUISprite? progressSprite = ProgressSprite;
			if (progressSprite != null)
			{
				progressSprite.SetFillAmount(0f);
			}
			SetActive(!StartProgress.HasValue);
		}
	}

	public void UnbindEntity()
	{
		if (BoundEntity != null)
		{
			if (EventSystem.Instance.HasWithTarget((object)BoundEntity, EEventName.OnInteractionLongPressProgressChange, (Delegate)new Action<float>(OnInteractionLongPressProgressChange)))
			{
				EventSystem.Instance.RemoveWithTarget((object)BoundEntity, EEventName.OnInteractionLongPressProgressChange, (Delegate)new Action<float>(OnInteractionLongPressProgressChange));
			}
			BoundEntity = null;
		}
		SetActive(visibility: false);
	}

	private void OnInteractionLongPressProgressChange(float progress)
	{
		if (StartProgress.HasValue && progress < StartProgress.Value)
		{
			SetActive(visibility: false);
			return;
		}
		SetActive(visibility: true);
		UUISprite? progressSprite = ProgressSprite;
		if (progressSprite != null)
		{
			progressSprite.SetFillAmount(progress);
		}
	}
}
