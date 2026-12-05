public class GetTeamItemOptions : IGetTeamItemOptions
{
	public ETeamParamType ParamType { get; set; }

	public bool? OnlyMyRole { get; set; }

	public bool? IsControl { get; set; }
}
