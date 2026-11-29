using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IOnThrowTriggerTimeCondition : IBulletCreateCondition
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IOnThrowTriggerTimeCondition Instance;

	public override EBulletCreateCondition Type => (EBulletCreateCondition)Instance.Type;

	public override long BulletId => Instance.BulletId;

	public virtual float TriggerTime => Instance.TriggerTime;

	public static IOnThrowTriggerTimeCondition Create(Aki.UniverseEditor.Interface.Fbs.Component.IOnThrowTriggerTimeCondition? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IOnThrowTriggerTimeCondition
		{
			Instance = instance.Value
		};
	}
}
