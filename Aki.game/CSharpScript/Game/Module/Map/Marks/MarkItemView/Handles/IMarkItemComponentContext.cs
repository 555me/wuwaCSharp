using CSharpScript.Game.Module.Map.Marks.MarkItem;
using UnrealEngine;

namespace CSharpScript.Game.Module.Map.Marks.MarkItemView.Handles;

public interface IMarkItemComponentContext
{
	UUISprite TopRightIconSprite { get; set; }

	TSetSpriteByPathAction SetSpriteByPathAction { get; set; }

	UUIItem MarkComponentContainer { get; set; }

	UUIItem MarkParentItem { get; set; }

	UUIItem MarkRootItem { get; set; }

	CSharpScript.Game.Module.Map.Marks.MarkItem.MarkItem MarkItem { get; set; }

	bool CanExecuteComponentLogic();
}
