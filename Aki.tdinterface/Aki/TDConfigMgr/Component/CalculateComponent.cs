using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action;
using Aki.TDConfigMgr.Action.Fb;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class CalculateComponent : IComponentBase
{
	protected new Aki.TDConfigMgr.Component.Fb.CalculateComponent? FbInstance;

	protected new CalculateComponent_SetValue? PocoInterface;

	private List<Aki.TDConfigMgr.Action.INumberVar> _VarsCache;

	private bool _VarsInited;

	private List<Aki.TDConfigMgr.Action.IFunction> _FunctionsCache;

	private bool _FunctionsInited;

	public override bool? Disabled
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Disabled;
			}
			return PocoInterface?.Disabled;
		}
		set
		{
			GetOrCreatePoco().Disabled = value;
		}
	}

	public override bool? EdIsLocked
	{
		get
		{
			if (PocoInterface != null)
			{
				return PocoInterface.EdIsLocked;
			}
			return null;
		}
		set
		{
			GetOrCreatePoco().EdIsLocked = value;
		}
	}

	public virtual List<Aki.TDConfigMgr.Action.INumberVar> Vars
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
				List<Aki.TDConfigMgr.Action.Fb.INumberVar> vars = FbInstance.Vars;
				if (vars != null)
				{
					_VarsCache = new List<Aki.TDConfigMgr.Action.INumberVar>(vars.Count);
					for (int i = 0; i < vars.Count; i++)
					{
						_VarsCache.Add(Aki.TDConfigMgr.Action.INumberVar.Create(vars[i]));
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

	public virtual List<Aki.TDConfigMgr.Action.IFunction> Functions
	{
		get
		{
			if (_FunctionsInited)
			{
				return _FunctionsCache;
			}
			_FunctionsInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Action.Fb.IFunction> functions = FbInstance.Functions;
				if (functions != null)
				{
					_FunctionsCache = new List<Aki.TDConfigMgr.Action.IFunction>(functions.Count);
					for (int i = 0; i < functions.Count; i++)
					{
						_FunctionsCache.Add(Aki.TDConfigMgr.Action.IFunction.Create(functions[i]));
					}
				}
			}
			else
			{
				_FunctionsCache = PocoInterface?.Functions;
			}
			return _FunctionsCache;
		}
		set
		{
			GetOrCreatePoco().Functions = value;
			_FunctionsInited = false;
		}
	}

	private CalculateComponent_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("CalculateComponent 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new CalculateComponent_SetValue());
	}

	public static CalculateComponent Create(Aki.TDConfigMgr.Component.Fb.CalculateComponent? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new CalculateComponent
		{
			FbInstance = instance
		};
	}

	public static CalculateComponent CreateFromSetValue(CalculateComponent_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new CalculateComponent
		{
			PocoInterface = value
		};
	}

	public new CalculateComponent_SetValue ToSetValue()
	{
		return new CalculateComponent_SetValue
		{
			Disabled = Disabled,
			EdIsLocked = EdIsLocked,
			Vars = Vars,
			Functions = Functions
		};
	}
}
