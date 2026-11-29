using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.PhantomArena.Prepare.Entrance;

public class EntranceBackgroundPanel : UiPanelBase
{
	private class EBgComponent
	{
		public const int IconLeftA = 0;

		public const int IconMiddleA = 1;

		public const int IconRightA = 2;

		public const int IconLeftB = 3;

		public const int IconMiddleB = 4;

		public const int IconRightB = 5;
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUITexture)),
			(1, typeof(UUITexture)),
			(2, typeof(UUITexture)),
			(3, typeof(UUITexture)),
			(4, typeof(UUITexture)),
			(5, typeof(UUITexture))
		};
	}

	public void RefreshBg(bool isStart, int level)
	{
		switch (PhantomArenaDefine.positionGymLevel[level - 1])
		{
		case "left":
			SetLeft(isStart);
			break;
		case "middle":
			SetMiddle(isStart);
			break;
		case "right":
			SetRight(isStart);
			break;
		}
	}

	private void SetTextureById(string resourceId, UUITexture? icon)
	{
		string resourcePath = UiResourceConfig.Instance.GetResourcePath(resourceId);
		SetTextureByPath(resourcePath, icon);
	}

	public void SetLeft(bool isStart)
	{
		UUITexture icon = (isStart ? GetTexture(3) : GetTexture(0));
		UUITexture icon2 = (isStart ? GetTexture(4) : GetTexture(1));
		UUITexture icon3 = (isStart ? GetTexture(5) : GetTexture(2));
		SetTextureById("GymTabViewTextureBgLeftColor", icon);
		SetTextureById("GymTabViewTextureBgMiddleWhite", icon2);
		SetTextureById("GymTabViewTextureBgRightGray", icon3);
	}

	public void SetMiddle(bool isStart)
	{
		UUITexture icon = (isStart ? GetTexture(3) : GetTexture(0));
		UUITexture icon2 = (isStart ? GetTexture(4) : GetTexture(1));
		UUITexture icon3 = (isStart ? GetTexture(5) : GetTexture(2));
		SetTextureById("GymTabViewTextureBgLeftWhite", icon);
		SetTextureById("GymTabViewTextureBgMiddleColor", icon2);
		SetTextureById("GymTabViewTextureBgRightGray", icon3);
	}

	public void SetRight(bool isStart)
	{
		UUITexture icon = (isStart ? GetTexture(3) : GetTexture(0));
		UUITexture icon2 = (isStart ? GetTexture(4) : GetTexture(1));
		UUITexture icon3 = (isStart ? GetTexture(5) : GetTexture(2));
		SetTextureById("GymTabViewTextureBgLeftGray", icon);
		SetTextureById("GymTabViewTextureBgMiddleWhite", icon2);
		SetTextureById("GymTabViewTextureBgRightColor", icon3);
	}
}
