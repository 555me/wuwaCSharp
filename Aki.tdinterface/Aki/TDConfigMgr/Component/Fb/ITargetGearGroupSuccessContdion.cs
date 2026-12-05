using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class ITargetGearGroupSuccessContdion
{
	private Aki.UniverseEditor.Interface.Fbs.Component.ITargetGearGroupSuccessContdion Instance;

	public virtual ETargetGearGroupSuccessCondition Type => (ETargetGearGroupSuccessCondition)Instance.Type;

	public static ITargetGearGroupSuccessContdion Create(Aki.UniverseEditor.Interface.Fbs.Component.ITargetGearGroupSuccessContdion? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ITargetGearGroupSuccessContdion
		{
			Instance = instance.Value
		};
	}
}
