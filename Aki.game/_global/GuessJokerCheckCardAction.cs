using System;
using System.Collections.Generic;

public class GuessJokerCheckCardAction : GuessJokerActionBase
{
	private readonly List<int> CardIdList;

	public GuessJokerCheckCardAction(List<int> cardIdList)
	{
		CardIdList = cardIdList;
	}

	protected override void OnStart()
	{
		GuessJokerGamePlayView gamePlayView = GuessJokerGamePlayModel.Instance.GetGamePlayView();
		if (gamePlayView == null)
		{
			Done = true;
			return;
		}
		List<GuessJokerCardItem> cardItemList = new List<GuessJokerCardItem>();
		for (int i = 0; i < CardIdList.Count; i++)
		{
			int cardId = CardIdList[i];
			GuessJokerCardItem cardItemById = gamePlayView.GetCardItemById(cardId);
			if (cardItemById != null)
			{
				cardItemList.Add(cardItemById);
			}
		}
		if (cardItemList.Count == 0)
		{
			Done = true;
			return;
		}
		Log.Instance.Info((ELogModule)325, (ELogAuthor)79, "check card id list: " + string.Join(",", CardIdList), default(ReadOnlySpan<(string, object)>));
		int currentIndex = 0;
		Action processNext = null;
		processNext = () =>
		{
			if (currentIndex >= cardItemList.Count)
			{
				Done = true;
			}
			else
			{
				GuessJokerCardItem cardItem = cardItemList[currentIndex];
				bool isLast = currentIndex == cardItemList.Count - 1;
				cardItem.PlayCardSequence("EvilSle", () =>
				{
					if (isLast)
					{
						cardItem.PlayCardSequence("EvilPress", () =>
						{
							cardItem.SetChecking();
							Done = true;
						});
					}
					else
					{
						cardItem.PlayCardSequence("EvilUnsle", () =>
						{
							currentIndex++;
							processNext();
						});
					}
				});
			}
		};
		processNext();
	}
}
