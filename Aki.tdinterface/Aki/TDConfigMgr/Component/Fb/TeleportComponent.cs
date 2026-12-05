using Aki.TDConfigMgr.Action.Fb;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class TeleportComponent : IComponentBase
{
	private ITeleportComponent Instance;

	private PosA? _TeleportPosCache;

	private bool _TeleportPosInited;

	private IGravityFlipTeleportConfig? _GravityConfigCache;

	private bool _GravityConfigInited;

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

	public virtual int TeleporterId => Instance.TeleporterId;

	public virtual PosA TeleportPos
	{
		get
		{
			if (_TeleportPosInited)
			{
				return _TeleportPosCache;
			}
			_TeleportPosInited = true;
			_TeleportPosCache = PosA.Create(Instance.TeleportPos);
			return _TeleportPosCache;
		}
	}

	public virtual IGravityFlipTeleportConfig? GravityConfig
	{
		get
		{
			if (_GravityConfigInited)
			{
				return _GravityConfigCache;
			}
			_GravityConfigInited = true;
			_GravityConfigCache = IGravityFlipTeleportConfig.Create(Instance.GravityConfig);
			return _GravityConfigCache;
		}
	}

	public static TeleportComponent Create(ITeleportComponent? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new TeleportComponent
		{
			Instance = instance.Value
		};
	}
}
