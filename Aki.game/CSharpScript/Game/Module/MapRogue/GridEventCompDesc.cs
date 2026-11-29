using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.MapRogue;

public class GridEventCompDesc : UiPanelBase, IEventStepItem
{
	private UUIEffectTextAnimation? TextAnimDataComp;

	private ULGUIPlayTweenComponent? TextPlayTweenComp;

	private FLGUIPlayTweenCompleteDynamicDelegate? TextPlayTweenEndCb;

	private FLGUIDelegateHandleWrapper? TextPlayTweenEndCbWrapper;

	private float TextSpeed;

	private bool IsInPlay;

	public int StepId { get; }

	public EStepType StepType { get; }

	public Action<int, EStepType>? CanInteractCallback { get; set; }

	public Action<int, int>? ExecuteStep { get; set; }

	public GridEventCompDesc(int stepId, EStepType stepType = EStepType.Desc)
	{
		StepId = stepId;
		StepType = stepType;
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIItem)),
			(2, typeof(UUISprite)),
			(3, typeof(UUIText))
		};
	}

	protected override void OnStart()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		UUIText text = GetText(0);
		((UUIItem)text).SetUIActive(false);
		UActorComponent componentByClass = ((UActorComponent)text).GetOwner().GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIEffectTextAnimation.StaticClass()));
		TextAnimDataComp = (UUIEffectTextAnimation?)(object)((componentByClass is UUIEffectTextAnimation) ? componentByClass : null);
		UActorComponent componentByClass2 = ((UActorComponent)text).GetOwner().GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(ULGUIPlayTweenComponent.StaticClass()));
		TextPlayTweenComp = (ULGUIPlayTweenComponent?)(object)((componentByClass2 is ULGUIPlayTweenComponent) ? componentByClass2 : null);
		UUIEffectTextAnimation? textAnimDataComp = TextAnimDataComp;
		if (textAnimDataComp != null)
		{
			textAnimDataComp.SetSelectorOffset(1f);
		}
		TextPlayTweenEndCb = DelegateUtils.ToManualReleaseDelegate<FLGUIPlayTweenCompleteDynamicDelegate>((Delegate)new Action(OnTweenEnd));
		TextPlayTweenEndCbWrapper = TextPlayTweenComp.GetPlayTween().RegisterOnComplete(ref TextPlayTweenEndCb);
		TextSpeed = ConfigCommonParamById.GetFloatConfig("MapRogueRandomEventTextSpeed") ?? 10f;
	}

	protected override void OnBeforeDestroy()
	{
		if ((UnrealScriptStructProxy)(object)TextPlayTweenEndCbWrapper != (UnrealScriptStructProxy)null)
		{
			ULGUIPlayTweenComponent? textPlayTweenComp = TextPlayTweenComp;
			if (textPlayTweenComp != null)
			{
				ULGUIPlayTween playTween = textPlayTweenComp.GetPlayTween();
				if (playTween != null)
				{
					playTween.UnregisterOnComplete(ref TextPlayTweenEndCbWrapper);
				}
			}
			TextPlayTweenEndCbWrapper = null;
		}
		DelegateUtils.ReleaseManualReleaseDelegate((Delegate)new Action(OnTweenEnd));
		TextPlayTweenEndCb = null;
	}

	private void SetTag(string tagId, string? tagColor = null)
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		UUIText text = GetText(3);
		UUISprite sprite = GetSprite(2);
		UUIItem item = GetItem(1);
		if (StringUtils.IsEmpty(tagId))
		{
			item.SetUIActive(false);
			return;
		}
		LguiUtil.Instance.SetLocalTextNew(text, tagId);
		if (!StringUtils.IsEmpty(tagColor))
		{
			FColor color = FColor.FromHex(tagColor);
			((UUIItem)sprite).SetColor(color);
		}
		item.SetUIActive(true);
	}

	private void ShowText(string textId, bool playEnd)
	{
		UUIText text = GetText(0);
		LguiUtil.Instance.SetLocalTextNew(text, textId);
		((UUIItem)text).SetUIActive(true);
		int displayCharLength = text.GetDisplayCharLength();
		if (TextPlayTweenComp != null)
		{
			if (playEnd)
			{
				TextAnimDataComp.SetSelectorOffset(0f);
				return;
			}
			float duration = (float)displayCharLength / TextSpeed;
			TextAnimDataComp.SetSelectorOffset(1f);
			TextPlayTweenComp.GetPlayTween().duration = duration;
			TextPlayTweenComp.Play();
			IsInPlay = true;
		}
	}

	public void Refresh(bool end)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		Nullable rogueEventStepById = MapRogueConfig.Instance.GetRogueEventStepById(StepId);
		if (rogueEventStepById.HasValue)
		{
			RogueResEventStep value = rogueEventStepById.Value;
			string titleKey = value.TitleKey;
			value = rogueEventStepById.Value;
			SetTag(titleKey, value.TagColor);
			value = rogueEventStepById.Value;
			ShowText(value.TextKey, end);
			SetActive(visibility: true);
		}
	}

	public void MaskClick()
	{
		ShowAllText();
	}

	public void ShowAllText()
	{
		if (IsInPlay)
		{
			TextPlayTweenComp.Stop();
			TextAnimDataComp.SetSelectorOffset(0f);
			CanInteractCallback?.Invoke(StepId, StepType);
		}
	}

	private void OnTweenEnd()
	{
		IsInPlay = false;
		CanInteractCallback?.Invoke(StepId, StepType);
	}
}
