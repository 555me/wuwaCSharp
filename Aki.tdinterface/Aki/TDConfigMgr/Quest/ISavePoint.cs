using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class ISavePoint : ISaveConfigType
{
	protected new Aki.TDConfigMgr.Quest.Fb.ISavePoint? FbInstance;

	protected new ISavePoint_SetValue? PocoInterface;

	private IPositionRollbackConfig _PosRollbackCfgCache;

	private bool _PosRollbackCfgInited;

	public override ESaveConfig Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ESaveConfig.SaveNew;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual bool? RelinkRollback
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.RelinkRollback;
			}
			return PocoInterface?.RelinkRollback;
		}
		set
		{
			GetOrCreatePoco().RelinkRollback = value;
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
			if (FbInstance != null)
			{
				_PosRollbackCfgCache = IPositionRollbackConfig.Create(FbInstance.PosRollbackCfg);
			}
			else
			{
				_PosRollbackCfgCache = PocoInterface?.PosRollbackCfg;
			}
			return _PosRollbackCfgCache;
		}
		set
		{
			GetOrCreatePoco().PosRollbackCfg = value;
			_PosRollbackCfgInited = false;
		}
	}

	private ISavePoint_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ISavePoint 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ISavePoint_SetValue());
	}

	public static ISavePoint Create(Aki.TDConfigMgr.Quest.Fb.ISavePoint? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISavePoint
		{
			FbInstance = instance
		};
	}

	public static ISavePoint CreateFromSetValue(ISavePoint_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISavePoint
		{
			PocoInterface = value
		};
	}

	public new ISavePoint_SetValue ToSetValue()
	{
		return new ISavePoint_SetValue
		{
			Type = Type,
			RelinkRollback = RelinkRollback,
			PosRollbackCfg = PosRollbackCfg
		};
	}
}
