public class GetTeamItemOptions : IGetTeamItemOptions
{
	public ETeamParamType ParamType { get; set; }

	public bool? OnlyMyRole { get; set; }

	public bool? IsControl { get; set; }

	public bool? IncludeMecha { get; set; }

	public int? OwnerPlayerId { get; set; }
}
