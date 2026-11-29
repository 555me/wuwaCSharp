using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class ISceneTextGuideUiScaleConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Component.ISceneTextGuideUiScaleConfig Instance;

	public virtual int MinDist => Instance.MinDist;

	public virtual int MaxDist => Instance.MaxDist;

	public virtual float MinScale => Instance.MinScale;

	public virtual float MaxScale => Instance.MaxScale;

	public virtual ESceneTextGuideUiScaleType ScaleType => (ESceneTextGuideUiScaleType)Instance.ScaleType;

	public static ISceneTextGuideUiScaleConfig Create(Aki.UniverseEditor.Interface.Fbs.Component.ISceneTextGuideUiScaleConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISceneTextGuideUiScaleConfig
		{
			Instance = instance.Value
		};
	}
}
