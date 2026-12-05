using Aki.TDConfigMgr.Action;

namespace CSharpScript.Game.Module.PhantomArena.Battle.Guide;

public interface IPhantomArenaTabViewModelBase
{
	string Tips { get; set; }

	EBvbPlayerOperationType Type { get; set; }

	bool CheckCanExecute(params object[] params_);

	void CacheGuideData(params object[] params_);

	bool CheckCanFinishGuide(params object[] params_);
}
