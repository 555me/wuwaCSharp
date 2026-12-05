using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class DestroyQuest : ActionParams
{
	private IDestroyQuest Instance;

	public virtual int QuestId => Instance.QuestId;

	public virtual bool? IsDestroy
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.IsDestroy;
		}
	}

	public static DestroyQuest Create(IDestroyQuest? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new DestroyQuest
		{
			Instance = instance.Value
		};
	}
}
