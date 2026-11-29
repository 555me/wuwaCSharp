using System.Runtime.CompilerServices;
using Aki.Protocol;

namespace CSharpScript.Game.Module.BossPiling;

public class BossPilingTaskInfo : IBossPilingTaskInfo
{
	public int Id { get; set; }

	public int Current { get; set; }

	public int Target { get; set; }

	public ConditionTaskState Status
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
}
