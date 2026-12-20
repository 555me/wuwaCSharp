using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.NpcSequencePerform;

public sealed class NpcSequenceAnimSlot
{
	public readonly USkeletalMeshComponent Mesh;

	public readonly FName LinkTag;

	public readonly FName SlotName;

	public NpcSequenceAnimSlot(USkeletalMeshComponent mesh, FName linkTag, FName slotName)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		Mesh = mesh;
		LinkTag = linkTag;
		SlotName = slotName;
	}
}
