using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class ITimeScheduleGenerateParams
{
	private Aki.UniverseEditor.Interface.Fbs.Component.ITimeScheduleGenerateParams Instance;

	public virtual ETimeScheduleGenerateType Type => (ETimeScheduleGenerateType)Instance.Type;

	public static ITimeScheduleGenerateParams Create(Aki.UniverseEditor.Interface.Fbs.Component.ITimeScheduleGenerateParams? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ITimeScheduleGenerateParams
		{
			Instance = instance.Value
		};
	}
}
