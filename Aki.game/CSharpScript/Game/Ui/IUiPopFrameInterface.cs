using Cysharp.Threading.Tasks;
using UnrealEngine;

namespace CSharpScript.Game.Ui;

public interface IUiPopFrameInterface
{
	CommonPopViewBase? PopItem { get; set; }

	void SetCloseBtnInteractive(bool state);

	void SetTitleByTextIdAndArg(string textId, params object[] args);

	void SetBackBtnShowState(bool state);

	AActor GetPopViewRootActor();

	UUIItem GetPopViewRootItem();

	AActor GetPopViewOriginalActor();

	void HidePopView();

	void ShowPopView();

	void SetViewPermanent();

	void PlayLevelSequenceByName(string sequenceName, bool blockClick);

	UniTask PlaySequenceAsync(string sequenceName, CustomPromise<bool> stopPromise, bool blockClick = false, bool playReverse = false);
}
