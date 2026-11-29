using System;

namespace CSharpScript.Game.Module.Map.Marks.MarkItemView.Components;

public interface IMarkItemParam
{
	string Txt { get; set; }

	int? FontSize { get; set; }

	Nullable AnchorOffset { get; set; }

	float? OutlineSize { get; set; }

	Nullable OutlineColor { get; set; }
}
