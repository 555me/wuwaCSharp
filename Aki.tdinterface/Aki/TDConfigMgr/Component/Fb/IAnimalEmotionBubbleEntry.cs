using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IAnimalEmotionBubbleEntry
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IAnimalEmotionBubbleEntry Instance;

	public virtual string MontagePath => Instance.MontagePath;

	public virtual string EmotionName => Instance.EmotionName;

	public static IAnimalEmotionBubbleEntry Create(Aki.UniverseEditor.Interface.Fbs.Component.IAnimalEmotionBubbleEntry? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IAnimalEmotionBubbleEntry
		{
			Instance = instance.Value
		};
	}
}
