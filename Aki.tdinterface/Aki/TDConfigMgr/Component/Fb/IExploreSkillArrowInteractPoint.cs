using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IExploreSkillArrowInteractPoint : IExploreSkillInteractType
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IExploreSkillArrowInteractPoint Instance;

	public override EExploreSkillInteractType Type => (EExploreSkillInteractType)Instance.Type;

	public virtual float MinDistance => Instance.MinDistance;

	public virtual float InteractWaitTime => Instance.InteractWaitTime;

	public virtual float ShootWaitTime => Instance.ShootWaitTime;

	public static IExploreSkillArrowInteractPoint Create(Aki.UniverseEditor.Interface.Fbs.Component.IExploreSkillArrowInteractPoint? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IExploreSkillArrowInteractPoint
		{
			Instance = instance.Value
		};
	}
}
