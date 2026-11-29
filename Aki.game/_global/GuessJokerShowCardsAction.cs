using System.Collections.Generic;

public class GuessJokerShowCardsAction : GuessJokerActionBase
{
	private readonly List<int> CardIdList = new List<int>();

	private readonly bool IsShow;

	public GuessJokerShowCardsAction(int[] cardIdList, bool isShow, float duration = 0f)
	{
		CardIdList.AddRange(cardIdList);
		if (duration != 0f)
		{
			Duration = duration;
		}
		else
		{
			Duration = 1000f;
		}
		IsShow = isShow;
	}

	protected override void OnStart()
	{
		GuessJokerGamePlayView gamePlayView = GuessJokerGamePlayModel.Instance.GetGamePlayView();
		if (gamePlayView == null)
		{
			Done = true;
		}
		else
		{
			gamePlayView.ShowCards(CardIdList.ToArray(), IsShow);
		}
	}
}
