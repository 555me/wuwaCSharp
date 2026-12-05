using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Plot.PlotView.PlotComponent;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolLetterParagraphItem : GridProxyAbstract<SolarSchoolLetterParagraphData>
{
	private class EComponents
	{
		public const int TxtLetterContent = 0;

		public const int EffectTextAnimation = 1;

		public const int TweenText = 2;
	}

	private PlotTextWriterComponent? WriterComp;

	private readonly Action? OnFinishedCallback;

	private int BoundPageNumber = -1;

	private int BoundParagraphIndex = -1;

	private bool HasFiredFinished;

	public SolarSchoolLetterParagraphItem(Action? onFinished)
	{
		OnFinishedCallback = onFinished;
	}

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIEffectTextAnimation));
		num2++;
		span[num2] = (2, typeof(ULGUIPlayTweenComponent));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		UUIText text = GetText(0);
		UUIEffectTextAnimation uIEffectTextAnimation = GetUIEffectTextAnimation(1);
		ULGUIPlayTweenComponent tween = GetTween(2);
		WriterComp = new PlotTextWriterComponent();
		WriterComp.Init(new PlotTextWriterComponentContext
		{
			TextComponent = text,
			TextAnimComp = uIEffectTextAnimation,
			TweenComp = tween,
			OnAnimCompleteDelegate = FireFinished
		});
	}

	public override void Refresh(SolarSchoolLetterParagraphData data, bool isSelected, int gridIndex)
	{
		if (BoundPageNumber == data.PageNumber && BoundParagraphIndex == data.ParagraphIndex)
		{
			return;
		}
		BoundPageNumber = data.PageNumber;
		BoundParagraphIndex = data.ParagraphIndex;
		HasFiredFinished = false;
		UUIText text = GetText(0);
		text.SetText(SolarSchoolUtils.GetTextWithPlaceholder(data.TextId), true);
		int activityId = SolarSchoolGamePlayModel.Instance.ActivityId;
		int paramInt = SolarSchoolConfig.Instance.GetParamInt(activityId, "TextAnimSpeed");
		float num = ((paramInt > 0) ? ((float)text.GetDisplayCharLength() / (float)paramInt) : 0f);
		if (num <= 0f)
		{
			WriterComp?.JumpToEnd();
			FireFinished();
			return;
		}
		WriterComp?.SetPlayDuration(num);
		PlotTextWriterComponent? writerComp = WriterComp;
		if (writerComp != null)
		{
			UUIEffectTextAnimation? textAnimComponent = writerComp.GetTextAnimComponent();
			if (textAnimComponent != null)
			{
				textAnimComponent.SetSelectorOffset(1f);
			}
		}
	}

	public void Play()
	{
		if (!HasFiredFinished && WriterComp != null && !WriterComp.GetIsPlaying())
		{
			WriterComp.Play();
		}
	}

	public void SkipToEnd()
	{
		if (!HasFiredFinished)
		{
			WriterComp?.JumpToEnd();
			FireFinished();
		}
	}

	public override object GetKey(SolarSchoolLetterParagraphData data, int displayIndex)
	{
		return displayIndex;
	}

	protected override void OnBeforeDestroy()
	{
		ClearWriter();
	}

	private void FireFinished()
	{
		if (!HasFiredFinished)
		{
			HasFiredFinished = true;
			OnFinishedCallback?.Invoke();
		}
	}

	private void ClearWriter()
	{
		WriterComp?.Clear();
		WriterComp = null;
	}
}
