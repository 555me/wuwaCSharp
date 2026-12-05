using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.CiacconaGal;

public class CiacconaGalStepTextItem : UiPanelBase
{
	private class EComponentDefine
	{
		public const int TextContent = 0;
	}

	private ULGUIPlayTweenComponent? AnimComp;

	private UUIText? TextContent;

	private FLGUIPlayTweenCompleteDynamicDelegate? OnAnimEndDelegate;

	private FLGUIDelegateHandleWrapper? OnAnimEndDelegateWrapper;

	private CiacconaGalTextAnimHandler? AnimHandler;

	private TimerHandle? AnimDelayTimerHandle;

	protected override void OnRegisterComponent()
	{
		int num = 1;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int index = 0;
		span[index] = (0, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Expected Obj, but got Unknown
		TextContent = GetText(0);
		AnimComp = (ULGUIPlayTweenComponent)((UActorComponent)TextContent).GetOwner().GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(ULGUIPlayTweenComponent.StaticClass()));
		OnAnimEndDelegate = DelegateUtils.ToManualReleaseDelegate<FLGUIPlayTweenCompleteDynamicDelegate>((Delegate)new Action(OnAnimEnd));
		OnAnimEndDelegateWrapper = AnimComp.GetPlayTween().RegisterOnComplete(ref OnAnimEndDelegate);
		AnimHandler = new CiacconaGalTextAnimHandler(AnimComp);
	}

	protected override void OnBeforeDestroy()
	{
		ULGUIPlayTweenComponent? animComp = AnimComp;
		if (animComp != null)
		{
			ULGUIPlayTween playTween = animComp.GetPlayTween();
			if (playTween != null)
			{
				playTween.UnregisterOnComplete(ref OnAnimEndDelegateWrapper);
			}
		}
		DelegateUtils.ReleaseManualReleaseDelegate((Delegate)new Action(OnAnimEnd));
		OnAnimEndDelegateWrapper = null;
		ULGUIPlayTweenComponent? animComp2 = AnimComp;
		if (animComp2 != null)
		{
			animComp2.Stop();
		}
		if (AnimDelayTimerHandle != null && TimerSystem.Instance.Has(AnimDelayTimerHandle))
		{
			TimerSystem.Instance.Remove(AnimDelayTimerHandle);
			AnimDelayTimerHandle = null;
		}
	}

	public void Refresh(CiacconaGalStepData data)
	{
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Expected Obj, but got Unknown
		LguiUtil.Instance.SetLocalTextNew(TextContent, data.TalkTid);
		if (data.Id == CiacconaGalController.Instance.GalPlayer.CurHandlingStepId)
		{
			UUIText? textContent = TextContent;
			Nullable val = ((UUIItem)TextContent).changeColor;
			((UUIItem)textContent).SetChangeColor(false, ref val);
			if (CiacconaGalController.Instance.GalPlayer.HasPlayedStepAnim(data.Id))
			{
				return;
			}
			((UUIItem)TextContent).SetUIActive(false);
			AnimHandler.SetData(data);
			CiacconaGalController.Instance.GalPlayer.SetAnimHandler(AnimHandler);
			AnimHandler.Play();
			if (AnimDelayTimerHandle != null && TimerSystem.Instance.Has(AnimDelayTimerHandle))
			{
				TimerSystem.Instance.Remove(AnimDelayTimerHandle);
				AnimDelayTimerHandle = null;
			}
			AnimDelayTimerHandle = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
			{
				if (TextContent != null && ((UnrealObject)TextContent).IsValid())
				{
					((UUIItem)TextContent).SetUIActive(true);
				}
			}), 100f, (Stat)null, (string)null, true, 1f);
		}
		else
		{
			((UUIItem)TextContent).SetUIActive(true);
			UUIText? textContent2 = TextContent;
			Nullable val = ((UUIItem)TextContent).changeColor;
			((UUIItem)textContent2).SetChangeColor(true, ref val);
		}
	}

	private void OnAnimEnd()
	{
		CiacconaGalController.Instance.GalPlayer.OnAnimEnd();
	}
}
