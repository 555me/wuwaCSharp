using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class ICheckSpringFestivalGameplayType
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.ICheckSpringFestivalGameplayType Instance;

	public virtual ESpringFestivalGameplayType Type => (ESpringFestivalGameplayType)Instance.Type;

	public static ICheckSpringFestivalGameplayType Create(Aki.UniverseEditor.Interface.Fbs.Quest.ICheckSpringFestivalGameplayType? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ICheckSpringFestivalGameplayType
		{
			Instance = instance.Value
		};
	}
}
