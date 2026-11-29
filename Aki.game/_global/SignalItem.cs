using System;
using System.Collections.Generic;
using CSharpScript.Game.Common.Event;
using UnrealEngine;

public class SignalItem : SignalItemBase
{
	private static class EChildComponent
	{
		public const int BgSprite = 0;

		public const int GraySignal = 1;

		public const int HighlightSignal = 2;

		public const int Line = 3;

		public const int BgOverSprite = 4;
	}

	private const string NIAGARA_PARAM_NAME = "Dissolve";

	private const string NIAGARA_YELLOW_COLOR = "FFFBE8FF";

	private const string NIAGARA_RED_COLOR = "FFD6D6FF";

	private const string NIAGARA_GREEN_COLOR = "E0FCDEFF";

	private const string NIAGARA_ORANGE_COLOR = "FFBCA4FF";

	private UUISprite? BgSprite;

	private UUISprite? BgOverSprite;

	private UUINiagara? GraySignal;

	private UUINiagara? HighlightSignal;

	private UUISprite? Line;

	private Nullable BgOverSpriteYellowColor;

	private Nullable BgOverSpriteGreenColor;

	private Nullable BgOverSpriteRedColor;

	private Nullable BgOverSpriteOrangeColor;

	protected LevelSequencePlayer? LevelSequencePlayer;

	private ESignalState State;

	public SignalItem(ESignalType type, float rootHalfWidth, int startDecisionSize, int endDecisionSize)
		: base(type, rootHalfWidth, startDecisionSize, endDecisionSize)
	{
	}

