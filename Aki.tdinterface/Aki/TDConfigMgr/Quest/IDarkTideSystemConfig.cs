using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class IDarkTideSystemConfig : IEnableSystemConfig
{
	protected new Aki.TDConfigMgr.Quest.Fb.IDarkTideSystemConfig? FbInstance;

	protected new IDarkTideSystemConfig_SetValue? PocoInterface;

	private IDarkTideBossEventModule _ModuleCache;

	private bool _ModuleInited;

	public override EEnableSystemType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EEnableSystemType.GradingSystem;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual IDarkTideBossEventModule Module
	{
		get
		{
			if (_ModuleInited)
			{
				return _ModuleCache;
			}
			_ModuleInited = true;
			if (FbInstance != null)
			{
				_ModuleCache = IDarkTideBossEventModule.Create(FbInstance.Module);
			}
			else
			{
				_ModuleCache = PocoInterface?.Module;
			}
			return _ModuleCache;
		}
		set
		{
			GetOrCreatePoco().Module = value;
			_ModuleInited = false;
		}
	}

	private IDarkTideSystemConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IDarkTideSystemConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IDarkTideSystemConfig_SetValue());
	}

	public static IDarkTideSystemConfig Create(Aki.TDConfigMgr.Quest.Fb.IDarkTideSystemConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IDarkTideSystemConfig
		{
			FbInstance = instance
		};
	}

	public static IDarkTideSystemConfig CreateFromSetValue(IDarkTideSystemConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IDarkTideSystemConfig
		{
			PocoInterface = value
		};
	}

	public new IDarkTideSystemConfig_SetValue ToSetValue()
	{
		return new IDarkTideSystemConfig_SetValue
		{
			Type = Type,
			Module = Module
		};
	}
}
