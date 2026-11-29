using CSharpScript.Game.Module.Map.Marks.MarkItem;
using UnrealEngine;

namespace CSharpScript.Game.Module.Map.Marks.MarkItemView;

public class DynamicConfigMarkItemView : MarkItemView
{
	public DynamicConfigMarkItemView(DynamicConfigMarkItem holder)
		: base(holder)
	{
	}

	public override void OnIconPathChanged(string iconPath)
	{
		UUISprite sprite = GetSprite(1);
		LoadIcon(sprite, iconPath);
	}
}
