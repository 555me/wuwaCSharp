using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IAkEventMapType
{
	protected Aki.TDConfigMgr.Action.Fb.IAkEventMapType? FbInstance;

	protected IAkEventMapType_SetValue? PocoInterface;

	public virtual EAkEventMap Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EAkEventMap.PlayMapMusic;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IAkEventMapType_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IAkEventMapType 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IAkEventMapType_SetValue());
	}

	public static IAkEventMapType Create(Aki.TDConfigMgr.Action.Fb.IAkEventMapType? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IAkEventMapType
		{
			FbInstance = instance
		};
	}

	public static IAkEventMapType CreateFromSetValue(IAkEventMapType_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IAkEventMapType
		{
			PocoInterface = value
		};
	}

	public IAkEventMapType_SetValue ToSetValue()
	{
		return new IAkEventMapType_SetValue
		{
			Type = Type
		};
	}
}
