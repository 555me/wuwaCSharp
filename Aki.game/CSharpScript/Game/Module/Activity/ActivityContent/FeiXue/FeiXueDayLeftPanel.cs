using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.FeiXue;

public class FeiXueDayLeftPanel : UiPanelBase
{
	private string FrameLockColor = "#FFFFFFFF";

	private string FrameFinishColor = "#F8EB57FF";

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUISprite)),
			(1, typeof(UUISprite))
		};
	}

	public void SetPanelItemActive(bool isFinish)
	{
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		((UUIItem)GetSprite(1)).SetUIActive(true);
		if (isFinish)
		{
			UUISprite? sprite = GetSprite(0);
			if (sprite != null)
			{
				((UUIItem)sprite).SetUIActive(true);
			}
			((UUIItem)GetSprite(1)).SetColor(FColor.FromHex(FrameFinishColor));
		}
		else
		{
			UUISprite? sprite2 = GetSprite(0);
			if (sprite2 != null)
			{
				((UUIItem)sprite2).SetUIActive(false);
			}
			((UUIItem)GetSprite(1)).SetColor(FColor.FromHex(FrameLockColor));
		}
	}

	public void SetAllFinishState()
	{
		UUISprite? sprite = GetSprite(0);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(false);
		}
		UUISprite? sprite2 = GetSprite(1);
		if (sprite2 != null)
		{
			((UUIItem)sprite2).SetUIActive(false);
		}
	}
}
