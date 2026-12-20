using System;
using AkiClient.Game.Aki.Character.BaseCharacter;
using CSharpScript.Game.Common.Event;

public class GuessJokerNpcPerformAction : GuessJokerActionBase
{
	private readonly ENpcPokerChangeTimingType ChangeTiming;

	private readonly int RelatedCardId;

	private EPokerStateType State;

	public GuessJokerNpcPerformAction(ENpcPokerChangeTimingType changeTiming, int relatedCardId = 0, float duration = 0f)
	{
		ChangeTiming = changeTiming;
		RelatedCardId = relatedCardId;
		if (duration != 0f)
		{
			Duration = duration;
		}
		else
		{
			Duration = GuessJokerUtils.GetJokerParamConfig(EGuessJokerParamKey.GuessJokerMaxPerformTime.ToString());
		}
	}

	protected override void OnStart()
	{
		if (GuessJokerGamePlayModel.Instance == null)
		{
			Done = true;
			return;
		}
		EPokerStateType npcPokerState = (State = GuessJokerUtils.CalculateNpcState(ChangeTiming, RelatedCardId));
		PushRelatedPlotAction();
		GuessJokerGamePlayModel.Instance.SetNpcPokerState(npcPokerState);
	}

	private void PushRelatedPlotAction()
	{
		GuessJokerPlotAction guessJokerPlotAction = null;
		switch (State)
		{
		case EPokerStateType.DrawCardThinking:
			guessJokerPlotAction = new GuessJokerPlotAction(EGuessJokerPlayerType.Ai, EGuessJokerPlotTiming.AiThinkingDrawCard);
			break;
		case EPokerStateType.DrawCardNormal:
			guessJokerPlotAction = new GuessJokerPlotAction(EGuessJokerPlayerType.Ai, EGuessJokerPlotTiming.AiNormalDrawCard);
			break;
		case EPokerStateType.GetCardHappy:
			guessJokerPlotAction = new GuessJokerPlotAction(EGuessJokerPlayerType.Ai, EGuessJokerPlotTiming.GetCardHappy);
			break;
		case EPokerStateType.GetCardSad:
			guessJokerPlotAction = new GuessJokerPlotAction(EGuessJokerPlayerType.Ai, EGuessJokerPlotTiming.GetCardSad);
			break;
		}
		if (guessJokerPlotAction != null)
		{
			GuessJokerGamePlayModel.Instance.PushPlotActions(new GuessJokerPlotAction[1] { guessJokerPlotAction });
		}
	}

	private void OnGuessJokerFinishPokerPerformAction(EPokerStateType state)
	{
		if (state != State)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("notify state", state);
			buffer[1] = ("this.State", State);
			instance.Error((ELogModule)325, (ELogAuthor)79, "OnGuessJokerFinishPokerPerformAction state is not match", (ReadOnlySpan<(string, object)>)buffer);
		}
		else
		{
			Log.Instance.Warn((ELogModule)325, (ELogAuthor)79, "OnGuessJokerFinishPokerPerformAction!!", default(ReadOnlySpan<(string, object)>));
			Done = true;
		}
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.GuessJokerFinishPokerPerformAction, (Delegate)new Action<EPokerStateType>(OnGuessJokerFinishPokerPerformAction));
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.GuessJokerFinishPokerPerformAction, (Delegate)new Action<EPokerStateType>(OnGuessJokerFinishPokerPerformAction));
	}
}
