using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Core.Common;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class GolemHackingCodeKeyItem : GridProxyAbstract<GolemHackingCodeGridInfo>
{
	[StaticVariableRuleIgnore]
	private static readonly FColor DefaultColor = FColor.FromHex("FFFFFF");

	[StaticVariableRuleIgnore]
	private static readonly FColor SuccessColor = FColor.FromHex("0BBE77");

	[StaticVariableRuleIgnore]
	private static readonly FColor AllClearColor = FColor.FromHex("0A482A");

	[StaticVariableRuleIgnore]
	private static readonly FColor FailColor = FColor.FromHex("6F0D0D");

	protected GolemHackingGameProxy Proxy;

	protected GolemHackingCodeGridInfo GridData;

	private LevelSequencePlayer? SequencePlayer;

	private TimerHandle? DelayTimerHandle;

	public GolemHackingCodeKeyItem(GolemHackingGameProxy proxy)
	{
		Proxy = proxy;
	}

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		SequencePlayer = new LevelSequencePlayer(GetRootItem());
		UUIItem? item = GetItem(0);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		if (!Info.Instance.IsMobileInputModel() || Info.Instance.IsInGamepad())
		{
			UUIButtonComponent? button = GetButton(2);
			if (button != null)
			{
				button.OnPointEnterCallBack.Bind((Action)OnHovered);
			}
			UUIButtonComponent? button2 = GetButton(2);
			if (button2 != null)
			{
				button2.OnPointExitCallBack.Bind((Action)OnUnHovered);
			}
			return;
		}
		UUIButtonComponent? button3 = GetButton(2);
		if (button3 != null)
		{
			button3.OnPointDownCallBack.Bind((Action)OnMobilePointDown);
		}
		UUIButtonComponent? button4 = GetButton(2);
		if (button4 != null)
		{
			button4.OnPointUpCallBack.Bind((Action)OnMobilePointUp);
		}
		UUIButtonComponent? button5 = GetButton(2);
		if (button5 != null)
		{
			button5.OnPointCancelCallBack.Bind((Action)OnMobilePointCancel);
		}
		UUIButtonComponent? button6 = GetButton(2);
		if (button6 != null)
		{
			button6.OnPointEnterCallBack.Bind((Action)OnMobilePointEnter);
		}
		UUIButtonComponent? button7 = GetButton(2);
		if (button7 != null)
		{
			button7.OnPointExitCallBack.Bind((Action)OnMobilePointExit);
		}
	}

	protected override void OnBeforeDestroy()
	{
		ClearDelayTimer();
		SequencePlayer?.Clear();
		SequencePlayer = null;
		if (!Info.Instance.IsMobileInputModel() || Info.Instance.IsInGamepad())
		{
			UUIButtonComponent? button = GetButton(2);
			if (button != null)
			{
				((FScriptDelegate)button.OnPointEnterCallBack).Unbind();
			}
			UUIButtonComponent? button2 = GetButton(2);
			if (button2 != null)
			{
				((FScriptDelegate)button2.OnPointExitCallBack).Unbind();
			}
			return;
		}
		UUIButtonComponent? button3 = GetButton(2);
		if (button3 != null)
		{
			((FScriptDelegate)button3.OnPointDownCallBack).Unbind();
		}
		UUIButtonComponent? button4 = GetButton(2);
		if (button4 != null)
		{
			((FScriptDelegate)button4.OnPointUpCallBack).Unbind();
		}
		UUIButtonComponent? button5 = GetButton(2);
		if (button5 != null)
		{
			((FScriptDelegate)button5.OnPointCancelCallBack).Unbind();
		}
		UUIButtonComponent? button6 = GetButton(2);
		if (button6 != null)
		{
			((FScriptDelegate)button6.OnPointEnterCallBack).Unbind();
		}
		UUIButtonComponent? button7 = GetButton(2);
		if (button7 != null)
		{
			((FScriptDelegate)button7.OnPointExitCallBack).Unbind();
		}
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

	public override void Refresh(GolemHackingCodeGridInfo data, bool isSelected, int gridIndex)
	{
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Expected Obj, but got Unknown
		GridData = data;
		ClearDelayTimer();
		string animName = (Proxy.IsRestart ? "Reset" : "Start");
		LevelSequencePlayer? sequencePlayer = SequencePlayer;
		if (sequencePlayer != null && sequencePlayer.IsPlayingSequence("Reset"))
		{
			SequencePlayer.StopSequenceByKey("Reset", needEvent: false, toLastFrame: true);
		}
		LevelSequencePlayer? sequencePlayer2 = SequencePlayer;
		if (sequencePlayer2 != null && sequencePlayer2.IsPlayingSequence("Start"))
		{
			SequencePlayer.StopSequenceByKey("Start", needEvent: false, toLastFrame: true);
		}
		if (data.AnimIndex > 0)
		{
			int num = (data.AnimIndex - 1) * 20;
			if (num <= 0)
			{
				SequencePlayer?.PlayOrReplaySequenceByName(animName);
			}
			else
			{
				DelayTimerHandle = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
				{
					SequencePlayer?.PlayOrReplaySequenceByName(animName);
					DelayTimerHandle = null;
				}), (float)num, (Stat)null, (string)null, true, 1f);
			}
		}
		UpdateInfo();
	}

	public void UpdateInfo()
	{
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		UUIText text = GetText(1);
		text.SetText(GridData.Code, true);
		if (!StringUtils.IsBlank(GridData.Code))
		{
			if (GridData.BarState == EGolemHackingBarState.Default)
			{
				((UUIItem)text).SetColor(GridData.Correct ? SuccessColor : DefaultColor);
			}
			else if (GridData.BarState == EGolemHackingBarState.Success)
			{
				((UUIItem)text).SetColor(AllClearColor);
			}
			else
			{
				((UUIItem)text).SetColor(FailColor);
			}
		}
	}

	public void OnMatrixHover(string value)
	{
		UUIItem? item = GetItem(0);
		if (item != null)
		{
			item.SetUIActive(GridData.Code == value);
		}
	}

	public void OnMatrixUnHover()
	{
		UUIItem? item = GetItem(0);
		if (item != null)
		{
			item.SetUIActive(false);
		}
	}

	private void OnHovered()
	{
		Proxy.OnHoveredCodeGrid(GridData.Code);
	}

	private void OnUnHovered()
	{
		Proxy.OnUnHoveredCodeGrid();
	}

	private void OnMobilePointDown()
	{
		Proxy.IsCodePressing = true;
		Proxy.OnHoveredCodeGrid(GridData.Code);
	}

	private void OnMobilePointUp()
	{
		Proxy.IsCodePressing = false;
		Proxy.OnUnHoveredCodeGrid();
	}

	private void OnMobilePointCancel()
	{
		Proxy.IsCodePressing = false;
		Proxy.OnUnHoveredCodeGrid();
	}

	private void OnMobilePointEnter()
	{
		if (Proxy.IsCodePressing)
		{
			Proxy.OnHoveredCodeGrid(GridData.Code);
		}
	}

	private void OnMobilePointExit()
	{
		if (Proxy.IsCodePressing)
		{
			Proxy.OnUnHoveredCodeGrid();
		}
	}

	static GolemHackingCodeKeyItem()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
	}
}
