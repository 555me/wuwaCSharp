using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class SunSpiritCollectComponent : IComponentBase
{
	private ISunSpiritCollectComponent Instance;

	private ISunSpiritPlayerBattleConfig? _PlayerBattleConfigCache;

	private bool _PlayerBattleConfigInited;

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

	public virtual int AreaId => Instance.AreaId;

	public virtual float? SunSpiritScale
	{
		get
		{
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			return Instance.SunSpiritScale;
		}
	}

	public virtual ISunSpiritPlayerBattleConfig? PlayerBattleConfig
	{
		get
		{
			if (_PlayerBattleConfigInited)
			{
				return _PlayerBattleConfigCache;
			}
			_PlayerBattleConfigInited = true;
			_PlayerBattleConfigCache = ISunSpiritPlayerBattleConfig.Create(Instance.PlayerBattleConfig);
			return _PlayerBattleConfigCache;
		}
	}

	public static SunSpiritCollectComponent Create(ISunSpiritCollectComponent? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new SunSpiritCollectComponent
		{
			Instance = instance.Value
		};
	}
}
