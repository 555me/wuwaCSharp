using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IStateRepPerfMontagePath : IStateRepPerfBase
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IStateRepPerfMontagePath Instance;

	public override EStateRepPerfType Type => (EStateRepPerfType)Instance.Type;

	public virtual string MontagePath => Instance.MontagePath;

	public virtual string MontageName => Instance.MontageName;

	public static IStateRepPerfMontagePath Create(Aki.UniverseEditor.Interface.Fbs.Component.IStateRepPerfMontagePath? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IStateRepPerfMontagePath
		{
			Instance = instance.Value
		};
	}
}
