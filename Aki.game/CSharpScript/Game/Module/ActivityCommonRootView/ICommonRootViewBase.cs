using Cysharp.Threading.Tasks;

namespace CSharpScript.Game.Module.ActivityCommonRootView;

public interface ICommonRootViewBase
{
	void OpenChildView(ECommonChildViewName viewName, object? param = null);

	UniTask OpenChildViewAsync(ECommonChildViewName viewName, object? param = null);

	UniTask<bool> CloseCurChildViewAsync();

	void CloseCurChildView();

	void Back();
}
