using Aki.TDConfigMgr.Action.Fb;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IGroupAiMonsterMember
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IGroupAiMonsterMember Instance;

	private PosAndRot? _RelativeTransformCache;

	private bool _RelativeTransformInited;

	private IGroupAiMonsterMemberActionTagAttach? _ActionTagAttachCache;

	private bool _ActionTagAttachInited;

	public virtual int EntityId => Instance.EntityId;

	public virtual PosAndRot RelativeTransform
	{
		get
		{
			if (_RelativeTransformInited)
			{
				return _RelativeTransformCache;
			}
			_RelativeTransformInited = true;
			_RelativeTransformCache = PosAndRot.Create(Instance.RelativeTransform);
			return _RelativeTransformCache;
		}
	}

	public virtual IGroupAiMonsterMemberActionTagAttach? ActionTagAttach
	{
		get
		{
			if (_ActionTagAttachInited)
			{
				return _ActionTagAttachCache;
			}
			_ActionTagAttachInited = true;
			_ActionTagAttachCache = IGroupAiMonsterMemberActionTagAttach.Create(Instance.ActionTagAttach);
			return _ActionTagAttachCache;
		}
	}

	public static IGroupAiMonsterMember Create(Aki.UniverseEditor.Interface.Fbs.Component.IGroupAiMonsterMember? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IGroupAiMonsterMember
		{
			Instance = instance.Value
		};
	}
}
