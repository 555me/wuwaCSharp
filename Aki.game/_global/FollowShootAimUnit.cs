using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnrealEngine;

public class FollowShootAimUnit : HudUnitBase
{
	private enum EChildType
	{
		AimTexture1,
		AimTexture2,
		AimTexture3,
		AimTexture4,
		AimTexture5,
		AimTexture6,
		AimTexture7,
		AimTexture8,
		AimTexture9,
		AnimStart,
		AnimStop
	}

	private readonly List<UUIItem> IconList = new List<UUIItem>();

	private bool IsYellowState;

	private bool IsAimTarget;

	protected override void OnRegisterComponent()
	{
		int num = 11;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUITexture));
		num2++;
		span[num2] = (3, typeof(UUITexture));
		num2++;
		span[num2] = (4, typeof(UUITexture));
		num2++;
		span[num2] = (5, typeof(UUITexture));
		num2++;
		span[num2] = (6, typeof(UUITexture));
		num2++;
		span[num2] = (7, typeof(UUITexture));
		num2++;
		span[num2] = (8, typeof(UUITexture));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		base.OnStart();
		InitTweenAnim(9);
		InitTweenAnim(10);
		for (int i = 0; i <= 8; i++)
		{
			IconList.Add((UUIItem)(object)GetTexture(i));
		}
	}

	public void RefreshState(bool isYellow, bool bForce = false)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		if (IsYellowState == isYellow && !bForce)
		{
			return;
		}
		IsYellowState = isYellow;
		foreach (UUIItem icon in IconList)
		{
			bool flag = isYellow;
			Nullable val = icon.changeColor;
			icon.SetChangeColor(flag, ref val);
		}
	}

	public void SetIsAimTarget(bool isAimTarget)
	{
		if (IsAimTarget != isAimTarget)
		{
			IsAimTarget = isAimTarget;
			if (IsAimTarget)
			{
				StopTweenAnim(10);
				PlayTweenAnim(9);
			}
			else
			{
				StopTweenAnim(9);
				PlayTweenAnim(10);
			}
		}
	}
}
