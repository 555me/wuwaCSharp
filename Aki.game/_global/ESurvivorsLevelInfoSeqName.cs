public readonly struct ESurvivorsLevelInfoSeqName
{
	private readonly string _Value;

	public static readonly ESurvivorsLevelInfoSeqName EndlessOpen = new ESurvivorsLevelInfoSeqName("EndlessOpen");

	public static readonly ESurvivorsLevelInfoSeqName Unlock = new ESurvivorsLevelInfoSeqName("Unlock");

	public static readonly ESurvivorsLevelInfoSeqName Complete = new ESurvivorsLevelInfoSeqName("Complete");

	private ESurvivorsLevelInfoSeqName(string value)
	{
		_Value = value;
	}

	public override string ToString()
	{
		return _Value;
	}
}
