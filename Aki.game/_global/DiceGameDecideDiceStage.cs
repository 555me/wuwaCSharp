using System;
using System.Collections.Generic;
using Aki.Protocol;
using Google.Protobuf;

internal sealed class DiceGameDecideDiceStage : DiceGameMatchStageBase
{
	private DiceGameMatchDecideResponse? Response;

	protected override void CacheProtocol(IMessage? protocol)
	{
		Response = (DiceGameMatchDecideResponse?)(object)((protocol is DiceGameMatchDecideResponse) ? protocol : null);
		if (Response != null)
		{
			CheckScoreUpdate((IReadOnlyList<DiceGameMatchActionMsg>)Response.Actions);
		}
	}

	private void CheckScoreUpdate(IReadOnlyList<DiceGameMatchActionMsg> actions)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Invalid comparison between Unknown and I4
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Invalid comparison between Unknown and I4
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Invalid comparison between Unknown and I4
		bool flag = false;
		foreach (DiceGameMatchActionMsg action in actions)
		{
			if ((int)action.ActionType == 1)
			{
				DiceGameMatchGrabAction grab = action.Grab;
				if (grab != null && grab.ScoreEntryList.Count > 0)
				{
					flag = true;
					goto IL_0047;
				}
			}
			if ((int)action.ActionType == 15)
			{
				flag = false;
			}
			goto IL_0047;
			IL_0047:
			if (((int)action.ActionType == 9) & flag)
			{
				LogMissingScoreUpdate();
				flag = false;
			}
		}
		if (flag)
		{
			LogMissingScoreUpdate();
		}
	}

	private void LogMissingScoreUpdate()
	{
		DiceGameMatchModel instance = DiceGameMatchModel.Instance;
		Log.Instance.Error((ELogModule)202, (ELogAuthor)59, $"[DiceGame][ScoreSync] grab missing formal full update MatchId={instance.MatchId} SelfTurn={instance.IsSelfTurn}", default(ReadOnlySpan<(string, object)>));
	}

	protected override void ApplyProtocolState(DiceGameMatchModel model)
	{
		DiceGameMatchDecideResponse? response = Response;
		if (response != null && response.TurnEnded)
		{
			model.Fsm.AwaitTurnResolution();
		}
	}
}
