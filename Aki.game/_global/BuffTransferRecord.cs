using System;
using System.Collections.Generic;

public class BuffTransferRecord
{
	public long BulletMessageId;

	public long RecordSkillMessageId;

	public long TargetSkillMessageId;

	public HashSet<int> TransferEntity = new HashSet<int>();

	public int[] BuffStack = Array.Empty<int>();

	public bool IsAbnormalDamage;

	public int VictimEntityId;
}
