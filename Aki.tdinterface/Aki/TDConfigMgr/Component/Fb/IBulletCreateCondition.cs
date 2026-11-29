using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IBulletCreateCondition
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IBulletCreateCondition Instance;

	public virtual EBulletCreateCondition Type => (EBulletCreateCondition)Instance.Type;

	public virtual long BulletId => Instance.BulletId;

	public static IBulletCreateCondition Create(Aki.UniverseEditor.Interface.Fbs.Component.IBulletCreateCondition? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IBulletCreateCondition
		{
			Instance = instance.Value
		};
	}
}
