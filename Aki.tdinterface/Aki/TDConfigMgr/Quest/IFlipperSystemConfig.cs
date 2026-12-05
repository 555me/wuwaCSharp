using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class IFlipperSystemConfig : IEnableSystemConfig
{
	protected new Aki.TDConfigMgr.Quest.Fb.IFlipperSystemConfig? FbInstance;

	protected new IFlipperSystemConfig_SetValue? PocoInterface;

	private List<IFlipperSystemVar> _VarsCache;

	private bool _VarsInited;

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

	public virtual List<IFlipperSystemVar> Vars
	{
		get
		{
			if (_VarsInited)
			{
				return _VarsCache;
			}
			_VarsInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Quest.Fb.IFlipperSystemVar> vars = FbInstance.Vars;
				if (vars != null)
				{
					_VarsCache = new List<IFlipperSystemVar>(vars.Count);
					for (int i = 0; i < vars.Count; i++)
					{
						_VarsCache.Add(IFlipperSystemVar.Create(vars[i]));
					}
				}
			}
			else
			{
				_VarsCache = PocoInterface?.Vars;
			}
			return _VarsCache;
		}
		set
		{
			GetOrCreatePoco().Vars = value;
			_VarsInited = false;
		}
	}

	private IFlipperSystemConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IFlipperSystemConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IFlipperSystemConfig_SetValue());
	}

	public static IFlipperSystemConfig Create(Aki.TDConfigMgr.Quest.Fb.IFlipperSystemConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IFlipperSystemConfig
		{
			FbInstance = instance
		};
	}

	public static IFlipperSystemConfig CreateFromSetValue(IFlipperSystemConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IFlipperSystemConfig
		{
			PocoInterface = value
		};
	}

	public new IFlipperSystemConfig_SetValue ToSetValue()
	{
		return new IFlipperSystemConfig_SetValue
		{
			Type = Type,
			Vars = Vars
		};
	}
}
