using Aki.TDConfigMgr.Action;
using Cysharp.Threading.Tasks;

namespace CSharpScript.Game.Module.Plot.Avg;

public class PlotAvgPerformHandler : IPlotAvgPerformHandler
{
	public UniTask PlayCharacterEnterPerformAsync(AvgTalkerEnterActionContext context)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UniTask.CompletedTask;
	}

	public UniTask PlayCharacterExitPerformAsync(int characterId)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UniTask.CompletedTask;
	}

	public UniTask PlayCharacterMovePerformAsync(AvgTalkerMoveActionContext context)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UniTask.CompletedTask;
	}

	public void ChangeCharacterAnim(int characterId, EAvgRoleAnimationType animationType, bool isLoop)
	{
	}
}
