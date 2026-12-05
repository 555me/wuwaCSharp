using CSharpScript.Game.Module.Map.MapDefine;

namespace CSharpScript.Game.Module.Map.View.BaseMap.Assistant.MapFrameTaskQueue;

public interface IMapMarkPreemptiveFrameTask : IPreemptiveFrameTask
{
	EMarkType MarkType { get; set; }

	int MarkId { get; set; }
}
