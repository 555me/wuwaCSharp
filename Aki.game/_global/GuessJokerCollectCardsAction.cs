using System.Collections.Generic;

public class GuessJokerCollectCardsAction : GuessJokerActionBase
{
	private readonly EGuessJokerPlayerType PlayerType;

	private readonly ECardPositionType TargetPosition;

	public GuessJokerCollectCardsAction(EGuessJokerPlayerType playerType, ECardPositionType targetPosition)
	{
		PlayerType = playerType;
		TargetPosition = targetPosition;
	}

	protected override void OnStart()
	{
		GuessJokerGamePlayView gamePlayView = GuessJokerGamePlayModel.Instance.GetGamePlayView();
		if (gamePlayView == null)
		{
			Done = true;
			return;
		}
		GuessJokerPositionPanelBase positionPanel = gamePlayView.GetPositionPanel(TargetPosition);
		if (positionPanel == null)
		{
			Done = true;
			return;
		}
		List<GuessJokerCardData> allCardsByPlayer = GuessJokerGamePlayModel.Instance.GetAllCardsByPlayer(PlayerType);
		if (allCardsByPlayer.Count == 0)
		{
			Done = true;
			return;
		}
		List<GuessJokerCardItem> list = new List<GuessJokerCardItem>();
		for (int i = 0; i < allCardsByPlayer.Count; i++)
		{
			int id = allCardsByPlayer[i].Id;
			GuessJokerCardItem cardItemById = gamePlayView.GetCardItemById(id);
			if (cardItemById != null)
			{
				ECardPositionType positionType = cardItemById.GetPositionType();
				if (positionType != TargetPosition)
				{
					gamePlayView.GetPositionPanel(positionType)?.RemoveCardByCardId(id);
					list.Add(cardItemById);
				}
			}
		}
		list.Sort((GuessJokerCardItem a, GuessJokerCardItem b) => a.GetGlobalIndex() - b.GetGlobalIndex());
		positionPanel.AddCardByItemList(list);
		gamePlayView.UpdateCardItemsHierarchyIndex();
		for (int num = 0; num < list.Count; num++)
		{
			GuessJokerCardItem guessJokerCardItem = list[num];
			GuessJokerCardData data = guessJokerCardItem.Data;
			guessJokerCardItem.CardFlip(data.GetBelongPlayerType() != EGuessJokerPlayerType.Ai);
		}
		AnimateCardsToTarget(TargetPosition, positionPanel, () =>
		{
			Done = true;
		});
	}
}
