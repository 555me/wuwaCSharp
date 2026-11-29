using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class ITetrisPlayModeMainLine : ITetrisPlayModeBase
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.ITetrisPlayModeMainLine Instance;

	public override ETetrisPlayMode Type => (ETetrisPlayMode)Instance.Type;

	public virtual int EntityId => Instance.EntityId;

	public virtual string EntityState => Instance.EntityState;

	public virtual int? FieldHeight
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.FieldHeight;
		}
	}

	public static ITetrisPlayModeMainLine Create(Aki.UniverseEditor.Interface.Fbs.Quest.ITetrisPlayModeMainLine? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ITetrisPlayModeMainLine
		{
			Instance = instance.Value
		};
	}
}
