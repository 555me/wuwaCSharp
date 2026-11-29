using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class ICheckSpringFestivalMixDrinksCompleted : ICheckSpringFestivalGameplayType
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.ICheckSpringFestivalMixDrinksCompleted Instance;

	public override ESpringFestivalGameplayType Type => (ESpringFestivalGameplayType)Instance.Type;

	public virtual int? Id
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.Id;
		}
	}

	public static ICheckSpringFestivalMixDrinksCompleted Create(Aki.UniverseEditor.Interface.Fbs.Quest.ICheckSpringFestivalMixDrinksCompleted? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ICheckSpringFestivalMixDrinksCompleted
		{
			Instance = instance.Value
		};
	}
}
