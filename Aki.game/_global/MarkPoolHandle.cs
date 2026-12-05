using CSharpScript.Game.Module.Map.Marks.MarkItemView;

public class MarkPoolHandle : IMarkPoolHandle
{
	public double RecycleTimeStamp { get; set; }

	public MarkPanelBase Obj { get; set; }

	public int? RefCount { get; set; }
}
