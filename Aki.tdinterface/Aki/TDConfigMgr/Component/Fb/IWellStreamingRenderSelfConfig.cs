using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IWellStreamingRenderSelfConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IWellStreamingRenderSelfConfig Instance;

	public virtual string RtActorRefKey => Instance.RtActorRefKey;

	public virtual string FallbackCubeMapKey => Instance.FallbackCubeMapKey;

	public static IWellStreamingRenderSelfConfig Create(Aki.UniverseEditor.Interface.Fbs.Component.IWellStreamingRenderSelfConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IWellStreamingRenderSelfConfig
		{
			Instance = instance.Value
		};
	}
}
