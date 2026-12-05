using CSharpScript.Game.Module.Map.MapDefine;

namespace CSharpScript.Game.Module.Map.View.BaseMap.Assistant.MapFrameTaskQueue;

public class MapMarkPreemptiveFrameTask : IMapMarkPreemptiveFrameTask, IPreemptiveFrameTask
{
	public int Priority { get; set; }

	public TPreemptiveExecuteMethod Execute { get; set; }

	public TPreemptiveExecuteMethod? FrameExecute { get; set; }

	public TPreemptiveIsCompleteMethod? IsComplete { get; set; }

	public TPreemptiveCancelMethod? Cancel { get; set; }

	public TGetPreemptiveResultMethod? GetResult { get; set; }

	public EMarkType MarkType { get; set; }

	public int MarkId { get; set; }
}
