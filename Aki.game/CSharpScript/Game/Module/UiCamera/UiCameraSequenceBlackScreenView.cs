using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.UiCamera;

public class UiCameraSequenceBlackScreenView : UiPanelBase
{
	private const int BlackTextureComponentIndex = 0;

	protected override void OnRegisterComponent()
	{
		int num = 1;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int index = 0;
		span[index] = (0, typeof(UUITexture));
		ComponentRegisterInfos = list;
	}

	public AActor? GetBlackScreenTextureActor()
	{
		UUITexture? texture = GetTexture(0);
		if (texture == null)
		{
			return null;
		}
		return ((UActorComponent)texture).GetOwner();
	}
}
