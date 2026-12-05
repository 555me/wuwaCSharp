using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class ITrampleTipType
{
	private Aki.UniverseEditor.Interface.Fbs.Component.ITrampleTipType Instance;

	public virtual ETrampleTipType Type => (ETrampleTipType)Instance.Type;

	public static ITrampleTipType Create(Aki.UniverseEditor.Interface.Fbs.Component.ITrampleTipType? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ITrampleTipType
		{
			Instance = instance.Value
		};
	}
}
