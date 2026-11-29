using CSharpScript.Game.Module.Map.Marks.MarkItemView;

public interface IMarkPoolHandle
{
	double RecycleTimeStamp { get; set; }

	MarkPanelBase Obj { get; set; }

	int? RefCount { get; set; }
}
