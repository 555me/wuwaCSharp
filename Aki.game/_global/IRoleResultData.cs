using System.Collections.Generic;
using Aki.Protocol;

public interface IRoleResultData
{
	RoleSettleResult SuccessResult { get; set; }

	List<int> CharacterValueList { get; set; }
}
