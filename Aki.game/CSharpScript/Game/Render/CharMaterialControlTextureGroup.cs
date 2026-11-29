using UnrealEngine;

namespace CSharpScript.Game.Render;

public class CharMaterialControlTextureGroup
{
	public UTexture2D? End;

	public UTexture2D? Loop;

	public UTexture2D? Start;

	public CharMaterialControlTextureGroup(UTexture2D? end, UTexture2D? loop, UTexture2D? start)
	{
		End = end;
		Loop = loop;
		Start = start;
	}
}
