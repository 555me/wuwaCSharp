using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class ICheckSpringFestivalGuessJokerCompleted : ICheckSpringFestivalGameplayType
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.ICheckSpringFestivalGuessJokerCompleted Instance;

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

	public static ICheckSpringFestivalGuessJokerCompleted Create(Aki.UniverseEditor.Interface.Fbs.Quest.ICheckSpringFestivalGuessJokerCompleted? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ICheckSpringFestivalGuessJokerCompleted
		{
			Instance = instance.Value
		};
	}
}
