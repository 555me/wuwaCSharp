using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class ISurfingActivityGamePlayConfig : ISpecialGamePlayConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.ISurfingActivityGamePlayConfig Instance;

	public override ESpecialGamePlayConfigType Type => (ESpecialGamePlayConfigType)Instance.Type;

	public virtual string SurfingProcessDaPath => Instance.SurfingProcessDaPath;

	public virtual int SurfingSplineId => Instance.SurfingSplineId;

	public static ISurfingActivityGamePlayConfig Create(Aki.UniverseEditor.Interface.Fbs.Quest.ISurfingActivityGamePlayConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISurfingActivityGamePlayConfig
		{
			Instance = instance.Value
		};
	}
}
