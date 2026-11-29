using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Plot.PlotView;

public class PlotHintView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	private enum EChildComp
	{
		ContentText,
		AniStart
	}

	private Dictionary<int, List<ULGUIPlayTweenComponent>>? TweenAnimMap;

	private readonly List<FLGUIDelegateHandleWrapper> AnimCompleteHandles = new List<FLGUIDelegateHandleWrapper>();

	private readonly List<Action> AnimCompleteCallbacks = new List<Action>();

	private int TotalAnimCount;

	private int CompletedAnimCount;

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		TransitionPopupViewParams transitionPopupViewParams = OpenParam as TransitionPopupViewParams;
		UUIText text = GetText(0);
		if (transitionPopupViewParams?.Style != null)
		{
			string styleTitle = GetStyleTitle(transitionPopupViewParams.Style);
			if (!string.IsNullOrEmpty(styleTitle))
			{
				if (text != null)
				{
					text.ShowTextNew(styleTitle);
				}
			}
			else if (text != null)
			{
				((UUIItem)text).SetUIActive(false);
			}
			InitTweenAnim(1);
			return;
		}
		Nullable val = ((transitionPopupViewParams != null && transitionPopupViewParams.BoardId.HasValue) ? ConfigTransitionPopupById.GetConfig(transitionPopupViewParams.BoardId.Value, true) : ((Nullable)null));
		if (!val.HasValue)
		{
			if (text != null)
			{
				((UUIItem)text).SetUIActive(false);
			}
			return;
		}
		TransitionPopup value = val.Value;
		if (!string.IsNullOrEmpty(value.Title))
		{
			if (text != null)
			{
				value = val.Value;
				text.ShowTextNew(value.Title);
			}
		}
		else if (text != null)
		{
			((UUIItem)text).SetUIActive(false);
		}
		InitTweenAnim(1);
	}

	private string? GetStyleTitle(ITransitionPopupStyle style)
	{
		ITransitionPopupLeftTopTip val = (ITransitionPopupLeftTopTip)(object)((style is ITransitionPopupLeftTopTip) ? style : null);
		if (val == null)
		{
			ITransitionPopupLeftBottomTransition val2 = (ITransitionPopupLeftBottomTransition)(object)((style is ITransitionPopupLeftBottomTransition) ? style : null);
			if (val2 != null)
			{
				return val2.TitleText;
			}
			return null;
		}
		return val.TitleText;
	}

	private void InitTweenAnim(int componentType)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		List<ULGUIPlayTweenComponent> list = new List<ULGUIPlayTweenComponent>();
		TArray<UActorComponent> val = ((UActorComponent)GetItem(componentType)).GetOwner().K2_GetComponentsByClass(TSubclassOf<UActorComponent>.op_Implicit(ULGUIPlayTweenComponent.StaticClass()));
		int num = val.Num();
		for (int i = 0; i < num; i++)
		{
			UActorComponent val2 = val.Get(i);
			list.Add((ULGUIPlayTweenComponent)(object)((val2 is ULGUIPlayTweenComponent) ? val2 : null));
		}
		if (TweenAnimMap == null)
		{
			TweenAnimMap = new Dictionary<int, List<ULGUIPlayTweenComponent>>();
		}
		TweenAnimMap.Add(componentType, list);
	}

	protected override void OnAfterShow()
	{
		if (TweenAnimMap == null || !TweenAnimMap.TryGetValue(1, out List<ULGUIPlayTweenComponent> value) || value.Count <= 0)
		{
			return;
		}
		TotalAnimCount = value.Count;
		CompletedAnimCount = 0;
		for (int i = 0; i < value.Count; i++)
		{
			ULGUIPlayTweenComponent val = value[i];
			ULGUIPlayTween playTween = val.GetPlayTween();
			if (playTween != null)
			{
				Action action = CreateAnimCompleteCallback(i);
				AnimCompleteCallbacks.Add(action);
				FLGUIPlayTweenCompleteDynamicDelegate val2 = DelegateUtils.ToManualReleaseDelegate<FLGUIPlayTweenCompleteDynamicDelegate>((Delegate)action);
				FLGUIDelegateHandleWrapper item = playTween.RegisterOnComplete(ref val2);
				AnimCompleteHandles.Add(item);
				val.Play();
			}
		}
	}

	private Action CreateAnimCompleteCallback(int index)
	{
		return () =>
		{
			OnAnimComplete(index);
		};
	}

	private void OnAnimComplete(int index)
	{
		CompletedAnimCount++;
		if (CompletedAnimCount >= TotalAnimCount)
		{
			CloseMe();
		}
	}

	protected override void OnBeforeDestroy()
	{
		if (TweenAnimMap != null && TweenAnimMap.TryGetValue(1, out List<ULGUIPlayTweenComponent> value) && value.Count > 0)
		{
			for (int i = 0; i < AnimCompleteHandles.Count; i++)
			{
				FLGUIDelegateHandleWrapper val = AnimCompleteHandles[i];
				if (((UnrealObject)val).IsValid() && i < value.Count)
				{
					ULGUIPlayTween playTween = value[i].GetPlayTween();
					if (playTween != null)
					{
						playTween.UnregisterOnComplete(ref val);
					}
				}
			}
		}
		AnimCompleteHandles.Clear();
		foreach (Action animCompleteCallback in AnimCompleteCallbacks)
		{
			DelegateUtils.ReleaseManualReleaseDelegate((Delegate)animCompleteCallback);
		}
		AnimCompleteCallbacks.Clear();
	}
}
