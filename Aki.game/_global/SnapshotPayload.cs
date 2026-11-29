using System.Collections.Generic;

public class SnapshotPayload
{
	public BaseDamageComponent? Target { get; set; }

	public BaseDamageComponent? Attacker { get; set; }

	public AttributeSnapshot? TargetSnapshot { get; set; }

	public AttributeSnapshot? AttackerSnapshot { get; set; }

	public bool HasDamageTransfer { get; set; }

	public List<DamageTransfer>? DamageTransfers { get; set; }
}
