using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IEntityMatchAllCharacter : IEntityMatchConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IEntityMatchAllCharacter Instance;

	public override EEntityMatchType Type => (EEntityMatchType)Instance.Type;

	public static IEntityMatchAllCharacter Create(Aki.UniverseEditor.Interface.Fbs.Component.IEntityMatchAllCharacter? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IEntityMatchAllCharacter
		{
			Instance = instance.Value
		};
	}
}
