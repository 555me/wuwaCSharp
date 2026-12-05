using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class ILetGoDestroyCondition : ITeleControlDestroyCondition
{
	private Aki.UniverseEditor.Interface.Fbs.Component.ILetGoDestroyCondition Instance;

	public override ETeleControlDestroyCondition Type => (ETeleControlDestroyCondition)Instance.Type;

	public static ILetGoDestroyCondition Create(Aki.UniverseEditor.Interface.Fbs.Component.ILetGoDestroyCondition? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ILetGoDestroyCondition
		{
			Instance = instance.Value
		};
	}
}
