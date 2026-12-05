using System;

public interface IVisionRecommendViewOpenParam
{
	int RoleId { get; set; }

	bool IsFromRoleDev { get; set; }

	Action<int, int, int?>? SuccessCallBack { get; set; }

	Func<int, int>? GetSelectedPlanIdCallBack { get; set; }

	Func<int, int>? GetSelectedFirstVisionMonsterIdCallBack { get; set; }
}
