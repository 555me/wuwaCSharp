using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Aki.Protocol;

public class RoleResultData : IRoleResultData
{
	public RoleSettleResult SuccessResult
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

	public List<int> CharacterValueList { get; set; } = new List<int>();
}
