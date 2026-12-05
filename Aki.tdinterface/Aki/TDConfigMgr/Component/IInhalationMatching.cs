using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IInhalationMatching
{
	protected Aki.TDConfigMgr.Component.Fb.IInhalationMatching? FbInstance;

	protected IInhalationMatching_SetValue? PocoInterface;

	private ICategoryMatchingCondition _EntityMatchCache;

	private bool _EntityMatchInited;

	public virtual int InhalationStrength
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.InhalationStrength;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.InhalationStrength;
		}
		set
		{
			GetOrCreatePoco().InhalationStrength = value;
		}
	}

	public virtual ICategoryMatchingCondition EntityMatch
	{
		get
		{
			if (_EntityMatchInited)
			{
				return _EntityMatchCache;
			}
			_EntityMatchInited = true;
			if (FbInstance != null)
			{
				_EntityMatchCache = ICategoryMatchingCondition.Create(FbInstance.EntityMatch);
			}
			else
			{
				_EntityMatchCache = PocoInterface?.EntityMatch;
			}
			return _EntityMatchCache;
		}
		set
		{
			GetOrCreatePoco().EntityMatch = value;
			_EntityMatchInited = false;
		}
	}

	private IInhalationMatching_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IInhalationMatching 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IInhalationMatching_SetValue());
	}

	public static IInhalationMatching Create(Aki.TDConfigMgr.Component.Fb.IInhalationMatching? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IInhalationMatching
		{
			FbInstance = instance
		};
	}

	public static IInhalationMatching CreateFromSetValue(IInhalationMatching_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IInhalationMatching
		{
			PocoInterface = value
		};
	}

	public IInhalationMatching_SetValue ToSetValue()
	{
		return new IInhalationMatching_SetValue
		{
			InhalationStrength = InhalationStrength,
			EntityMatch = EntityMatch
		};
	}
}
