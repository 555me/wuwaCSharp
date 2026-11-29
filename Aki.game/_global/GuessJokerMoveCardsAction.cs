using System.Collections.Generic;

public class GuessJokerMoveCardsAction : GuessJokerActionBase
{
	private readonly List<int> CardIdList = new List<int>();

	private readonly ECardPositionType TargetPosition;

	public GuessJokerMoveCardsAction(int[] cardIdList, ECardPositionType toPosition)
	{
		CardIdList.AddRange(cardIdList);
		TargetPosition = toPosition;
	}

	protected override void OnStart()
	{
		GuessJokerGamePlayView gamePlayView = GuessJokerGamePlayModel.Instance.GetGamePlayView();
		if (gamePlayView == null)
		{
			Done = true;
			return;
		}
		if (CardIdList.Count == 0)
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
		List<GuessJokerCardItem> list = new List<GuessJokerCardItem>();
		for (int i = 0; i < CardIdList.Count; i++)
		{
			int cardId = CardIdList[i];
			GuessJokerCardItem cardItemById = gamePlayView.GetCardItemById(cardId);
			if (cardItemById != null)
			{
				ECardPositionType positionType = cardItemById.GetPositionType();
				if (positionType != TargetPosition)
				{
					gamePlayView.GetPositionPanel(positionType)?.RemoveCardByCardId(cardId);
					list.Add(cardItemById);
				}
			}
		}
		list.Sort((GuessJokerCardItem a, GuessJokerCardItem b) => a.GetGlobalIndex() - b.GetGlobalIndex());
		positionPanel.AddCardByItemList(list);
		gamePlayView.UpdateCardItemsHierarchyIndex();
		if (positionPanel.Position == ECardPositionType.Middle)
		{
			AudioSystem.Instance.PostEvent("play_ui_springfestival_ghostcard_card_discard");
		}
		AnimateCardsToTarget(TargetPosition, positionPanel, () =>
		{
			Done = true;
		});
	}
}
