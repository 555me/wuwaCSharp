using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IMonsterPerformConfig
{
	protected Aki.TDConfigMgr.Component.Fb.IMonsterPerformConfig? FbInstance;

	protected IMonsterPerformConfig_SetValue? PocoInterface;

	private IMonsterShowOnDeathEffect _ShowOnDeathCache;

	private bool _ShowOnDeathInited;

	public virtual IMonsterShowOnDeathEffect? ShowOnDeath
	{
		get
		{
			if (_ShowOnDeathInited)
			{
				return _ShowOnDeathCache;
			}
			_ShowOnDeathInited = true;
			if (FbInstance != null)
			{
				_ShowOnDeathCache = IMonsterShowOnDeathEffect.Create(FbInstance.ShowOnDeath);
			}
			else
			{
				_ShowOnDeathCache = PocoInterface?.ShowOnDeath;
			}
			return _ShowOnDeathCache;
		}
		set
		{
			GetOrCreatePoco().ShowOnDeath = value;
			_ShowOnDeathInited = false;
		}
	}

	private IMonsterPerformConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IMonsterPerformConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IMonsterPerformConfig_SetValue());
	}

	public static IMonsterPerformConfig Create(Aki.TDConfigMgr.Component.Fb.IMonsterPerformConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IMonsterPerformConfig
		{
			FbInstance = instance
		};
	}

	public static IMonsterPerformConfig CreateFromSetValue(IMonsterPerformConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IMonsterPerformConfig
		{
			PocoInterface = value
		};
	}

	public IMonsterPerformConfig_SetValue ToSetValue()
	{
		return new IMonsterPerformConfig_SetValue
		{
			ShowOnDeath = ShowOnDeath
		};
	}
}
