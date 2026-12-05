using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class RoleMotionInteractComponent : IComponentBase
{
	private IRoleMotionInteractComponent Instance;

	private IPetalGrabRoleMotionInteract? _MotionInteractConfigCache;

	private bool _MotionInteractConfigInited;

	public override bool? Disabled
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.Disabled;
		}
	}

	public override bool? EdIsLocked => null;

	public virtual IPetalGrabRoleMotionInteract MotionInteractConfig
	{
		get
		{
			if (_MotionInteractConfigInited)
			{
				return _MotionInteractConfigCache;
			}
			_MotionInteractConfigInited = true;
			_MotionInteractConfigCache = IPetalGrabRoleMotionInteract.Create(Instance.MotionInteractConfig);
			return _MotionInteractConfigCache;
		}
	}

	public static RoleMotionInteractComponent Create(IRoleMotionInteractComponent? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new RoleMotionInteractComponent
		{
			Instance = instance.Value
		};
	}
}
