using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class ITeleControlDestroyCondition
{
	private Aki.UniverseEditor.Interface.Fbs.Component.ITeleControlDestroyCondition Instance;

	public virtual ETeleControlDestroyCondition Type => (ETeleControlDestroyCondition)Instance.Type;

	public static ITeleControlDestroyCondition Create(Aki.UniverseEditor.Interface.Fbs.Component.ITeleControlDestroyCondition? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ITeleControlDestroyCondition
		{
			Instance = instance.Value
		};
	}
}
