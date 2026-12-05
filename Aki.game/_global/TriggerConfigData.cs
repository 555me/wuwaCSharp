using System;

public class TriggerConfigData : ITriggerConfig
{
	public string Type { get; set; } = string.Empty;

	public string[] Preset { get; set; } = Array.Empty<string>();

	public string Params { get; set; } = string.Empty;

	public string Formula { get; set; } = string.Empty;

	public EExecuteType ExecuteType { get; set; }
}
