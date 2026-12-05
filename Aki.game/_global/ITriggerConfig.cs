public interface ITriggerConfig
{
	string Type { get; set; }

	string[] Preset { get; set; }

	string Params { get; set; }

	string Formula { get; set; }

	EExecuteType ExecuteType { get; set; }
}
