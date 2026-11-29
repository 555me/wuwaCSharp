using UnrealEngine;

namespace CSharpScript.Game.Module.Plot.Sequence;

public class SequenceEntityInfo
{
	public int MoveCompDisableHandle = -1;

	public int UeMoveCompDisableHandle = -1;

	public EMovementMode CacheMovementMode;

	public bool CacheMovementSync;

	public Vector CacheLocation = Vector.Create();

	public Rotator CacheRotation = Rotator.Create();

	public bool CacheAiEnable;

	public bool CacheDisableHumanIk;

	public SequenceEntityInfo(int moveCompDisableHandle = -1, int ueMoveCompDisableHandle = -1, EMovementMode cacheMovementMode = (EMovementMode)0, bool cacheMovementSync = false, Vector? cacheLocation = null, Rotator? cacheRotation = null, bool cacheAiEnable = false, bool cacheDisableHumanIk = false)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		MoveCompDisableHandle = moveCompDisableHandle;
		UeMoveCompDisableHandle = ueMoveCompDisableHandle;
		CacheMovementMode = cacheMovementMode;
		CacheMovementSync = cacheMovementSync;
		CacheLocation = cacheLocation ?? Vector.Create();
		CacheRotation = cacheRotation ?? Rotator.Create();
		CacheAiEnable = cacheAiEnable;
		CacheDisableHumanIk = cacheDisableHumanIk;
	}
}
