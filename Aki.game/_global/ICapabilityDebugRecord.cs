using CSharpScript.Game.Capability;

public interface ICapabilityDebugRecord
{
	int Seq { get; set; }

	double Time { get; set; }

	CapabilityCommonDefine.ECapabilityDebugEvent Event { get; set; }

	string CapabilityId { get; set; }

	string GameObjectId { get; set; }

	string ClassName { get; set; }

	string? Detail { get; set; }

	double? DurationMs { get; set; }
}
