using System;

public class VisionRecommendViewOpenParam : IVisionRecommendViewOpenParam
{
	public int RoleId { get; set; }

	public bool IsFromRoleDev { get; set; }

	public Action<int, int, int?>? SuccessCallBack { get; set; }

	public Func<int, int>? GetSelectedPlanIdCallBack { get; set; }

	public Func<int, int>? GetSelectedFirstVisionMonsterIdCallBack { get; set; }
}
