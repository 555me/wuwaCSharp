using CSharpScript.Game.Module.Map.MapDefine;
using CSharpScript.Game.Module.Map.Marks.MarkItem;
using UnrealEngine;

namespace CSharpScript.Game.Module.Map.Marks.MarkItemView.Handles;

public class MarkItemComponentContext : IMarkItemComponentContext
{
	public UUISprite TopRightIconSprite { get; set; }

	public TSetSpriteByPathAction SetSpriteByPathAction { get; set; }

	public UUIItem MarkComponentContainer { get; set; }

	public UUIItem MarkParentItem { get; set; }

	public UUIItem MarkRootItem { get; set; }

	public CSharpScript.Game.Module.Map.Marks.MarkItem.MarkItem MarkItem { get; set; }

	public bool CanExecuteComponentLogic()
	{
		if (MarkItem.IsDestroy)
		{
			return CSharpScript.Game.Module.Map.MapDefine.MapDefine.HasSingleComponentMarkType.Contains(MarkItem.MarkType);
		}
		return true;
	}
}
