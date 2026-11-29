using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class GolemHackingTipsPopGrid : UiPanelBase
{
	private const int PIXEL_OFFSET = 60;

	private const int GRID_WIDTH = 135;

	private const int INTERVAL_TIME = 250;

	protected string Code = "";

	protected int Index;

	protected int NextIndex = -1;

	protected Vector Position = Vector.Create(0.0, 0.0, 0.0);

	protected int Size;

	private LevelSequencePlayer? SequencePlayer;

	private TimerHandle? DelayTimerHandle;

	public GolemHackingTipsPopGrid(GolemHackingTipsGirdInfo param)
	{
		Code = param.Code;
		Index = param.Index;
		NextIndex = param.NextIndex;
		Position.X = param.PosX;
		Position.Y = param.PosY;
		Position.Z = param.PosZ;
		Size = param.Size;
	}

	protected override void OnRegisterComponent()
	{
		int num = 6;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		num2++;
		span[num2] = (2, typeof(UUISprite));
		num2++;
		span[num2] = (3, typeof(UUISprite));
		num2++;
		span[num2] = (4, typeof(UUISprite));
		num2++;
		span[num2] = (5, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		SequencePlayer = new LevelSequencePlayer(GetRootItem());
		UUIText? text = GetText(5);
		if (text != null)
		{
			text.SetText(Code, true);
		}
		UUIItem? rootItem = GetRootItem();
		FVector val = Position.ToUeVectorOld();
		rootItem.SetLGUISpaceAbsolutePosition(ref val);
		InitLine();
	}

	protected override void OnBeforeDestroy()
	{
		ClearDelayTimer();
		SequencePlayer?.Clear();
		SequencePlayer = null;
	}

	private void ClearDelayTimer()
	{
		if (DelayTimerHandle != null)
		{
			if (DelayTimerHandle.Valid())
			{
				TimerSystem.Instance.Remove(DelayTimerHandle);
			}
			DelayTimerHandle = null;
		}
	}

	public void PlayAnim(int index)
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Expected Obj, but got Unknown
		ClearDelayTimer();
		int num = index * 250;
		if (num == 0)
		{
			SequencePlayer?.PlayOrReplaySequenceByName("Notice");
			return;
		}
		DelayTimerHandle = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
		{
			SequencePlayer?.PlayOrReplaySequenceByName("Notice");
		}), (float)num, (Stat)null, (string)null, true, 1f);
	}

	protected void InitLine()
	{
		if (NextIndex == -1)
		{
			return;
		}
		int num = Index % Size;
		int num2 = Index / Size;
		int num3 = NextIndex % Size;
		int num4 = NextIndex / Size - num2;
		int num5 = num3 - num;
		UUISprite? sprite = GetSprite(1);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(num4 > 0);
		}
		UUISprite? sprite2 = GetSprite(0);
		if (sprite2 != null)
		{
			((UUIItem)sprite2).SetUIActive(num4 < 0);
		}
		UUISprite? sprite3 = GetSprite(3);
		if (sprite3 != null)
		{
			((UUIItem)sprite3).SetUIActive(num5 > 0);
		}
		UUISprite? sprite4 = GetSprite(2);
		if (sprite4 != null)
		{
			((UUIItem)sprite4).SetUIActive(num5 < 0);
		}
		if (num5 > 0)
		{
			int num6 = 135 * (num5 - 1) + 60;
			UUISprite? sprite5 = GetSprite(3);
			if (sprite5 != null)
			{
				((UUIItem)sprite5).SetWidth((float)num6);
			}
		}
		else if (num5 < 0)
		{
			int num7 = 135 * (-num5 - 1) + 60;
			UUISprite? sprite6 = GetSprite(2);
			if (sprite6 != null)
			{
				((UUIItem)sprite6).SetWidth((float)num7);
			}
		}
		if (num4 > 0)
		{
			int num8 = 135 * (num4 - 1) + 60;
			UUISprite? sprite7 = GetSprite(1);
			if (sprite7 != null)
			{
				((UUIItem)sprite7).SetWidth((float)num8);
			}
		}
		else if (num4 < 0)
		{
			int num9 = 135 * (-num4 - 1) + 60;
			UUISprite? sprite8 = GetSprite(0);
			if (sprite8 != null)
			{
				((UUIItem)sprite8).SetWidth((float)num9);
			}
		}
	}
}
