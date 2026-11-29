using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IInhalationConfig
{
	protected Aki.TDConfigMgr.Component.Fb.IInhalationConfig? FbInstance;

	protected IInhalationConfig_SetValue? PocoInterface;

	private IInhalationMatching _InhalationMatchingCache;

	private bool _InhalationMatchingInited;

	public virtual IInhalationMatching InhalationMatching
	{
		get
		{
			if (_InhalationMatchingInited)
			{
				return _InhalationMatchingCache;
			}
			_InhalationMatchingInited = true;
			if (FbInstance != null)
			{
				_InhalationMatchingCache = IInhalationMatching.Create(FbInstance.InhalationMatching);
			}
			else
			{
				_InhalationMatchingCache = PocoInterface?.InhalationMatching;
			}
			return _InhalationMatchingCache;
		}
		set
		{
			GetOrCreatePoco().InhalationMatching = value;
			_InhalationMatchingInited = false;
		}
	}

	public virtual IInhalationPerformanceType InhalationPerformance
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.InhalationPerformance;
			}
			return PocoInterface?.InhalationPerformance;
		}
		set
		{
			GetOrCreatePoco().InhalationPerformance = value;
		}
	}

	private IInhalationConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IInhalationConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IInhalationConfig_SetValue());
	}

	public static IInhalationConfig Create(Aki.TDConfigMgr.Component.Fb.IInhalationConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IInhalationConfig
		{
			FbInstance = instance
		};
	}

	public static IInhalationConfig CreateFromSetValue(IInhalationConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IInhalationConfig
		{
			PocoInterface = value
		};
	}

	public IInhalationConfig_SetValue ToSetValue()
	{
		return new IInhalationConfig_SetValue
		{
			InhalationMatching = InhalationMatching,
			InhalationPerformance = InhalationPerformance
		};
	}
}
