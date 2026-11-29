using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class ICiacconaAvgBoard : IShowUi
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.ICiacconaAvgBoard Instance;

	public override EShowUiType Type => (EShowUiType)Instance.Type;

	public virtual int? EndingId
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.EndingId;
		}
	}

	public static ICiacconaAvgBoard Create(Aki.UniverseEditor.Interface.Fbs.Quest.ICiacconaAvgBoard? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ICiacconaAvgBoard
		{
			Instance = instance.Value
		};
	}
}
