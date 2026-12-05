using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IChangeElementalBoxStateTargetBoxId : IChangeElementalBoxStateTarget
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IChangeElementalBoxStateTargetBoxId Instance;

	public override EChangeElementalBoxStateTargetType Type => (EChangeElementalBoxStateTargetType)Instance.Type;

	public virtual int TargetBoxId => Instance.TargetBoxId;

	public static IChangeElementalBoxStateTargetBoxId Create(Aki.UniverseEditor.Interface.Fbs.Action.IChangeElementalBoxStateTargetBoxId? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IChangeElementalBoxStateTargetBoxId
		{
			Instance = instance.Value
		};
	}
}
