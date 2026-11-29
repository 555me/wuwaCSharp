using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace Aki.Game.Module.Chronicle.View;

internal sealed class ChronicleQuestPopImage : UiPanelBase
{
	private enum EChildType
	{
		Picture,
		Locked,
		Time
	}

	private string? ImagePath;

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		((UUIItem)GetText(2)).SetUIActive(false);
	}

	public void RefreshImage(string path)
	{
		ImagePath = path;
		UUITexture picture = GetTexture(0);
		((UUIItem)picture).SetUIActive(false);
		if (string.IsNullOrEmpty(path))
		{
			return;
		}
		SetTextureByPath(path, picture, null, (bool success) =>
		{
			if (ImagePath == path && !IsDestroyOrDestroying)
			{
				((UUIItem)picture).SetUIActive(success);
			}
		});
	}

	public void RefreshState(EChronicleQuestState state)
	{
		GetItem(1).SetUIActive(state == EChronicleQuestState.Locked);
	}
}
