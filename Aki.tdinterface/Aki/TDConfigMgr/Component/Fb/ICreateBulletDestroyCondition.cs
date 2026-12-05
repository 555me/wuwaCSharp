using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class ICreateBulletDestroyCondition : ITeleControlDestroyCondition
{
	private Aki.UniverseEditor.Interface.Fbs.Component.ICreateBulletDestroyCondition Instance;

	public override ETeleControlDestroyCondition Type => (ETeleControlDestroyCondition)Instance.Type;

	public static ICreateBulletDestroyCondition Create(Aki.UniverseEditor.Interface.Fbs.Component.ICreateBulletDestroyCondition? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ICreateBulletDestroyCondition
		{
			Instance = instance.Value
		};
	}
}