	public void Init(UUIItem uiItem, float offsetX)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		SetRootActor(((UActorComponent)uiItem).GetOwner());
		Width = RootItem.GetWidth();
		RootItem.SetAnchorOffsetX(offsetX);
		BgOverSpriteYellowColor = FColor.FromHex("E8CD74");
		BgOverSpriteRedColor = FColor.FromHex("FF6A6A");
		BgOverSpriteGreenColor = FColor.FromHex("9DED87");
		BgOverSpriteOrangeColor = FColor.FromHex("FF6827");
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUISprite)),
			(1, typeof(UUINiagara)),
			(2, typeof(UUINiagara)),
			(3, typeof(UUISprite)),
			(4, typeof(UUISprite))
		};
	}

	protected override void OnStart()
	{
		BgSprite = GetSprite(0);
		BgOverSprite = GetSprite(4);
		GraySignal = GetUiNiagara(1);
		HighlightSignal = GetUiNiagara(2);
		Line = GetSprite(3);
		LevelSequencePlayer = new LevelSequencePlayer(RootItem);
	}

	protected override void OnReset()
	{
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		BgSprite.SetFillAmount(1f);
		((UUIItem)BgSprite).SetAlpha(1f);
		((UUIItem)BgSprite).SetUIActive(true);
		BgOverSprite.SetFillAmount(0f);
		ESignalGameplayType currentGameplayType = SignalDecodeModel.Instance.CurrentGameplayType;
		Nullable val = ((currentGameplayType == ESignalGameplayType.Send) ? BgOverSpriteGreenColor : BgOverSpriteYellowColor);
		if (currentGameplayType == ESignalGameplayType.DrawSword)
		{
			val = BgOverSpriteOrangeColor;
			((UUIItem)BgSprite).SetColor(val.Value);
		}
		((UUIItem)BgOverSprite).SetColor(val.Value);
		((UUIItem)BgSprite).SetAlpha(1f);
		((UUIItem)BgOverSprite).SetUIActive(false);
		UUINiagara? graySignal = GraySignal;
		if (graySignal != null)
		{
			((UUIItem)graySignal).SetUIActive(currentGameplayType == ESignalGameplayType.Catch);
		}
		((UUIItem)GraySignal).SetUIItemScale(Vector.OneVector);
		((UUIItem)GraySignal).SetAlpha(1f);
		HighlightSignal.SetNiagaraVarFloat("Dissolve", 1f);
		((UUIItem)HighlightSignal).SetUIActive(true);
		((UUIItem)HighlightSignal).SetUIItemScale(Vector.OneVector);
		((UUIItem)HighlightSignal).SetAlpha(1f);
		ResetHighlightSignalColor();
		((UUIItem)Line).SetAlpha(0f);
		State = ESignalState.NotReach;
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
		SetSpriteByPath(resourcePath, Line, setSize: false);
		Reset();
	}

	private void ResetHighlightSignalColor()
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		string text = ((GameplayType == ESignalGameplayType.Send) ? "E0FCDEFF" : "FFFBE8FF");
		if (GameplayType == ESignalGameplayType.DrawSword)
		{
			text = "FFBCA4FF";
		}
		((UUIItem)HighlightSignal).SetColor(FColor.FromHex(text));
	}

	protected override bool OnUpdate()
	{
		if (!base.OnUpdate())
		{
			return false;
		}
		UpdateState();
		if (State == ESignalState.Catching)
		{
			UpdateOnCatching();
		}
		return true;
	}

	protected void UpdateState()
	{
		float num = (float)(-StartDecisionSize) / 2f;
		if (CurrentRelativeX < num)
		{
			SetState(ESignalState.NotReach);
			return;
		}
		float num2 = (float)EndDecisionSize / 2f;
		if (CurrentRelativeX - Width > num2 && State != ESignalState.CatchSuccess)
		{
			SetState(ESignalState.CatchFailed);
			return;
		}
		float num3 = (float)StartDecisionSize / 2f;
		if (CurrentRelativeX > num3 && State == ESignalState.NotReach)
		{
			SetState(ESignalState.CatchFailed);
		}
	}

	private void SetState(ESignalState value)
	{
		if (State != value)
		{
			State = value;
			switch (value)
			{
			case ESignalState.Catching:
				EventSystem.Instance.Emit(EEventName.OnSignalCatchStart);
				break;
			case ESignalState.CatchSuccess:
				OnSignalCatchSuccess();
				EventSystem.Instance.Emit(EEventName.OnSignalCatchSuccess);
				break;
			case ESignalState.CatchFailed:
				OnSignalCatchFailed();
				EventSystem.Instance.Emit(EEventName.OnSignalCatchFailed);
				break;
			}
		}
	}

	private void UpdateOnCatching()
	{
		float progress = GetProgress();
		HighlightSignal.SetNiagaraVarFloat("Dissolve", 1f - progress);
		((UUIItem)BgOverSprite).SetUIActive(true);
		BgSprite.SetFillAmount(1f - progress);
		BgOverSprite.SetFillAmount(progress);
	}

	private void OnSignalCatchFailed()
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		switch (Type)
		{
		case ESignalType.Short:
			SkipFailedAnim();
			break;
		case ESignalType.Long:
			if (((UUIItem)BgOverSprite).bIsUIActive)
			{
				((UUIItem)BgOverSprite).SetColor(BgOverSpriteRedColor.Value);
				((UUIItem)HighlightSignal).SetColor(FColor.FromHex("FFD6D6FF"));
				LevelSequencePlayer.PlayLevelSequenceByName("Trans");
			}
			else if (SignalDecodeModel.Instance.CurrentGameplayType == ESignalGameplayType.Send)
			{
				SkipFailedAnim();
			}
			else
			{
				LevelSequencePlayer.PlayLevelSequenceByName("Trans");
			}
			break;
		}
	}

	private void OnSignalCatchSuccess()
	{
		HighlightSignal.SetNiagaraVarFloat("Dissolve", 0f);
		((UUIItem)HighlightSignal).SetUIActive(true);
		((UUIItem)GraySignal).SetUIActive(false);
		((UUIItem)BgSprite).SetUIActive(false);
		((UUIItem)BgOverSprite).SetUIActive(false);
		((UUIItem)Line).SetAlpha(0f);
	}

	public override void OnCatchBtnDown()
	{
		base.OnCatchBtnDown();
		if (State == ESignalState.NotReach && CheckMeetCatch())
		{
			SetState(ESignalState.Catching);
		}
	}

	public override void OnCatchBtnUp()
	{
		base.OnCatchBtnUp();
		if (State == ESignalState.Catching)
		{
			bool flag = CheckMeetSuccess();
			SetState(flag ? ESignalState.CatchSuccess : ESignalState.CatchFailed);
		}
	}

	private bool CheckMeetCatch()
	{
		float num = (float)(-StartDecisionSize) / 2f;
		float num2 = (float)StartDecisionSize / 2f;
		if (RelativeXWhenCatchDown > num)
		{
			return RelativeXWhenCatchDown < num2;
		}
		return false;
	}

	private bool CheckMeetSuccess()
	{
		float num = (float)EndDecisionSize / 2f;
		float num2 = (float)(-EndDecisionSize) / 2f;
		float num3 = RelativeXWhenCatchUp - Width;
		if (num3 > num2)
		{
			return num3 < num;
		}
		return false;
	}

	public override float GetProgress()
	{
		float num = (float)(-DecisionShowSize) / 2f;
		return MathCommon.Clamp((CurrentRelativeX - num) / Width, 0f, 1f);
	}

	public float GetCompleteness()
	{
		float result = 0f;
		switch (State)
		{
		case ESignalState.Catching:
			result = GetProgress();
			break;
		case ESignalState.CatchSuccess:
			result = 1f;
			break;
		case ESignalState.NotReach:
		case ESignalState.CatchFailed:
			result = 0f;
			break;
		}
		return result;
	}

	private void SkipFailedAnim()
	{
		((UUIItem)BgOverSprite).SetUIActive(false);
		((UUIItem)HighlightSignal).SetUIActive(false);
		((UUIItem)GraySignal).SetUIActive(false);
		((UUIItem)BgSprite).SetUIActive(false);
		((UUIItem)Line).SetAlpha(1f);
	}

	public override bool TestCanBtnDown()
	{
		if (State != ESignalState.NotReach)
		{
			return false;
		}
		float num = (float)(-StartDecisionSize) / 2f;
		float num2 = (float)StartDecisionSize / 2f;
		if (CurrentRelativeX > num)
		{
			return CurrentRelativeX < num2;
		}
		return false;
	}

	public override bool TestCanBtnUp()
	{
		if (State == ESignalState.Catching)
		{
			float num = (float)EndDecisionSize / 2f;
			float num2 = (float)(-EndDecisionSize) / 2f;
			float num3 = CurrentRelativeX - Width;
			if (num3 > num2)
			{
				return num3 < num;
			}
			return false;
		}
		return false;
	}
}
