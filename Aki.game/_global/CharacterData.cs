public class CharacterData
{
	private int CurrentValueInternal;

	private int MaxValueInternal;

	public int ValueInterval;

	private bool UseScoreNameInternal;

	public int Id { get; }

	public int CurrentValue => CurrentValueInternal;

	public int MaxValue => MaxValueInternal;

	public bool UseScoreName => UseScoreNameInternal;

	public CharacterData(int id)
	{
		Id = id;
		MaxValueInternal = BusinessConfig.Instance.GetRoleCharacterMax();
	}

	public void SetCurrentValue(int value)
	{
		ValueInterval = value - CurrentValueInternal;
		CurrentValueInternal = value;
	}

	public void SetMaxValue(int value)
	{
		MaxValueInternal = value;
	}

	public void SetUseScoreName(bool value)
	{
		UseScoreNameInternal = value;
	}
}
