using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnrealEngine;

public class AimUnit : HudUnitBase
{
	private enum EChildType
	{
		AnimNode,
		RingUpL,
		RingDownL,
		RingUpR,
		RingDownR,
		Dot,
		LineUp,
		LineDown,
		ArrowUp,
		ArrowDown,
		LineL,
		LineR,
		LineNode
	}

	private const int CloseAnimTime = 200;

	private const int MaxByte = 255;

	private static readonly FColor ColorWhite = new FColor(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue);

	private static readonly FColor ColorRed = new FColor(byte.MaxValue, (byte)0, (byte)0, byte.MaxValue);

	private EAimStatus AimStatus;

	private bool TargetVisible;

	private UUISprite[]? ColorSpriteList;

	private bool IsRedColor;

	private LevelSequencePlayer? LevelSequencePlayer;

	private TimerHandle? CloseTimerId;

	protected override void OnRegisterComponent()
	{
		int num = 13;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		num2++;
		span[num2] = (2, typeof(UUISprite));
		num2++;
		span[num2] = (3, typeof(UUISprite));
		num2++;
		span[num2] = (4, typeof(UUISprite));
		num2++;
		span[num2] = (5, typeof(UUISprite));
		num2++;
		span[num2] = (6, typeof(UUISprite));
		num2++;
		span[num2] = (7, typeof(UUISprite));
		num2++;
		span[num2] = (8, typeof(UUISprite));
		num2++;
		span[num2] = (9, typeof(UUISprite));
		num2++;
		span[num2] = (10, typeof(UUISprite));
		num2++;
		span[num2] = (11, typeof(UUISprite));
		num2++;
		span[num2] = (12, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		ColorSpriteList = new UUISprite[11]
		{
			GetSprite(1),
			GetSprite(2),
			GetSprite(3),
			GetSprite(4),
			GetSprite(5),
			GetSprite(6),
			GetSprite(7),
			GetSprite(8),
			GetSprite(9),
			GetSprite(10),
			GetSprite(11)
		};
		LevelSequencePlayer = new LevelSequencePlayer(RootItem);
	}

	protected override void OnBeforeDestroy()
	{
		LevelSequencePlayer?.Clear();
		LevelSequencePlayer = null;
		ClearCloserTimer();
	}

	public void SetTargetVisible(bool visible, bool immediately)
	{
		TargetVisible = visible;
		ClearCloserTimer();
		if (!immediately && !visible && GetActive() && AimStatus != EAimStatus.None)
		{
			SetAimStatus(EAimStatus.None);
			return;
		}
		if (visible)
		{
			LevelSequencePlayer.StopCurrentSequence();
			GetItem(0).SetAlpha(1f);
		}
		SetVisible(visible);
	}

	public bool GetTargetVisible()
	{
		return TargetVisible;
	}

	public void SetAimStatus(EAimStatus status)
	{
		if (AimStatus != status)
		{
			switch (status)
			{
			case EAimStatus.None:
				SetCloseAim();
				break;
			case EAimStatus.NoTarget:
				SetNormalAim();
				break;
			case EAimStatus.Target:
				SetTargetAim();
				break;
			case EAimStatus.Weakness:
				SetWeaknessAim();
				break;
			}
			AimStatus = status;
		}
	}

	private void SetNormalAim()
	{
		SetRedColor(isRedColor: false);
		SetArrowVisible(visible: false);
		if (AimStatus == EAimStatus.Weakness)
		{
			PlayAnim("Change", playReverse: true);
		}
		else if (AimStatus == EAimStatus.None)
		{
			PlayAnim("Start1");
		}
	}

	private void SetTargetAim()
	{
		SetRedColor(isRedColor: true);
		SetArrowVisible(visible: false);
		if (AimStatus == EAimStatus.Weakness)
		{
			PlayAnim("Change", playReverse: true);
		}
		else if (AimStatus == EAimStatus.None)
		{
			PlayAnim("Start1");
		}
	}

	private void SetWeaknessAim()
	{
		SetRedColor(isRedColor: true);
		SetArrowVisible(visible: true);
		if (AimStatus == EAimStatus.Target || AimStatus == EAimStatus.NoTarget)
		{
			PlayAnim("Change");
		}
		else if (AimStatus == EAimStatus.None)
		{
			PlayAnim("Start2");
		}
	}

	private void SetCloseAim()
	{
		PlayAnim("close");
		StartCloseTimer();
	}

	private void PlayAnim(string sequenceName, bool playReverse = false)
	{
		ClearCloserTimer();
		LevelSequencePlayer.StopCurrentSequence();
		LevelSequencePlayer.PlaySequencePurely(sequenceName, blockClick: false, playReverse);
	}

	public override void SetActive(bool visibility)
	{
		if (!visibility || TargetVisible)
		{
			base.SetActive(visibility);
		}
	}

	private void StartCloseTimer()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected Obj, but got Unknown
		CloseTimerId = TimerSystem.Instance.Delay((TTimerAction)((float id) =>
		{
			SetActive(visibility: false);
			CloseTimerId = null;
		}), 200f, (Stat)null, (string)null, true, 1f);
	}

	private void ClearCloserTimer()
	{
		if (CloseTimerId != null)
		{
			TimerSystem.Instance.Remove(CloseTimerId);
			CloseTimerId = null;
		}
	}

	private void SetRedColor(bool isRedColor)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		if (IsRedColor != isRedColor)
		{
			IsRedColor = isRedColor;
			FColor color = (IsRedColor ? ColorRed : ColorWhite);
			UUISprite[] colorSpriteList = ColorSpriteList;
			for (int i = 0; i < colorSpriteList.Length; i++)
			{
				((UUIItem)colorSpriteList[i]).SetColor(color);
			}
		}
	}

	private void SetArrowVisible(bool visible)
	{
		((UUIItem)GetSprite(6)).SetAlpha((float)((!visible) ? 1 : 0));
		((UUIItem)GetSprite(7)).SetAlpha((float)((!visible) ? 1 : 0));
		((UUIItem)GetSprite(8)).SetAlpha((float)(visible ? 1 : 0));
		((UUIItem)GetSprite(9)).SetAlpha((float)(visible ? 1 : 0));
	}

	public void SetArrowLineVisible(bool visible)
	{
		UUIItem? item = GetItem(12);
		if (item != null)
		{
			item.SetUIActive(visible);
		}
	}

	static AimUnit()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
	}
}
