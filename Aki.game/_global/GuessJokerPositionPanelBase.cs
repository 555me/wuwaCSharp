using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;

public class GuessJokerPositionPanelBase
{
	public readonly List<GuessJokerCardItem> CardItemList = new List<GuessJokerCardItem>();

	private readonly Dictionary<int, GuessJokerCardItem> CardIdMap = new Dictionary<int, GuessJokerCardItem>();

	public readonly ECardPositionType Position;

	private readonly GuessJokerGamePlayView GamePlayView;

	public GuessJokerPositionPanelBase(ECardPositionType position, GuessJokerGamePlayView gamePlayView)
	{
		Position = position;
		GamePlayView = gamePlayView;
	}

	private void AddCardByItem(GuessJokerCardItem cardItem)
	{
		if (!CheckCardExist(cardItem.Data.Id))
		{
			cardItem.SetPositionType(Position);
			CardItemList.Add(cardItem);
			CardIdMap[cardItem.Data.Id] = cardItem;
		}
	}

	public GuessJokerCardItem? GetCardItemByCardId(int cardId)
	{
		if (!CardIdMap.TryGetValue(cardId, out GuessJokerCardItem value))
		{
			return null;
		}
		return value;
	}

	public bool CheckCardExist(int cardId)
	{
		return CardIdMap.ContainsKey(cardId);
	}

	public void InitCardByItemList(List<GuessJokerCardItem> cardList)
	{
		for (int i = 0; i < cardList.Count; i++)
		{
			GuessJokerCardItem cardItem = cardList[i];
			AddCardByItem(cardItem);
		}
		UpdateCardItemsPosition();
		UpdateCardItemsIndexInPanel();
		for (int j = 0; j < cardList.Count; j++)
		{
			cardList[j].Show();
		}
	}

	public void AddCardByItemList(List<GuessJokerCardItem> cardList)
	{
		for (int i = 0; i < cardList.Count; i++)
		{
			AddCardByItem(cardList[i]);
		}
		UpdateCardItemsIndexInPanel();
	}

	public GuessJokerCardItem? RemoveCardByCardId(int cardId)
	{
		GuessJokerCardItem cardItemByCardId = GetCardItemByCardId(cardId);
		if (cardItemByCardId != null)
		{
			int index = CardItemList.IndexOf(cardItemByCardId);
			CardItemList.RemoveAt(index);
			CardIdMap.Remove(cardId);
			return cardItemByCardId;
		}
		return null;
	}

	public void DealCards(List<GuessJokerCardItem> cardList, Action finishCallback, int dealInterval = 150)
	{
		if (cardList.Count == 0)
		{
			finishCallback();
			return;
		}
		int currentIndex = 0;
		int pendingAnimations = 0;
		bool allDealt = false;
		DealNext();
		void CheckFinish()
		{
			if (allDealt && pendingAnimations == 0)
			{
				finishCallback();
			}
		}
		void DealNext()
		{
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Expected Obj, but got Unknown
			//IL_0125: Unknown result type (might be due to invalid IL or missing references)
			//IL_013e: Expected Obj, but got Unknown
			if (currentIndex >= cardList.Count)
			{
				allDealt = true;
				CheckFinish();
			}
			else
			{
				GuessJokerCardItem guessJokerCardItem = cardList[currentIndex];
				ICardPositionConfig cardPositionConfig = GuessJokerDefine.GetCardPositionConfig(Position);
				float height = UiLayer.Instance.UiRootItem.GetHeight();
				float num = cardPositionConfig.PositionRate * height / 100f;
				guessJokerCardItem.SetPosition(new Vector2D(0.0, (double)num));
				guessJokerCardItem.SetSize(cardPositionConfig.Size ?? 1f);
				guessJokerCardItem.SetAlpha(cardPositionConfig.Alpha ?? 1f);
				guessJokerCardItem.Show();
				AddCardByItem(guessJokerCardItem);
				UpdateCardItemsIndexInPanel();
				pendingAnimations++;
				AnimateCardsToPosition(() =>
				{
					pendingAnimations--;
					CheckFinish();
				});
				currentIndex++;
				if (currentIndex < cardList.Count)
				{
					TimerSystem.GameplayTimeInstance.Delay((TTimerAction)((float _) =>
					{
						DealNext();
					}), (float)dealInterval, (Stat)null, (string)null, true, 1f);
				}
				else
				{
					allDealt = true;
					CheckFinish();
				}
			}
		}
	}

