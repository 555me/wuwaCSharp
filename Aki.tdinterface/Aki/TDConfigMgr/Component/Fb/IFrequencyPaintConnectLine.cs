using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IFrequencyPaintConnectLine : IFrequencyPaintLineBase
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IFrequencyPaintConnectLine Instance;

	public override EFrequencyPaintLineType Type => (EFrequencyPaintLineType)Instance.Type;

	public virtual int EntityTarget => Instance.EntityTarget;

	public virtual string? EntityState => Instance.EntityState;

	public static IFrequencyPaintConnectLine Create(Aki.UniverseEditor.Interface.Fbs.Component.IFrequencyPaintConnectLine? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IFrequencyPaintConnectLine
		{
			Instance = instance.Value
		};
	}
}
