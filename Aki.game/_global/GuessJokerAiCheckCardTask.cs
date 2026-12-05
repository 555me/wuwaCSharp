using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Protocol;

public class GuessJokerAiCheckCardTask : GuessJokerTaskBase
{
	private readonly int CardId;

	public GuessJokerAiCheckCardTask(JokerGuessDisPlayCardAction data)
	{
		CardId = data.CardId;
	}

	protected override void OnExecute()
	{
		if (GuessJokerGamePlayModel.Instance.GetGamePlayView() == null)
		{
			FinishTask();
			return;
		}
		List<int> hesitationCardList = GetHesitationCardList();
		int cardId = CardId;
		List<GuessJokerActionBase> list = new List<GuessJokerActionBase>();
		list.Add(new GuessJokerCollectCardsAction(EGuessJokerPlayerType.Me, ECardPositionType.PlayerBeDrawCard));
		list.Add(new GuessJokerNpcPerformAction(ENpcPokerChangeTimingType.ChooseCard, cardId));
		list.Add(new GuessJokerCheckCardAction(hesitationCardList));
		list.Add(new GuessJokerCallbackAction(FinishTask));
		GuessJokerGamePlayModel.Instance.PushActions(list);
	}

	private List<int> GetHesitationCardList()
	{
		List<GuessJokerCardData> handCardsByPlayer = GuessJokerGamePlayModel.Instance.GetHandCardsByPlayer(EGuessJokerPlayerType.Me);
		int cardId = CardId;
		int num = -1;
		for (int i = 0; i < handCardsByPlayer.Count; i++)
		{
			if (handCardsByPlayer[i].Id == cardId)
			{
				num = i;
				break;
			}
		}
		if (num == -1)
		{
			Log.Instance.Error((ELogModule)322, (ELogAuthor)79, $"检查卡牌：{cardId}不存在", default(ReadOnlySpan<(string, object)>));
			return new List<int>();
		}
		int count = handCardsByPlayer.Count;
		int num2 = Math.Min(3, count);
		int num3 = (int)Math.Floor(Random.Shared.NextDouble() * (double)num2) + 1;
		int num4 = num - (num3 - 1);
		int num5 = num + (num3 - 1);
		bool flag = num4 >= 0;
		bool flag2 = num5 < count;
		int num6 = 0;
		bool flag3 = false;
		if (flag & flag2)
		{
			flag3 = Random.Shared.NextDouble() < 0.5;
			num6 = (flag3 ? num4 : num5);
		}
		else if (flag)
		{
			flag3 = true;
			num6 = num4;
		}
		else
		{
			if (!flag2)
			{
				int num7 = 1;
				List<int> list = new List<int>(num7);
				CollectionsMarshal.SetCount(list, num7);
				Span<int> span = CollectionsMarshal.AsSpan(list);
				int index = 0;
				span[index] = cardId;
				return list;
			}
			flag3 = false;
			num6 = num5;
		}
		List<int> list2 = new List<int>();
		if (flag3)
		{
			for (int j = num6; j <= num; j++)
			{
				list2.Add(handCardsByPlayer[j].Id);
			}
		}
		else
		{
			for (int num8 = num6; num8 >= num; num8--)
			{
				list2.Add(handCardsByPlayer[num8].Id);
			}
		}
		Log.Instance.Info((ELogModule)322, (ELogAuthor)79, "Ai检查卡牌：" + string.Join(",", list2), default(ReadOnlySpan<(string, object)>));
		return list2;
	}
}
