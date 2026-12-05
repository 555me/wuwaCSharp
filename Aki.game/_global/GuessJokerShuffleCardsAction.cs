using System;

public class GuessJokerShuffleCardsAction : GuessJokerActionBase
{
	private readonly ECardPositionType TargetPosition;

	public GuessJokerShuffleCardsAction(ECardPositionType targetPosition)
	{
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
		if (positionPanel == null || positionPanel.CardItemList.Count <= 1)
		{
			Done = true;
			return;
		}
		Log.Instance.Info((ELogModule)322, (ELogAuthor)79, "【action】开始洗牌动画：" + TargetPosition, default(ReadOnlySpan<(string, object)>));
		gamePlayView.ClearAllCardsChecking();
		positionPanel.ShuffleCardsWithAnimation(() =>
		{
			gamePlayView.UpdateCardItemsHierarchyIndex();
			Log.Instance.Info((ELogModule)322, (ELogAuthor)79, "【action】洗牌动画完成", default(ReadOnlySpan<(string, object)>));
			Done = true;
		});
	}
}
