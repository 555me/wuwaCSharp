namespace Aki.Game.Module.Activity.ActivityContent.Encircle;

public interface IQueueNode
{
	IHexPos Point { get; set; }

	IQueueNode? Next { get; set; }
}
