using System;
using System.Collections.Generic;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.BattleUi.Views;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.PianoGameplay;

public class PianoSubtitleAnimPlayer
{
	private enum EFadeEffect
	{
		None,
		Static,
		Rotate
	}

	private enum ETweenSlot
	{
		FadeIn,
		FadeOut,
		RotateIn,
		RotateOut
	}

	private readonly BattleUiTweenAnimPlayer TweenPlayer = new BattleUiTweenAnimPlayer();

	private readonly HashSet<ETweenSlot> ValidSlots = new HashSet<ETweenSlot>();

	private UUIText? TextComp;

	private UUIEffectTextAnimation? TextAnimComp;

	private bool UseThaiFade;

	private ETweenSlot? PlayingSlot;

	private Action? CompleteCallback;

	public void Init(UUIText? textComp, UUIItem? fadeIn, UUIItem? fadeOut, UUIItem? rotateIn, UUIItem? rotateOut)
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		Clear();
		if (textComp != null && ((UnrealObject)textComp).IsValid())
		{
			TextComp = textComp;
			ApplyTextLanguage();
			EventSystem.Instance.Add<string, string>(EEventName.TextLanguageChange, OnTextLanguageChange);
			AActor owner = ((UActorComponent)textComp).GetOwner();
			UActorComponent obj = ((owner != null) ? owner.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIEffectTextAnimation.StaticClass())) : null);
			TextAnimComp = (UUIEffectTextAnimation?)(object)((obj is UUIEffectTextAnimation) ? obj : null);
			InitSlot(ETweenSlot.FadeIn, fadeIn);
			InitSlot(ETweenSlot.FadeOut, fadeOut);
			InitSlot(ETweenSlot.RotateIn, rotateIn);
			InitSlot(ETweenSlot.RotateOut, rotateOut);
		}
	}

	private void OnTextLanguageChange(string oldLanguage, string newLanguage)
	{
		ApplyTextLanguage();
	}

	private void ApplyTextLanguage()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Invalid comparison between Unknown and I4
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		UseThaiFade = (int)LanguageSystem.Instance.PackageLanguageType.GetValueOrDefault() == 12;
		UUIText? textComp = TextComp;
		AActor val = ((textComp != null && ((UnrealObject)textComp).IsValid()) ? ((UActorComponent)TextComp).GetOwner() : null);
		if (val == null)
		{
			return;
		}
		TArray<UActorComponent> val2 = val.K2_GetComponentsByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIEffectTextAnimation.StaticClass()));
		int num = val2.Num();
		for (int i = 0; i < num; i++)
		{
			UActorComponent val3 = val2.Get(i);
			UUIEffectTextAnimation val4 = (UUIEffectTextAnimation)(object)((val3 is UUIEffectTextAnimation) ? val3 : null);
			bool flag = val4 != null;
			if (flag)
			{
				bool flag2;
				switch (((UnrealUObject)val4).GetName())
				{
				case "UIEffectTextAnimationRotPosIn":
				case "UIEffectTextAnimationRotPosOut":
				case "UIEffectTextAnimationLoop":
					flag2 = true;
					break;
				default:
					flag2 = false;
					break;
				}
				flag = flag2;
			}
			if (flag)
			{
				((UUIGeometryModifierBase)val4).SetModifierEnable(!UseThaiFade);
			}
		}
	}

	private void InitSlot(ETweenSlot slot, UUIItem? item)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		object obj;
		if (item == null || !((UnrealObject)item).IsValid())
		{
			obj = null;
		}
		else
		{
			AActor owner = ((UActorComponent)item).GetOwner();
			UActorComponent obj2 = ((owner != null) ? owner.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(ULGUIPlayTweenComponent.StaticClass())) : null);
			obj = ((obj2 is ULGUIPlayTweenComponent) ? obj2 : null);
		}
		ULGUIPlayTweenComponent val = (ULGUIPlayTweenComponent)obj;
		if (((val != null) ? val.GetPlayTween() : null) == null)
		{
			Log.Instance.Warn((ELogModule)46, (ELogAuthor)117, "字幕动画节点或Tween缺失，该方向按无动画处理", new ReadOnlySpan<(string, object)>(("Slot", (object)(int)slot)));
			return;
		}
		val.playOnStart = false;
		TweenPlayer.InitTweenAnim((int)slot, item, stopOnInited: true);
		TweenPlayer.RegisterOnComplete((int)slot, () =>
		{
			OnTweenComplete(slot);
		});
		ValidSlots.Add(slot);
	}

	public bool HasFadeIn(int effect)
	{
		return FindSlot(effect, isIn: true).HasValue;
	}

	public void PlayIn(int effect, Action? onComplete = null)
	{
		ETweenSlot? slot = FindSlot(effect, isIn: true);
		if (slot.HasValue)
		{
			UUIEffectTextAnimation? textAnimComp = TextAnimComp;
			if (textAnimComp != null && ((UnrealObject)textAnimComp).IsValid())
			{
				TextAnimComp.SetSelectorOffset(1f);
			}
		}
		Play(slot, onComplete);
	}

	public void PlayOut(int effect, Action? onComplete = null)
	{
		ETweenSlot? slot = FindSlot(effect, isIn: false);
		if (slot.HasValue)
		{
			UUIEffectTextAnimation? textAnimComp = TextAnimComp;
			if (textAnimComp != null && ((UnrealObject)textAnimComp).IsValid())
			{
				TextAnimComp.SetSelectorOffset(0f);
			}
		}
		Play(slot, onComplete);
	}

	public void ShowImmediately()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		Stop();
		UUIText? textComp = TextComp;
		AActor val = ((textComp != null) ? ((UActorComponent)textComp).GetOwner() : null);
		if (val == null)
		{
			return;
		}
		TArray<UActorComponent> val2 = val.K2_GetComponentsByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIEffectTextAnimation.StaticClass()));
		int num = val2.Num();
		for (int i = 0; i < num; i++)
		{
			UActorComponent val3 = val2.Get(i);
			UUIEffectTextAnimation val4 = (UUIEffectTextAnimation)(object)((val3 is UUIEffectTextAnimation) ? val3 : null);
			if (val4 != null && ((UnrealObject)val4).IsValid())
			{
				val4.SetSelectorOffset(0f);
			}
		}
	}

	public void Stop()
	{
		CompleteCallback = null;
		if (PlayingSlot.HasValue)
		{
			TweenPlayer.StopTweenAnim((int)PlayingSlot.Value);
			PlayingSlot = null;
		}
	}

	public void Clear()
	{
		if (TextComp != null)
		{
			EventSystem.Instance.Remove<string, string>(EEventName.TextLanguageChange, OnTextLanguageChange);
		}
		Stop();
		TweenPlayer.Clear(stopAll: true);
		ValidSlots.Clear();
		TextComp = null;
		TextAnimComp = null;
	}

	private void Play(ETweenSlot? slot, Action? onComplete = null)
	{
		Stop();
		if (!slot.HasValue)
		{
			onComplete?.Invoke();
			return;
		}
		PlayingSlot = slot;
		CompleteCallback = onComplete;
		Log.Instance.Info((ELogModule)46, (ELogAuthor)117, (slot == ETweenSlot.FadeIn || slot == ETweenSlot.RotateIn) ? "字幕入场动画开始" : "字幕退场动画开始", new ReadOnlySpan<(string, object)>(("Slot", (object)(int)slot.Value)));
		TweenPlayer.PlayTweenAnim((int)slot.Value);
	}

	private ETweenSlot? FindSlot(int effect, bool isIn)
	{
		ETweenSlot eTweenSlot;
		switch (effect)
		{
		case 0:
			return null;
		case 2:
			if (!UseThaiFade)
			{
				eTweenSlot = (isIn ? ETweenSlot.RotateIn : ETweenSlot.RotateOut);
				break;
			}
			goto case 1;
		case 1:
			eTweenSlot = ((!isIn) ? ETweenSlot.FadeOut : ETweenSlot.FadeIn);
			break;
		default:
			Log.Instance.Warn((ELogModule)46, (ELogAuthor)117, "字幕入退场效果配置无效，按无动画处理", new ReadOnlySpan<(string, object)>(("Effect", (object)effect)));
			return null;
		}
		if (!ValidSlots.Contains(eTweenSlot))
		{
			return null;
		}
		return eTweenSlot;
	}

	private void OnTweenComplete(ETweenSlot slot)
	{
		if (slot == PlayingSlot)
		{
			Log.Instance.Info((ELogModule)46, (ELogAuthor)117, (slot == ETweenSlot.FadeIn || slot == ETweenSlot.RotateIn) ? "字幕入场动画结束" : "字幕退场动画结束", new ReadOnlySpan<(string, object)>(("Slot", (object)(int)slot)));
			Action? completeCallback = CompleteCallback;
			CompleteCallback = null;
			PlayingSlot = null;
			completeCallback?.Invoke();
		}
	}
}
