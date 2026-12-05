using System;
using Aki.Config;

public class GuessJokerCardData
{
	private readonly int IdInternal;

	private int ValueInternal;

	private string TexturePathInternal = "";

	private readonly EGuessJokerCardType TypeInternal;

	private bool HasChangedInternal;

	private bool IsChangedInternal;

	private Nullable ChangeConfig;

	private EGuessJokerPlayerType? BelongType;

	public int Id => IdInternal;

	public EGuessJokerCardType Type => TypeInternal;

	public int Value => ValueInternal;

	public string TexturePath => TexturePathInternal;

	public GuessJokerCardData(int id)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		IdInternal = id;
		JokerDeck value = GuessJokerConfig.Instance.GetJokerDeck(id).Value;
		TypeInternal = (EGuessJokerCardType)value.CardType;
		ValueInternal = value.CardNumber;
		TexturePathInternal = value.TexturePath;
	}

	public void ChangeBlankValue(int cardId)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		if (Type == EGuessJokerCardType.Blank && cardId != Id && cardId != 0)
		{
			JokerDeck value = GuessJokerConfig.Instance.GetJokerDeck(cardId).Value;
			ValueInternal = value.CardNumber;
			TexturePathInternal = value.TexturePath;
			HasChangedInternal = true;
			IsChangedInternal = true;
			ChangeConfig = value;
		}
	}

	public bool IsChangedToJoker()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		if (Type != EGuessJokerCardType.Blank)
		{
			return false;
		}
		Nullable changeConfig = ChangeConfig;
		if (changeConfig.HasValue)
		{
			JokerDeck value = changeConfig.Value;
			return value.CardType == 1;
		}
		return false;
	}

	public void SetBelongPlayerType(EGuessJokerPlayerType? belongPlayerType)
	{
		BelongType = belongPlayerType;
	}

	public EGuessJokerPlayerType? GetBelongPlayerType()
	{
		return BelongType;
	}

	public bool IsBlank()
	{
		return Type == EGuessJokerCardType.Blank;
	}

	public bool IsJoker()
	{
		return Type == EGuessJokerCardType.Joker;
	}

	public bool HasChanged()
	{
		return HasChangedInternal;
	}

	public bool GetChange()
	{
		bool isChangedInternal = IsChangedInternal;
		IsChangedInternal = false;
		return isChangedInternal;
	}
}
