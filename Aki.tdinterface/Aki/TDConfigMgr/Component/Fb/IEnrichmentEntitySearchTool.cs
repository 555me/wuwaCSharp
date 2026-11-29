using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IEnrichmentEntitySearchTool
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IEnrichmentEntitySearchTool Instance;

	public virtual int TargetType => Instance.TargetType;

	public virtual float Radius => Instance.Radius;

	public virtual float Height => Instance.Height;

	public static IEnrichmentEntitySearchTool Create(Aki.UniverseEditor.Interface.Fbs.Component.IEnrichmentEntitySearchTool? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IEnrichmentEntitySearchTool
		{
			Instance = instance.Value
		};
	}
}
