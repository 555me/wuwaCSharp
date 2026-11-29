namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IThrowDestroyConditionT
{
	public ETeleControlDestroyCondition Type { get; set; }

	public float DelayTime { get; set; }

	public IThrowDestroyConditionT()
	{
		Type = ETeleControlDestroyCondition.LetGo;
		DelayTime = 0f;
	}
}
