using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IReigns : IUiGame
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IReigns Instance;

	public override ESimpleGameplayType Type => (ESimpleGameplayType)Instance.Type;

	public virtual int ReignsId => Instance.ReignsId;

	public static IReigns Create(Aki.UniverseEditor.Interface.Fbs.Action.IReigns? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IReigns
		{
			Instance = instance.Value
		};
	}
}
