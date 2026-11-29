using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolMapLocationItem : UiPanelBase
{
	private class EComponents
	{
		public const int TxtContent = 0;

		public const int UiItemSolarSchoolRedPoint = 1;

		public const int TexIcon = 2;

		public const int PnlAffinityRedPoint = 3;
	}

	private bool NormalRedPointActive;

	private LevelSequencePlayer? SequencePlayer;

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUITexture));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		SequencePlayer = new LevelSequencePlayer(RootItem);
		SequencePlayer.PlayLevelSequenceByName("Loop");
		UUIItem? item = GetItem(1);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		UUIItem? item2 = GetItem(3);
		if (item2 != null)
		{
			item2.SetUIActive(false);
		}
	}

	public void SetLocationName(string txtId, int debugId = 0)
	{
		UUIText text = GetText(0);
		LguiUtil.Instance.TrySetLocalTextNew(text, txtId);
	}

	public void SetLocationIcon(string? iconPath)
	{
		bool flag = !string.IsNullOrEmpty(iconPath);
		UUITexture? texture = GetTexture(2);
		if (texture != null)
		{
			((UUIItem)texture).SetUIActive(flag);
		}
		if (flag)
		{
			SetTextureByPath(iconPath, GetTexture(2));
		}
	}

	public void SetRedDotActive(bool normalRedPointActive, bool affinityRedPointActive)
	{
		NormalRedPointActive = normalRedPointActive && !affinityRedPointActive;
		UUIItem? item = GetItem(1);
		if (item != null)
		{
			item.SetUIActive(NormalRedPointActive);
		}
		UUIItem? item2 = GetItem(3);
		if (item2 != null)
		{
			item2.SetUIActive(affinityRedPointActive);
		}
	}

	public UUIItem? GetRedDotItem()
	{
		if (NormalRedPointActive)
		{
			return GetItem(1);
		}
		return null;
	}
}
