public interface IDangoMatchRoleData
{
	int GroupMatchId { get; set; }

	int DangoId { get; set; }

	bool IsMatchFinished { get; set; }

	bool IsPromote { get; set; }

	bool IsBasicGroupMatch { get; set; }
}
