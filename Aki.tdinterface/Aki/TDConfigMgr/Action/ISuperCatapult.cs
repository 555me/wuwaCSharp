using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ISuperCatapult : ILeisureInteractType
{
	protected new Aki.TDConfigMgr.Action.Fb.ISuperCatapult? FbInstance;

	protected new ISuperCatapult_SetValue? PocoInterface;

	private ICatapultParam _ParamCache;

	private bool _ParamInited;

	public override ELeisureInteract Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ELeisureInteract.CustomSkill;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual ICatapultParam Param
	{
		get
		{
			if (_ParamInited)
			{
				return _ParamCache;
			}
			_ParamInited = true;
			if (FbInstance != null)
			{
				_ParamCache = ICatapultParam.Create(FbInstance.Param);
			}
			else
			{
				_ParamCache = PocoInterface?.Param;
			}
			return _ParamCache;
		}
		set
		{
			GetOrCreatePoco().Param = value;
			_ParamInited = false;
		}
	}

	private ISuperCatapult_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ISuperCatapult 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ISuperCatapult_SetValue());
	}

	public static ISuperCatapult Create(Aki.TDConfigMgr.Action.Fb.ISuperCatapult? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISuperCatapult
		{
			FbInstance = instance
		};
	}

	public static ISuperCatapult CreateFromSetValue(ISuperCatapult_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISuperCatapult
		{
			PocoInterface = value
		};
	}

	public new ISuperCatapult_SetValue ToSetValue()
	{
		return new ISuperCatapult_SetValue
		{
			Type = Type,
			Param = Param
		};
	}
}
