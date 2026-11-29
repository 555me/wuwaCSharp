using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class INoiseRemovalBoarderBase
{
	protected Aki.TDConfigMgr.Component.Fb.INoiseRemovalBoarderBase? FbInstance;

	protected INoiseRemovalBoarderBase_SetValue? PocoInterface;

	public virtual ENoiseRemovalBoarderShape Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ENoiseRemovalBoarderShape.Box;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private INoiseRemovalBoarderBase_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("INoiseRemovalBoarderBase 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new INoiseRemovalBoarderBase_SetValue());
	}

	public static INoiseRemovalBoarderBase Create(Aki.TDConfigMgr.Component.Fb.INoiseRemovalBoarderBase? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new INoiseRemovalBoarderBase
		{
			FbInstance = instance
		};
	}

	public static INoiseRemovalBoarderBase CreateFromSetValue(INoiseRemovalBoarderBase_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new INoiseRemovalBoarderBase
		{
			PocoInterface = value
		};
	}

	public INoiseRemovalBoarderBase_SetValue ToSetValue()
	{
		return new INoiseRemovalBoarderBase_SetValue
		{
			Type = Type
		};
	}
}
