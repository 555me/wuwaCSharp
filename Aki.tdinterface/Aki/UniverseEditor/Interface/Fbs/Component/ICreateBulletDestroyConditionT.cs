namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ICreateBulletDestroyConditionT
{
	public ETeleControlDestroyCondition Type { get; set; }

	public ICreateBulletDestroyConditionT()
	{
		Type = ETeleControlDestroyCondition.LetGo;
	}
}
