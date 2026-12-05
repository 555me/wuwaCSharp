using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Core.Common;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class GolemHackingMatrixCodeButton : GridProxyAbstract<GolemHackingGridInfo>
{
	private enum EDefine
	{
		Btn,
		PanelHolder,
		PanelBtnContent,
		SpriteMatrixBg,
		SpriteTipsFrame,
		TxtCode,
		SpriteFakeHover
	}

	public GolemHackingGridInfo CurData;

	public Action<int>? OnHoverCallback;

	public Action<int>? OnUnHoverCallback;

	public Action<int>? OnClickedCallback;

	private LevelSequencePlayer? SequencePlayer;

	private TimerHandle? TimerHandle;

	protected GolemHackingGameProxy Proxy;

	public GolemHackingMatrixCodeButton(GolemHackingGameProxy proxy)
	{
		Proxy = proxy;
	}

	protected override void OnRegisterComponent()
	{
		int num = 7;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUISprite));
		num2++;
		span[num2] = (4, typeof(UUISprite));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUISprite));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnClicked));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		SequencePlayer = new LevelSequencePlayer(GetRootItem());
		if (!Info.Instance.IsMobileInputModel() || Info.Instance.IsInGamepad())
		{
			UUIButtonComponent? button = GetButton(0);
			if (button != null)
			{
				button.OnPointEnterCallBack.Bind((Action)OnHovered);
			}
			UUIButtonComponent? button2 = GetButton(0);
			if (button2 != null)
			{
				button2.OnPointExitCallBack.Bind((Action)OnUnHovered);
			}
			return;
		}
		UUIButtonComponent? button3 = GetButton(0);
		if (button3 != null)
		{
			button3.OnPointDownCallBack.Bind((Action)OnMobilePointDown);
		}
		UUIButtonComponent? button4 = GetButton(0);
		if (button4 != null)
		{
			button4.OnPointUpCallBack.Bind((Action)OnMobilePointUp);
		}
		UUIButtonComponent? button5 = GetButton(0);
		if (button5 != null)
		{
			button5.OnPointCancelCallBack.Bind((Action)OnMobilePointCancel);
		}
		UUIButtonComponent? button6 = GetButton(0);
		if (button6 != null)
		{
			button6.OnPointEnterCallBack.Bind((Action)OnMobilePointEnter);
		}
		UUIButtonComponent? button7 = GetButton(0);
		if (button7 != null)
		{
			button7.OnPointExitCallBack.Bind((Action)OnMobilePointExit);
		}
	}

	protected override void OnBeforeDestroy()
	{
		SequencePlayer?.Clear();
		SequencePlayer = null;
		if (!Info.Instance.IsMobileInputModel() || Info.Instance.IsInGamepad())
		{
			UUIButtonComponent? button = GetButton(0);
			if (button != null)
			{
				((FScriptDelegate)button.OnPointEnterCallBack).Unbind();
			}
			UUIButtonComponent? button2 = GetButton(0);
			if (button2 != null)
			{
				((FScriptDelegate)button2.OnPointExitCallBack).Unbind();
			}
			return;
		}
		UUIButtonComponent? button3 = GetButton(0);
		if (button3 != null)
		{
			((FScriptDelegate)button3.OnPointDownCallBack).Unbind();
		}
		UUIButtonComponent? button4 = GetButton(0);
		if (button4 != null)
		{
			((FScriptDelegate)button4.OnPointUpCallBack).Unbind();
		}
		UUIButtonComponent? button5 = GetButton(0);
		if (button5 != null)
		{
			((FScriptDelegate)button5.OnPointCancelCallBack).Unbind();
		}
		UUIButtonComponent? button6 = GetButton(0);
		if (button6 != null)
		{
			((FScriptDelegate)button6.OnPointEnterCallBack).Unbind();
		}
		UUIButtonComponent? button7 = GetButton(0);
		if (button7 != null)
		{
			((FScriptDelegate)button7.OnPointExitCallBack).Unbind();
		}
	}

	public override void Refresh(GolemHackingGridInfo data, bool isSelected, int gridIndex)
	{
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Expected Obj, but got Unknown
		CurData = data;
		int indexDistance = Proxy.GetIndexDistance(data.Index);
		if (TimerHandle != null)
		{
			if (TimerHandle.Valid())
			{
				TimerSystem.Instance.Remove(TimerHandle);
			}
			TimerHandle = null;
		}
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
		string animName = (Proxy.IsRestart ? "Reset" : "Start");
		if (indexDistance <= 0)
		{
			SequencePlayer?.PlayOrReplaySequenceByName(animName);
		}
		else
		{
			int num = indexDistance * 20;
			TimerHandle = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
			{
				SequencePlayer?.PlayOrReplaySequenceByName(animName);
			}), (float)num, (Stat)null, (string)null, true, 1f);
		}
		UpdateState();
	}

	public void UpdateState()
	{
		UUIItem? item = GetItem(1);
		if (item != null)
		{
			item.SetUIActive(CurData.IsUsed);
		}
		UUIItem? item2 = GetItem(2);
		if (item2 != null)
		{
			item2.SetUIActive(!CurData.IsUsed);
		}
		if (!CurData.IsUsed)
		{
			UUIText? text = GetText(5);
			if (text != null)
			{
				text.SetText(CurData.Code, true);
			}
		}
	}

	public void OnCodeHover(string value)
	{
		UUISprite? sprite = GetSprite(4);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(CurData.Code == value);
		}
	}

	public void OnCodeUnHover()
	{
		UUISprite? sprite = GetSprite(4);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(false);
		}
	}

	public void UpdateBtnActiveState()
	{
		UUIButtonComponent? button = GetButton(0);
		if (button != null)
		{
			((UUISelectableComponent)button).SetSelfInteractive(Proxy.CheckMatrixBtnSelfInteractive(CurData.Index));
		}
	}

	public void SetHoverFakeVisibility(bool visible)
	{
		UUISprite? sprite = GetSprite(6);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(visible && !CurData.IsUsed);
		}
	}

	private void OnClicked()
	{
		UUIButtonComponent? button = GetButton(0);
		if (button != null && ((UUISelectableComponent)button).GetSelfInteractive() && Proxy.CheckCanInteractive() && (Proxy.MatrixPressingTime == 0.0 || !(Time.Instance.Now - Proxy.MatrixPressingTime > 400.0)) && !CurData.IsUsed)
		{
			CurData.IsUsed = true;
			UpdateState();
			SequencePlayer?.PlayOrReplaySequenceByName("Sle");
			OnClickedCallback?.Invoke(CurData.Index);
		}
	}

	private void OnHovered()
	{
		OnHoverCallback?.Invoke(CurData.Index);
	}

	private void OnUnHovered()
	{
		OnUnHoverCallback?.Invoke(CurData.Index);
	}

	private void OnMobilePointDown()
	{
		Proxy.IsMatrixPressing = true;
		Proxy.MatrixPressingTime = Time.Instance.Now;
		OnHoverCallback?.Invoke(CurData.Index);
	}

	private void OnMobilePointUp()
	{
		Proxy.IsMatrixPressing = false;
		OnUnHoverCallback?.Invoke(CurData.Index);
	}

	private void OnMobilePointCancel()
	{
		Proxy.IsMatrixPressing = false;
		OnUnHoverCallback?.Invoke(CurData.Index);
	}

	private void OnMobilePointEnter()
	{
		if (Proxy.IsMatrixPressing)
		{
			OnHoverCallback?.Invoke(CurData.Index);
		}
	}

	private void OnMobilePointExit()
	{
		if (Proxy.IsMatrixPressing)
		{
			OnUnHoverCallback?.Invoke(CurData.Index);
		}
	}

	public UUIItem? GetFirstUiItemWithNavListener()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		UUIItem rootItem = GetRootItem();
		AActor owner = ((UActorComponent)rootItem).GetOwner();
		if (owner == null)
		{
			return null;
		}
		UClassStackOnlyPtr val = TsUiNavigationBehaviorListener.StaticClass();
		if (owner.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(val)) != null)
		{
			return rootItem;
		}
		TArray<AActor> val2 = new TArray<AActor>();
		owner.GetAttachedActorDescendants(ref val2, true);
		int num = val2.Num();
		for (int i = 0; i < num; i++)
		{
			AActor val3 = val2.Get(i);
			if (val3 != null && ((UnrealObject)val3).IsValid() && val3.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(val)) != null)
			{
				UActorComponent componentByClass = val3.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIItem.StaticClass()));
				UUIItem val4 = (UUIItem)(object)((componentByClass is UUIItem) ? componentByClass : null);
				if (val4 != null)
				{
					return val4;
				}
			}
		}
		return null;
	}
}
