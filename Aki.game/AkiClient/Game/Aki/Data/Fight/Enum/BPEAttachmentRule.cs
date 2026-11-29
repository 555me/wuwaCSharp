using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Data.Fight.Enum;

[UEnum(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/Data/Fight/Enum/BPEAttachmentRule.BPEAttachmentRule")]
public enum BPEAttachmentRule : byte
{
	KeepRelative,
	KeepWorld,
	SnapToTarget,
	BPEAttachmentRule_MAX
}
