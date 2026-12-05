using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IOnHitCondition : IBulletCreateCondition
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IOnHitCondition Instance;

	public override EBulletCreateCondition Type => (EBulletCreateCondition)Instance.Type;

	public override long BulletId => Instance.BulletId;

	public static IOnHitCondition Create(Aki.UniverseEditor.Interface.Fbs.Component.IOnHitCondition? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IOnHitCondition
		{
			Instance = instance.Value
		};
	}
}
