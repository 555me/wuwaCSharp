public interface IGetTeamItemOptions
{
	ETeamParamType ParamType { get; set; }

	bool? OnlyMyRole { get; set; }

	bool? IsControl { get; set; }

	bool? IncludeMecha { get; set; }

	int? OwnerPlayerId { get; set; }
}
