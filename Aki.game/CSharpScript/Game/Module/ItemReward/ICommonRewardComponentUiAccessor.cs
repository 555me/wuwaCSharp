using UnrealEngine;

namespace CSharpScript.Game.Module.ItemReward;

public interface ICommonRewardComponentUiAccessor
{
	UUIItem? GetItemForComponent(int childType);

	UUIText? GetTextForComponent(int childType);

	UUIGridLayout? GetGridLayoutForComponent(int childType);

	UUIButtonComponent? GetButtonForComponent(int childType);
}
