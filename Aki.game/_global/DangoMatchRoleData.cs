public class DangoMatchRoleData : IDangoMatchRoleData
{
	public int GroupMatchId { get; set; }

	public int DangoId { get; set; }

	public bool IsMatchFinished { get; set; }

	public bool IsPromote { get; set; }

	public bool IsBasicGroupMatch { get; set; }
}
