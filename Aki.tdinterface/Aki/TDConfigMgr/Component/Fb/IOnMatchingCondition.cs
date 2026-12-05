using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IOnMatchingCondition : IBulletCreateCondition
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IOnMatchingCondition Instance;

	public override EBulletCreateCondition Type => (EBulletCreateCondition)Instance.Type;

	public override long BulletId => Instance.BulletId;

	public static IOnMatchingCondition Create(Aki.UniverseEditor.Interface.Fbs.Component.IOnMatchingCondition? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IOnMatchingCondition
		{
			Instance = instance.Value
		};
	}
}
