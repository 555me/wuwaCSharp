using Cysharp.Threading.Tasks;

namespace CSharpScript.Game.Module.PhantomArena.Prepare;

public interface IPhantomArenaRootViewBase
{
	void OpenChildView(EPhantomArenaChildViewName viewName);

	UniTask OpenChildViewAsync(EPhantomArenaChildViewName viewName);

	UniTask<bool> CloseCurChildViewAsync();

	void CloseCurChildView();

	void Back();
}
