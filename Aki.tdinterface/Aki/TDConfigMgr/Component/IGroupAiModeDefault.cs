using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IGroupAiModeDefault : IGroupAiMode
{
	protected new Aki.TDConfigMgr.Component.Fb.IGroupAiModeDefault? FbInstance;

	protected new IGroupAiModeDefault_SetValue? PocoInterface;

	public override EGroupAiMode Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EGroupAiMode.Default;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IGroupAiModeDefault_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IGroupAiModeDefault 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IGroupAiModeDefault_SetValue());
	}

	public static IGroupAiModeDefault Create(Aki.TDConfigMgr.Component.Fb.IGroupAiModeDefault? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IGroupAiModeDefault
		{
			FbInstance = instance
		};
	}

	public static IGroupAiModeDefault CreateFromSetValue(IGroupAiModeDefault_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IGroupAiModeDefault
		{
			PocoInterface = value
		};
	}

	public new IGroupAiModeDefault_SetValue ToSetValue()
	{
		return new IGroupAiModeDefault_SetValue
		{
			Type = Type
		};
	}
}
