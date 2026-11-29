using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class INpcSpecialMarkTrafficLight : INpcSpecialMarkBase
{
	private Aki.UniverseEditor.Interface.Fbs.Component.INpcSpecialMarkTrafficLight Instance;

	public override ESpecialNpcMarkType Type => (ESpecialNpcMarkType)Instance.Type;

	public static INpcSpecialMarkTrafficLight Create(Aki.UniverseEditor.Interface.Fbs.Component.INpcSpecialMarkTrafficLight? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new INpcSpecialMarkTrafficLight
		{
			Instance = instance.Value
		};
	}
}
