namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ILetGoDestroyConditionT
{
	public ETeleControlDestroyCondition Type { get; set; }

	public ILetGoDestroyConditionT()
	{
		Type = ETeleControlDestroyCondition.LetGo;
	}
}
