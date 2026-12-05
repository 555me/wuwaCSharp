using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.MapRogue;

public class PanelBar : UiPanelBase
{
	protected int Direction = 1;

	protected int Limit;

	protected int Current;

	protected bool IsActive
	{
		get
		{
			if (Direction <= 0 || Current <= 0)
			{
				if (Direction < 0)
				{
					return Current < 0;
				}
				return false;
			}
			return true;
		}
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUISprite)),
			(2, typeof(UUISprite)),
			(3, typeof(UUIItem))
		};
	}

	protected override void OnStart()
	{
		((UUIItem)GetSprite(1)).SetUIActive(false);
	}

	public void SetDirection(int direction)
	{
		Direction = direction;
	}

	public void SetLimit(int limit)
	{
		Limit = limit;
		GetText(0).SetText(limit.ToString(), true);
	}

	public void SetCurrentValue(int current)
	{
		UUISprite sprite = GetSprite(2);
		UUIItem item = GetItem(3);
		Current = current;
		bool isActive = IsActive;
		item.SetUIActive(isActive);
		((UUIItem)sprite).SetUIActive(isActive);
		if (isActive)
		{
			float num = MathUtils.Instance.Clamp((float)current / (float)Limit, 0f, 1f);
			sprite.SetFillAmount(num);
			float anchorOffsetX = ((UUIItem)sprite).GetWidth() * num * (float)Direction;
			item.SetAnchorOffsetX(anchorOffsetX);
		}
	}

	public void SetPreviewValue(int changeValue)
	{
		if (changeValue <= 0)
		{
			float num = (IsActive ? ((float)Current / (float)Limit) : 0f);
			UUISprite sprite = GetSprite(2);
			UUISprite sprite2 = GetSprite(1);
			if (Direction > 0)
			{
				float num2 = (float)MathUtils.Instance.Clamp(Current + changeValue, 0, Limit) / (float)Limit;
				sprite.SetFillAmount(num2);
				((UUIItem)sprite).SetUIActive(num2 > 0f);
				sprite2.SetFillAmount(num);
				((UUIItem)sprite2).SetUIActive(num > 0f);
			}
			else
			{
				float num3 = (float)MathUtils.Instance.Clamp(Current + changeValue, Limit, 0) / (float)Limit;
				sprite.SetFillAmount(num);
				((UUIItem)sprite).SetUIActive(num > 0f);
				sprite2.SetFillAmount(num3);
				((UUIItem)sprite2).SetUIActive(num3 > 0f);
			}
		}
	}

	public void ClosePreviewValue()
	{
		((UUIItem)GetSprite(1)).SetUIActive(false);
		SetCurrentValue(Current);
	}
}
