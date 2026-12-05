using Aki.TDConfigMgr.Action;
using Cysharp.Threading.Tasks;

namespace CSharpScript.Game.Module.Plot.Avg;

public interface IPlotAvgPerformHandler
{
	UniTask PlayCharacterEnterPerformAsync(AvgTalkerEnterActionContext context);

	UniTask PlayCharacterExitPerformAsync(int characterId);

	UniTask PlayCharacterMovePerformAsync(AvgTalkerMoveActionContext context);

	void ChangeCharacterAnim(int characterId, EAvgRoleAnimationType animationType, bool isLoop);
}