	public void AnimateCardsToPosition(Action? onComplete = null)
	{
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Expected Obj, but got Unknown
		List<GuessJokerCardItem> cardItemList = CardItemList;
		if (cardItemList.Count == 0)
		{
			onComplete?.Invoke();
			return;
		}
		ICardLayoutInfo[] array = GuessJokerUtils.CalculateCardLayoutInfo(cardItemList.Count, Position);
		bool[] completedFlags = new bool[cardItemList.Count];
		for (int i = 0; i < cardItemList.Count; i++)
		{
			completedFlags[i] = false;
		}
		for (int j = 0; j < cardItemList.Count; j++)
		{
			GuessJokerCardItem guessJokerCardItem = cardItemList[j];
			ICardLayoutInfo cardLayoutInfo = array[j];
			Vector2D targetPosition = new Vector2D((double)cardLayoutInfo.X, (double)cardLayoutInfo.Y);
			int index = j;
			guessJokerCardItem.SmoothMoveTo(targetPosition, () =>
			{
				completedFlags[index] = true;
				bool flag = true;
				for (int k = 0; k < completedFlags.Length; k++)
				{
					if (!completedFlags[k])
					{
						flag = false;
						break;
					}
				}
				if (flag)
				{
					onComplete?.Invoke();
				}
			}, cardLayoutInfo.Scale, cardLayoutInfo.Rotation);
		}
	}

	public void ShuffleCards()
	{
		Random random = new Random();
		for (int num = CardItemList.Count - 1; num > 0; num--)
		{
			int index = random.Next(num + 1);
			GuessJokerCardItem value = CardItemList[num];
			CardItemList[num] = CardItemList[index];
			CardItemList[index] = value;
		}
		UpdateCardItemsIndexInPanel();
	}

	public void ShuffleCardsWithAnimation(Action finishCallback)
	{
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Expected Obj, but got Unknown
		if (CardItemList.Count <= 1)
		{
			finishCallback();
			return;
		}
		ICardPositionConfig cardPositionConfig = GuessJokerDefine.GetCardPositionConfig(Position);
		float height = UiLayer.Instance.UiRootItem.GetHeight();
		float num = cardPositionConfig.PositionRate * height / 100f;
		Vector2D targetPosition = new Vector2D(0.0, (double)num);
		GuessJokerCardItem guessJokerCardItem = CardItemList[0];
		GuessJokerCardData? data = guessJokerCardItem.Data;
		bool isPlayerWash = data != null && data.GetBelongPlayerType() == EGuessJokerPlayerType.Me;
		int gatherCompleted = 0;
		AudioSystem.Instance.PostEvent("play_ui_springfestival_ghostcard_card_shuffle");
		for (int i = 0; i < CardItemList.Count; i++)
		{
			GuessJokerCardItem guessJokerCardItem2 = CardItemList[i];
			if (isPlayerWash)
			{
				guessJokerCardItem2.CardFlip(isCardShow: false);
			}
			guessJokerCardItem2.SmoothMoveTo(targetPosition, OnGatherComplete, cardPositionConfig.Size ?? 1f);
		}
		void OnGatherComplete()
		{
			gatherCompleted++;
			if (gatherCompleted == CardItemList.Count)
			{
				ShuffleCards();
				(GuessJokerGamePlayModel.Instance?.GetGamePlayView())?.UpdateCardItemsHierarchyIndex();
				CardItemList[CardItemList.Count - 1].PlayCardSequence("CardWash", () =>
				{
					//IL_0073: Unknown result type (might be due to invalid IL or missing references)
					//IL_007a: Expected Obj, but got Unknown
					int spreadCompleted = 0;
					for (int j = 0; j < CardItemList.Count; j++)
					{
						GuessJokerCardItem guessJokerCardItem3 = CardItemList[j];
						ICardLayoutInfo[] array = GuessJokerUtils.CalculateCardLayoutInfo(CardItemList.Count, Position);
						int num2 = CardItemList.IndexOf(guessJokerCardItem3);
						ICardLayoutInfo cardLayoutInfo = array[num2];
						Vector2D targetPosition2 = new Vector2D((double)cardLayoutInfo.X, (double)cardLayoutInfo.Y);
						if (isPlayerWash)
						{
							guessJokerCardItem3.CardFlip(isCardShow: true);
						}
						guessJokerCardItem3.SmoothMoveTo(targetPosition2, OnSpreadComplete, cardLayoutInfo.Scale, cardLayoutInfo.Rotation);
					}
					void OnSpreadComplete()
					{
						spreadCompleted++;
						if (spreadCompleted == CardItemList.Count)
						{
							finishCallback();
						}
					}
				});
			}
		}
	}

