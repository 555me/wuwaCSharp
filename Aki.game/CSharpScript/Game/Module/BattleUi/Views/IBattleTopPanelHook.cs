using Cysharp.Threading.Tasks;

namespace CSharpScript.Game.Module.BattleUi.Views;

public interface IBattleTopPanelHook
{
	UniTask OnInitAsync(TopPanel topPanel);

	void OnShow(TopPanel topPanel);

	void OnHide(TopPanel topPanel);

	void OnAddEventListener(TopPanel topPanel);

	void OnRemoveEventListener(TopPanel topPanel);

	void OnRefresh(TopPanel topPanel);

	void OnReset(TopPanel topPanel);
}
