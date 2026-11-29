using System.Collections.Generic;

public class GuessJokerUpCardsAction : GuessJokerActionBase
{
	private readonly List<int> CardIdList = new List<int>();

	private readonly bool IsUp;

	public GuessJokerUpCardsAction(int[] cardIdList, bool isUp = true)
	{
		CardIdList.AddRange(cardIdList);
		IsUp = isUp;
	}

	protected override void OnStart()
	{
		GuessJokerGamePlayView gamePlayView = GuessJokerGamePlayModel.Instance.GetGamePlayView();
		if (gamePlayView == null)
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
				list.Add(cardItemById);
			}
		}
		if (list.Count == 0)
		{
			Done = true;
			return;
		}
		bool[] completedFlags = new bool[list.Count];
		for (int j = 0; j < completedFlags.Length; j++)
		{
			completedFlags[j] = false;
		}
		for (int k = 0; k < list.Count; k++)
		{
			GuessJokerCardItem guessJokerCardItem = list[k];
			int index = k;
			guessJokerCardItem.CardUp(IsUp, () =>
			{
				completedFlags[index] = true;
				bool flag = true;
				for (int l = 0; l < completedFlags.Length; l++)
				{
					if (!completedFlags[l])
					{
						flag = false;
						break;
					}
				}
				if (flag)
				{
					Done = true;
				}
			});
		}
	}
}
