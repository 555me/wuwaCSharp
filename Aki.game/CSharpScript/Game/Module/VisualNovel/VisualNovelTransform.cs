using System;

namespace CSharpScript.Game.Module.VisualNovel;

public readonly struct VisualNovelTransform
{
	public float X { get; }

	public float Y { get; }

	public float Scale { get; }

	public VisualNovelTransform(float x, float y, float scale)
	{
		X = x;
		Y = y;
		Scale = scale;
	}

	public static VisualNovelTransform Merge(VisualNovelTransform current, float? x, float? y, float? scale)
	{
		return new VisualNovelTransform(x ?? current.X, y ?? current.Y, Math.Max(scale ?? current.Scale, 0f));
	}
}
