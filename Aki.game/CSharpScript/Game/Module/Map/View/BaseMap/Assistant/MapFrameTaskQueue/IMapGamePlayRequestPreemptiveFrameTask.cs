namespace CSharpScript.Game.Module.Map.View.BaseMap.Assistant.MapFrameTaskQueue;

public interface IMapGamePlayRequestPreemptiveFrameTask : IPreemptiveFrameTask
{
	int MarkId { get; set; }

	int GamePlayId { get; set; }

	int InstId { get; set; }
}
