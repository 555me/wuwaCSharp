using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IThrowDestroyCondition : ITeleControlDestroyCondition
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IThrowDestroyCondition Instance;

	public override ETeleControlDestroyCondition Type => (ETeleControlDestroyCondition)Instance.Type;

	public virtual float DelayTime => Instance.DelayTime;

	public static IThrowDestroyCondition Create(Aki.UniverseEditor.Interface.Fbs.Component.IThrowDestroyCondition? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IThrowDestroyCondition
		{
			Instance = instance.Value
		};
	}
}
