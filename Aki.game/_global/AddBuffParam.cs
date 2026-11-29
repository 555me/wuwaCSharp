using System;

public class AddBuffParam
{
	public long InstigatorId { get; set; }

	public int? Level { get; set; }

	public int? OuterStackCount { get; set; }

	public Nullable ApplyType { get; set; }

	public long? PreMessageId { get; set; }

	public long? MessageId { get; set; }

	public float? Duration { get; set; }

	public int? ServerId { get; set; }

	public bool? IsIterable { get; set; }

	public bool? IsServerOrder { get; set; }

	public string Reason { get; set; } = string.Empty;

	public long? BulletMessageId { get; set; }

	public bool? BornBuff { get; set; }

	public float? RemainDuration { get; set; }

	public bool? IsActive { get; set; }
}
