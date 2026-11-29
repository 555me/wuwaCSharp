public interface IConfigOverrideRule
{
	long OverrideConfigId { get; set; }

	EConfigOverrideConditionType ConditionType { get; set; }

	string ConditionString { get; set; }
}
