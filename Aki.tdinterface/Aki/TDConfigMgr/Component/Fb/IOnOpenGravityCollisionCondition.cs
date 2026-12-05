using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IOnOpenGravityCollisionCondition : IBulletCreateCondition
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IOnOpenGravityCollisionCondition Instance;

	public override EBulletCreateCondition Type => (EBulletCreateCondition)Instance.Type;

	public override long BulletId => Instance.BulletId;

	public static IOnOpenGravityCollisionCondition Create(Aki.UniverseEditor.Interface.Fbs.Component.IOnOpenGravityCollisionCondition? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IOnOpenGravityCollisionCondition
		{
			Instance = instance.Value
		};
	}
}
