using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IMechStuntHighSpeed : IMechStuntConfigType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IMechStuntHighSpeed Instance;

	public override EMechStuntType Type => (EMechStuntType)Instance.Type;

	public static IMechStuntHighSpeed Create(Aki.UniverseEditor.Interface.Fbs.Action.IMechStuntHighSpeed? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IMechStuntHighSpeed
		{
			Instance = instance.Value
		};
	}
}