	public void ShowCardPairNotice(Action finishCallback)
	{
		int totalCount = CardItemList.Count;
		if (totalCount == 0)
		{
			finishCallback?.Invoke();
			return;
		}
		int done = 0;
		for (int i = 0; i < CardItemList.Count; i++)
		{
			CardItemList[i].PlayCardSequence("PairNotice", TryFinish);
		}
		void TryFinish()
		{
			done++;
			if (done == totalCount)
			{
				finishCallback?.Invoke();
			}
		}
	}

	public void RemoveCards(Action finishCallback)
	{
		int totalCount = CardItemList.Count;
		if (totalCount == 0)
		{
			finishCallback?.Invoke();
			return;
		}
		int done = 0;
		List<int> list = new List<int>();
		for (int i = 0; i < CardItemList.Count; i++)
		{
			list.Add(CardItemList[i].Data.Id);
		}
		for (int j = 0; j < CardItemList.Count; j++)
		{
			GuessJokerCardItem card = CardItemList[j];
			card.PlayCardSequence("Dissolve", () =>
			{
				TryFinish();
				card.Destroy();
			});
		}
		GuessJokerGamePlayModel.Instance.RemoveCardData(list.ToArray());
		CardItemList.Clear();
		void TryFinish()
		{
			done++;
			if (done == totalCount)
			{
				finishCallback?.Invoke();
			}
		}
	}

	public List<int> GetCardIdList()
	{
		List<int> list = new List<int>();
		for (int i = 0; i < CardItemList.Count; i++)
		{
			list.Add(CardItemList[i].Data.Id);
		}
		return list;
	}

	public void UpdateCardItemsPosition()
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Expected Obj, but got Unknown
		ICardLayoutInfo[] array = GuessJokerUtils.CalculateCardLayoutInfo(CardItemList.Count, Position);
		for (int i = 0; i < CardItemList.Count; i++)
		{
			GuessJokerCardItem guessJokerCardItem = CardItemList[i];
			ICardLayoutInfo cardLayoutInfo = array[i];
			guessJokerCardItem.SetAlpha(cardLayoutInfo.Alpha);
			Vector2D position = new Vector2D((double)cardLayoutInfo.X, (double)cardLayoutInfo.Y);
			guessJokerCardItem.SetPosition(position);
			guessJokerCardItem.SetSize(cardLayoutInfo.Scale);
			guessJokerCardItem.SetRotation(cardLayoutInfo.Rotation);
		}
	}

	public void UpdateCardItemsIndexInPanel()
	{
		for (int i = 0; i < CardItemList.Count; i++)
		{
			CardItemList[i].SetIndexInPanel(i);
		}
	}

	public void SetCardsClickableExcept(bool isClickable, int excludeCardId = 0)
	{
		for (int i = 0; i < CardItemList.Count; i++)
		{
			GuessJokerCardItem guessJokerCardItem = CardItemList[i];
			GuessJokerCardData? data = guessJokerCardItem.Data;
			if (data == null || data.Id != excludeCardId)
			{
				guessJokerCardItem.SetClickEnable(isClickable);
			}
		}
		if (isClickable)
		{
			UiNavigationNewController.Instance.MarkViewHandleRefreshNavigationDirty();
		}
	}

	public void SetCardsDarkExcept(bool isDark, List<int> excludeCardIdList = null)
	{
		if (excludeCardIdList == null)
		{
			excludeCardIdList = new List<int>();
		}
		for (int i = 0; i < CardItemList.Count; i++)
		{
			GuessJokerCardItem guessJokerCardItem = CardItemList[i];
			if (!excludeCardIdList.Contains(guessJokerCardItem.Data.Id))
			{
				guessJokerCardItem.SetDark(isDark);
			}
		}
	}

	public void SwapCardPositionsSilently(int cardId1, int cardId2)
	{
		GuessJokerCardItem cardItemByCardId = GetCardItemByCardId(cardId1);
		GuessJokerCardItem cardItemByCardId2 = GetCardItemByCardId(cardId2);
		if (cardItemByCardId != null && cardItemByCardId2 != null)
		{
			GuessJokerCardData cardDataById = GuessJokerGamePlayModel.Instance.GetCardDataById(cardId2);
			GuessJokerCardData cardDataById2 = GuessJokerGamePlayModel.Instance.GetCardDataById(cardId1);
			if (cardDataById != null && cardDataById2 != null)
			{
				cardItemByCardId.UpdateCardData(cardDataById);
				cardItemByCardId2.UpdateCardData(cardDataById2);
				CardIdMap[cardId2] = cardItemByCardId;
				CardIdMap[cardId1] = cardItemByCardId2;
				GamePlayView.SwapCardItemMap(cardId1, cardId2);
				cardItemByCardId.RefreshCardItem();
				cardItemByCardId2.RefreshCardItem();
			}
		}
	}
}
