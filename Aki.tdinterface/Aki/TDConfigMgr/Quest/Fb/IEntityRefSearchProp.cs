using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class IEntityRefSearchProp
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.IEntityRefSearchProp Instance;

	public virtual string SearchText => Instance.SearchText;

	public virtual int? ResultCount
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.ResultCount;
		}
	}

	public virtual int? ResultIndex
	{
		get
		{
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			return Instance.ResultIndex;
		}
	}

	public static IEntityRefSearchProp Create(Aki.UniverseEditor.Interface.Fbs.Quest.IEntityRefSearchProp? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IEntityRefSearchProp
		{
			Instance = instance.Value
		};
	}
}
