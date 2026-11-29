using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IGroupAiMonsterMemberActionTagAttach
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IGroupAiMonsterMemberActionTagAttach Instance;

	public virtual string ActionTag => Instance.ActionTag;

	public virtual int? AttachEntityId
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.AttachEntityId;
		}
	}

	public static IGroupAiMonsterMemberActionTagAttach Create(Aki.UniverseEditor.Interface.Fbs.Component.IGroupAiMonsterMemberActionTagAttach? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IGroupAiMonsterMemberActionTagAttach
		{
			Instance = instance.Value
		};
	}
}
