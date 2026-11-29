using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.BigStuffedDoll.View;

public class BigStuffedRingSubItem<T> : UiPanelBase where T : Enum
{
	protected T? Type;

	protected UUITexture? TextureRing;

	protected int RingId;

	protected OneOf<BrokenRockRing, BrokenRockRingConfig> RingConfig;

	public BigStuffedRingSubItem(int RingId, OneOf<BrokenRockRing, BrokenRockRingConfig> RingConfig)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		this.RingId = RingId;
		this.RingConfig = RingConfig;
	}

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		TextureRing = GetTexture(1);
	}

	protected override void OnBeforeDestroy()
	{
		TextureRing = null;
	}
}
