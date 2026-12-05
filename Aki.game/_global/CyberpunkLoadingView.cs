using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class CyberpunkLoadingView(UiViewInfo viewInfo) : LoadingViewBase(viewInfo)
{
	private class ECyberpunkLoadingDefine
	{
		public const int TextureProgress = 0;

		public const int SpriteIcon = 1;
	}

	private const float ICON_ROTATION_SPEED = 90f;

	private float IconRotationAngle;

	private readonly Rotator IconRotator = Rotator.Create(0f, 0f, 0f);

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		ComponentRegisterInfos = list;
	}

	protected override void UpdateProgressRate(float rate)
	{
		UUISprite? sprite = GetSprite(0);
		if (sprite != null)
		{
			sprite.SetFillAmount(rate);
		}
	}

	protected override void UpdateProgressValue(float value)
	{
	}

	protected override void OnTick(float delta)
	{
		base.OnTick(delta);
		TickIconRotation(delta);
	}

	private void TickIconRotation(float delta)
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		IconRotationAngle = (IconRotationAngle + 90f * delta / 1000f) % 360f;
		UUISprite sprite = GetSprite(1);
		if (sprite != null)
		{
			IconRotator.Yaw = IconRotationAngle;
			FRotator val = IconRotator.ToUeRotator();
			((UUIItem)sprite).SetUIRelativeRotation(ref val);
		}
	}
}
