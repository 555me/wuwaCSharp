using System.Runtime.CompilerServices;
using Aki.Config;

public struct IActivityRegressDoubleDropChallengeItemData
{
	public EActivityRegressDoubleDropEntryType Type { get; set; }

	public RegressDoubleDrop Config
	{
		[CompilerGenerated]
		readonly get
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
}
