namespace Aki.Game.Module.Activity.ActivityContent.Encircle;

public class QueueNode : IQueueNode
{
	public IHexPos Point { get; set; }

	public IQueueNode? Next { get; set; }
}
