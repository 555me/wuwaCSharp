using Aki.TDConfigMgr.Action.Fb;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class DynamicTeleportComponent : IComponentBase
{
	private IDynamicTeleportComponent Instance;

	private PosA? _OffsetCache;

	private bool _OffsetInited;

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

	public virtual PosA Offset
	{
		get
		{
			if (_OffsetInited)
			{
				return _OffsetCache;
			}
			_OffsetInited = true;
			_OffsetCache = PosA.Create(Instance.Offset);
			return _OffsetCache;
		}
	}

	public virtual int PhantomSkillId => Instance.PhantomSkillId;

	public static DynamicTeleportComponent Create(IDynamicTeleportComponent? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new DynamicTeleportComponent
		{
			Instance = instance.Value
		};
	}
}
