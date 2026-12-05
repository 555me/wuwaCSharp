using System;
using System.Collections.Generic;
using UnrealEngine;

public class SignalLineItem : SignalItemBase
{
	private static class EChildComponent
	{
		public const int GrayLine = 0;

		public const int HighlightLine = 1;
	}

	private UUISprite? GrayLine;

	private UUISprite? HighlightLine;

	public SignalLineItem(ESignalType type, float rootHalfWidth, int startDecisionSize, int endDecisionSize)
		: base(type, rootHalfWidth, startDecisionSize, endDecisionSize)
	{
	}

	public void Init(UUIItem uiItem, float offsetX)
	{
		SetRootActor(((UActorComponent)uiItem).GetOwner());
		Width = RootItem.GetWidth();
		RootItem.SetAnchorOffsetX(offsetX);
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUISprite)),
			(1, typeof(UUISprite))
		};
	}

	protected override void OnStart()
	{
		GrayLine = GetSprite(0);
		HighlightLine = GetSprite(1);
	}

	public void AddWidth(float width)
	{
		Width += width;
		RootItem.SetWidth(Width);
	}

	protected override void OnReset()
	{
		((UUIItem)GrayLine).SetUIActive(true);
		HighlightLine.SetFillAmount(0f);
		((UUIItem)HighlightLine).SetUIActive(true);
	}

	public override void InitByGameplayType(ESignalGameplayType type)
	{
		base.InitByGameplayType(type);
		string resourceId = ((type == ESignalGameplayType.Send) ? "SP_SignalNoteSolidLineGreen" : "SP_SignalNoteSolidLineYellow");
		if (type == ESignalGameplayType.DrawSword)
		{
			resourceId = "SP_SignalNoteSolidLineOrange";
		}
		string resourcePath = UiResourceConfig.Instance.GetResourcePath(resourceId);
		SetSpriteByPath(resourcePath, HighlightLine, setSize: false);
		Reset();
	}

	protected override bool OnUpdate()
	{
		if (!base.OnUpdate())
		{
			return false;
		}
		float num = (float)(-DecisionShowSize) / 2f;
		float fillAmount = HighlightLine.GetFillAmount();
		if (CurrentRelativeX < num)
		{
			if (fillAmount != 0f)
			{
				HighlightLine.SetFillAmount(0f);
			}
			return true;
		}
		float progress = GetProgress();
		if (fillAmount != progress)
		{
			HighlightLine.SetFillAmount(progress);
		}
		return true;
	}

	public override float GetProgress()
	{
		float num = (float)(-DecisionShowSize) / 2f;
		return MathCommon.Clamp((CurrentRelativeX - num) / RootItem.GetWidth(), 0f, 1f);
	}
}
