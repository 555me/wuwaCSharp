using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ISubtitleStyleBase
{
	protected Aki.TDConfigMgr.Action.Fb.ISubtitleStyleBase? FbInstance;

	protected ISubtitleStyleBase_SetValue? PocoInterface;

	public virtual ESubtitleStyle Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ESubtitleStyle.LevelA;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private ISubtitleStyleBase_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ISubtitleStyleBase 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ISubtitleStyleBase_SetValue());
	}

	public static ISubtitleStyleBase Create(Aki.TDConfigMgr.Action.Fb.ISubtitleStyleBase? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISubtitleStyleBase
		{
			FbInstance = instance
		};
	}

	public static ISubtitleStyleBase CreateFromSetValue(ISubtitleStyleBase_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISubtitleStyleBase
		{
			PocoInterface = value
		};
	}

	public ISubtitleStyleBase_SetValue ToSetValue()
	{
		return new ISubtitleStyleBase_SetValue
		{
			Type = Type
		};
	}
}
