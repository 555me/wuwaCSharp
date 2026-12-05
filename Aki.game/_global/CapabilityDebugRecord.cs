using CSharpScript.Game.Capability;

public class CapabilityDebugRecord : ICapabilityDebugRecord
{
	public required int Seq { get; set; }

	public required double Time { get; set; }

	public required CapabilityCommonDefine.ECapabilityDebugEvent Event { get; set; }

	public required string CapabilityId { get; set; }

	public required string GameObjectId { get; set; }

	public required string ClassName { get; set; }

	public string? Detail { get; set; }

	public double? DurationMs { get; set; }
}
