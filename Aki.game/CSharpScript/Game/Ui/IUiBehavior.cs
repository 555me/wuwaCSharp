using Cysharp.Threading.Tasks;

namespace CSharpScript.Game.Ui;

public interface IUiBehavior
{
	UniTask OnUiCreateAsync();

	void OnUiStart();

	void OnUiShow();

	void OnUiHide();

	void OnDestroy();
}
