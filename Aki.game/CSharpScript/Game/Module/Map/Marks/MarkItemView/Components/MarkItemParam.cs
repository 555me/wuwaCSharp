using System;

namespace CSharpScript.Game.Module.Map.Marks.MarkItemView.Components;

public class MarkItemParam : IMarkItemParam
{
	public string Txt { get; set; }

	public int? FontSize { get; set; }

	public Nullable AnchorOffset { get; set; }

	public float? OutlineSize { get; set; }

	public Nullable OutlineColor { get; set; }
}
