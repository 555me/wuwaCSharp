using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IVisualNovelActivityActionSolarSchool : IVisualNovelActivityActionConfigBase
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IVisualNovelActivityActionSolarSchool Instance;

	public override EVisualNovelSubType Type => (EVisualNovelSubType)Instance.Type;

	public virtual int SolarSchoolActionId => Instance.SolarSchoolActionId;

	public static IVisualNovelActivityActionSolarSchool Create(Aki.UniverseEditor.Interface.Fbs.Action.IVisualNovelActivityActionSolarSchool? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IVisualNovelActivityActionSolarSchool
		{
			Instance = instance.Value
		};
	}
}
