using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IConnectorEffectConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IConnectorEffectConfig Instance;

	public virtual string EffectPath => Instance.EffectPath;

	public virtual string? StartPoint => Instance.StartPoint;

	public virtual string? EndPoint => Instance.EndPoint;

	public static IConnectorEffectConfig Create(Aki.UniverseEditor.Interface.Fbs.Component.IConnectorEffectConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IConnectorEffectConfig
		{
			Instance = instance.Value
		};
	}
}
