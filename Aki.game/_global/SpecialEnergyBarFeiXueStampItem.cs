using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.BattleUi.Views;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class SpecialEnergyBarFeiXueStampItem : UiPanelBase
{
	private enum EChildType
	{
		DisItem,
		ActItem,
		AniActIn,
		AniActOut,
		AniDisIn,
		AniDisOut,
		AniActMoveIn,
		AniActMoveOut
	}

	private enum EState
	{
		None,
		Dis,
		Act
	}

	protected BattleUiTweenAnimPlayer? TweenAnimPlayer;

	private EState CurState;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIItem))
		};
	}

	protected override void OnStart()
	{
		InitTweenAnim(2);
		InitTweenAnim(3);
		InitTweenAnim(4);
		InitTweenAnim(5);
		InitTweenAnim(6);
		InitTweenAnim(7);
		GetItem(0).SetUIActive(CurState == EState.Dis);
		GetItem(1).SetUIActive(CurState == EState.Act);
	}

	public void SetState(int state, bool isMoveIn)
	{
		if (CurState == (EState)state)
		{
			return;
		}
		bool flag = CurState == EState.Dis;
		bool flag2 = CurState == EState.Act;
		CurState = (EState)state;
		bool flag3 = CurState == EState.Dis;
		bool flag4 = CurState == EState.Act;
		if (flag3)
		{
			GetItem(0).SetUIActive(true);
			StopTweenAnim(5);
			PlayTweenAnim(4);
			if (flag2)
			{
				StopTweenAnim(2);
				StopTweenAnim(6);
				PlayTweenAnim(7);
			}
		}
		else if (flag4)
		{
			GetItem(1).SetUIActive(true);
			StopTweenAnim(3);
			StopTweenAnim(7);
			if (isMoveIn)
			{
				PlayTweenAnim(6);
			}
			else
			{
				PlayTweenAnim(2);
			}
			if (flag)
			{
				PlayTweenAnim(5);
			}
		}
		else if (flag2)
		{
			StopTweenAnim(2);
			StopTweenAnim(6);
			PlayTweenAnim(3);
		}
		else
		{
			StopTweenAnim(4);
			PlayTweenAnim(5);
		}
	}

	protected override void OnBeforeDestroy()
	{
		ClearAllTweenAnim();
		base.OnBeforeDestroy();
	}

	protected void InitTweenAnim(int componentType)
	{
		if (TweenAnimPlayer == null)
		{
			TweenAnimPlayer = new BattleUiTweenAnimPlayer();
		}
		TweenAnimPlayer.InitTweenAnim(componentType, GetItem(componentType));
	}

	protected void PlayTweenAnim(int componentType)
	{
		TweenAnimPlayer?.PlayTweenAnim(componentType);
	}

	protected void StopTweenAnim(int componentType)
	{
		TweenAnimPlayer?.StopTweenAnim(componentType);
	}

	protected void ClearAllTweenAnim()
	{
		TweenAnimPlayer?.Clear();
	}
}
