using Aki.Config;
using Cysharp.Threading.Tasks;
using UnrealEngine;

namespace CSharpScript.Game.InputSetting;

public interface ITouchUiEditContainer
{
	UniTask LoadPanel(UUIItem parent, string[] resIdList, CommonTouchUiEditGroup groupConfig);

	UUIItem? GetItem(string resId, int index, int subPanelIndex);

	UUIItem[] GetRegistryItemList(string resId);

	UUIItem GetRootItem();

	void OnViewDestroy();
}
