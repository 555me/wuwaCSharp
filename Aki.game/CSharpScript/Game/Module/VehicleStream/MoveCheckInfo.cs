namespace CSharpScript.Game.Module.VehicleStream;

public class MoveCheckInfo
{
	public EMoveCheckResult BeforeMoveCheckResult;

	public EMoveCheckResult AfterMoveCheckResult;

	public IMoveCheckResultAndDistance AfterMoveCheckInfo = new MoveCheckResultAndDistance
	{
		Result = EMoveCheckResult.None,
		AfterAdjustDistance = float.MaxValue
	};

	public float BrakingDistance;

	public void Reset()
	{
		BeforeMoveCheckResult = EMoveCheckResult.None;
		AfterMoveCheckResult = EMoveCheckResult.None;
		AfterMoveCheckInfo.Result = EMoveCheckResult.None;
		AfterMoveCheckInfo.AfterAdjustDistance = float.MaxValue;
	}

	public void TryUpdateAdjustDistance(EMoveCheckResult checkResult, float afterAdjustDistance)
	{
		if (afterAdjustDistance < AfterMoveCheckInfo.AfterAdjustDistance)
		{
			AfterMoveCheckInfo.Result = checkResult;
			AfterMoveCheckInfo.AfterAdjustDistance = afterAdjustDistance;
		}
	}
}
