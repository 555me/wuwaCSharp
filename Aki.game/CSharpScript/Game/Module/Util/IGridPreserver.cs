using UnrealEngine;

namespace CSharpScript.Game.Module.Util;

public interface IGridPreserver
{
	int GetDisplayGridNum();

	int GetPreservedGridNum();

	int GetDisplayGridStartIndex();

	int GetDisplayGridEndIndex();

	UUIItem? GetGrid(int gridIndex);

	UUIItem? GetGridByDisplayIndex(int displayIndex);

	float GetGridAnimationInterval();

	float GetGridAnimationStartTime();

	void NotifyAnimationStart();

	void NotifyAnimationEnd();

	UUIInturnAnimController? GetUiAnimController();
}
