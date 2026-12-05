using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IMechStuntBurrow : IMechStuntConfigType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IMechStuntBurrow Instance;

	public override EMechStuntType Type => (EMechStuntType)Instance.Type;

	public static IMechStuntBurrow Create(Aki.UniverseEditor.Interface.Fbs.Action.IMechStuntBurrow? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IMechStuntBurrow
		{
			Instance = instance.Value
		};
	}
}
