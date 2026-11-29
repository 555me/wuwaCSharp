using System;
using Cysharp.Threading.Tasks;

public interface IFormationTabComponent
{
	void Destroy();

	UniTask RefreshTabItemAsync(int length);

	void SelectToggleByIndex(int index, bool bIgnored = false);

	int GetSelectedIndex();

	void ScrollToToggleByIndex(int index);

	EditFormationTabItem? GetTabItemByIndex(int index);

	void RefreshTitleByIndex(int index);

	void SetCanChange(Func<int, bool> callback);
}
