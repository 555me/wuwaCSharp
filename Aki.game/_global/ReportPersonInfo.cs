public class ReportPersonInfo
{
	private readonly int PlayerId;

	private readonly string Name;

	private readonly string Signature;

	private readonly EReportSourceType SourceType;

	public ReportPersonInfo(int playerId, string name, string signature, EReportSourceType sourceType)
	{
		PlayerId = playerId;
		Name = name;
		Signature = signature;
		SourceType = sourceType;
	}

	public int GetPlayerId()
	{
		return PlayerId;
	}

	public string GetName()
	{
		return Name;
	}

	public string GetSignature()
	{
		return Signature;
	}

	public EReportSourceType GetSourceType()
	{
		return SourceType;
	}
}
