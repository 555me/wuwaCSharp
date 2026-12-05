using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IPlaySpineAnimation : ISetSpineAnimationType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IPlaySpineAnimation Instance;

	public override ESetSpineAnimation Type => (ESetSpineAnimation)Instance.Type;

	public virtual string Name => Instance.Name;

	public virtual bool IsLoop => Instance.IsLoop;

	public static IPlaySpineAnimation Create(Aki.UniverseEditor.Interface.Fbs.Action.IPlaySpineAnimation? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IPlaySpineAnimation
		{
			Instance = instance.Value
		};
	}
}
