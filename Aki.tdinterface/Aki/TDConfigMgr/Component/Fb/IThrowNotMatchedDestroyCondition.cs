using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IThrowNotMatchedDestroyCondition : ITeleControlDestroyCondition
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IThrowNotMatchedDestroyCondition Instance;

	public override ETeleControlDestroyCondition Type => (ETeleControlDestroyCondition)Instance.Type;

	public virtual float DelayTime => Instance.DelayTime;

	public static IThrowNotMatchedDestroyCondition Create(Aki.UniverseEditor.Interface.Fbs.Component.IThrowNotMatchedDestroyCondition? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IThrowNotMatchedDestroyCondition
		{
			Instance = instance.Value
		};
	}
}
