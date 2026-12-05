using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IStreamingSourceConfigBase
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IStreamingSourceConfigBase Instance;

	public virtual EStreamingSourceMode Type => (EStreamingSourceMode)Instance.Type;

	public static IStreamingSourceConfigBase Create(Aki.UniverseEditor.Interface.Fbs.Component.IStreamingSourceConfigBase? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IStreamingSourceConfigBase
		{
			Instance = instance.Value
		};
	}
}
