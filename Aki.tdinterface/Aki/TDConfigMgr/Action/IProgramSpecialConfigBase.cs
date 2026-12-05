using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IProgramSpecialConfigBase
{
	protected Aki.TDConfigMgr.Action.Fb.IProgramSpecialConfigBase? FbInstance;

	protected IProgramSpecialConfigBase_SetValue? PocoInterface;

	public virtual EPlayMovieProgramSpecialConfigType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EPlayMovieProgramSpecialConfigType.Mp4UiReplaceMaterial;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IProgramSpecialConfigBase_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IProgramSpecialConfigBase 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IProgramSpecialConfigBase_SetValue());
	}

	public static IProgramSpecialConfigBase Create(Aki.TDConfigMgr.Action.Fb.IProgramSpecialConfigBase? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IProgramSpecialConfigBase
		{
			FbInstance = instance
		};
	}

	public static IProgramSpecialConfigBase CreateFromSetValue(IProgramSpecialConfigBase_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IProgramSpecialConfigBase
		{
			PocoInterface = value
		};
	}

	public IProgramSpecialConfigBase_SetValue ToSetValue()
	{
		return new IProgramSpecialConfigBase_SetValue
		{
			Type = Type
		};
	}
}
