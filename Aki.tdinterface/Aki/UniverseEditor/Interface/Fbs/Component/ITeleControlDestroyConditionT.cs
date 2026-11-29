namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ITeleControlDestroyConditionT
{
	public ETeleControlDestroyCondition Type { get; set; }

	public ITeleControlDestroyConditionT()
	{
		Type = ETeleControlDestroyCondition.LetGo;
	}
}
