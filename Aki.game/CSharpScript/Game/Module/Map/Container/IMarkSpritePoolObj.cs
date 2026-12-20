using System.Collections.Generic;
using UnrealEngine;

namespace CSharpScript.Game.Module.Map.Container;

public interface IMarkSpritePoolObj
{
	string SpritePath { get; set; }

	double RecycleTimeStamp { get; set; }

	ULGUISpriteData_BaseObject Obj { get; set; }

	int Ref { get; }

	HashSet<int> RefComponents { get; }
}
