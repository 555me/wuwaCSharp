using CSharpScript.Game.Module.Map.MapDefine;
using UnrealEngine;

namespace CSharpScript.Game.Module.Map.Mark;

public class CreateMarkViewParams
{
	public EMapType MapType = EMapType.WorldMap;

	public float MarkScale = 1f;

	public UUIItem? ViewParent;
}
