using System.Runtime.CompilerServices;
using Aki.Protocol;

public class BuffApplyInfo
{
	public long InstigatorId { get; set; }

	public ApplyGEType ApplyType
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	public string Reason { get; set; } = string.Empty;
}
