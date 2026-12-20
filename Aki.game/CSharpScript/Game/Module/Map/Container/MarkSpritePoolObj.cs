using System.Collections.Generic;
using UnrealEngine;

namespace CSharpScript.Game.Module.Map.Container;

public class MarkSpritePoolObj : IMarkSpritePoolObj
{
	public string SpritePath { get; set; }

	public double RecycleTimeStamp { get; set; }

	public ULGUISpriteData_BaseObject Obj { get; set; }

	public int Ref => RefComponents.Count;

	public HashSet<int> RefComponents { get; } = new HashSet<int>();
}
