using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class ISavePoint : ISaveConfigType
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.ISavePoint Instance;

	private IPositionRollbackConfig? _PosRollbackCfgCache;

	private bool _PosRollbackCfgInited;

	public override ESaveConfig Type => (ESaveConfig)Instance.Type;

	public virtual bool? RelinkRollback
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.RelinkRollback;
		}
	}

	public virtual IPositionRollbackConfig? PosRollbackCfg
	{
		get
		{
			if (_PosRollbackCfgInited)
			{
				return _PosRollbackCfgCache;
			}
			_PosRollbackCfgInited = true;
			_PosRollbackCfgCache = IPositionRollbackConfig.Create(Instance.PosRollbackCfg);
			return _PosRollbackCfgCache;
		}
	}

	public static ISavePoint Create(Aki.UniverseEditor.Interface.Fbs.Quest.ISavePoint? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISavePoint
		{
			Instance = instance.Value
		};
	}
}
