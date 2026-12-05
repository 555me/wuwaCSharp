using System;
using System.Collections.Generic;

public abstract class GuessJokerActionBase
{
	public readonly int ActionId;

	[StaticVariableRuleIgnore]
	private static int SelfIncrementId;

	protected bool Done;

	private float Elapsed;

	protected float Duration;

	static GuessJokerActionBase()
	{
		SelfIncrementId = 0;
	}

	public GuessJokerActionBase()
	{
		ActionId = SelfIncrementId++;
	}

	public void Start()
	{
		Done = false;
		Elapsed = 0f;
		OnAddEventListener();
		OnStart();
	}

	public void Tick(float delta)
	{
		if (Done)
		{
			return;
		}
		OnTick(delta);
		if (!(Duration <= 0f))
		{
			Elapsed += delta;
			if (Elapsed >= Duration)
			{
				Done = true;
			}
		}
	}

	public void Finish()
	{
		OnFinish();
		OnRemoveEventListener();
	}

	public bool IsDone()
	{
		return Done;
	}

	protected virtual void OnAddEventListener()
	{
	}

	protected virtual void OnRemoveEventListener()
	{
	}

	protected virtual void OnStart()
	{
	}

	protected virtual void OnTick(float delta)
	{
	}

	protected virtual void OnFinish()
	{
	}

	protected void AnimateCardsToTarget(ECardPositionType targetPosition, GuessJokerPositionPanelBase? targetPanel, Action onComplete)
	{
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Expected Obj, but got Unknown
		if (targetPanel == null)
		{
			onComplete();
			return;
		}
		List<GuessJokerCardItem> cardItemList = targetPanel.CardItemList;
		if (cardItemList.Count == 0)
		{
			onComplete();
			return;
		}
		ICardLayoutInfo[] array = GuessJokerUtils.CalculateCardLayoutInfo(cardItemList.Count, targetPosition);
		bool[] completedFlags = new bool[cardItemList.Count];
		for (int i = 0; i < cardItemList.Count; i++)
		{
			completedFlags[i] = false;
		}
		for (int j = 0; j < cardItemList.Count; j++)
		{
			int capturedIndex = j;
			GuessJokerCardItem guessJokerCardItem = cardItemList[j];
			ICardLayoutInfo cardLayoutInfo = array[j];
			Vector2D targetPosition2 = new Vector2D((double)cardLayoutInfo.X, (double)cardLayoutInfo.Y);
			guessJokerCardItem.SetAlpha(cardLayoutInfo.Alpha);
			guessJokerCardItem.SmoothMoveTo(targetPosition2, () =>
			{
				completedFlags[capturedIndex] = true;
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
					onComplete();
				}
			}, cardLayoutInfo.Scale, cardLayoutInfo.Rotation);
		}
	}
}
