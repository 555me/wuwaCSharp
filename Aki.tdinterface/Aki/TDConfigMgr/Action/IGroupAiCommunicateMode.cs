using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IGroupAiCommunicateMode
{
	protected Aki.TDConfigMgr.Action.Fb.IGroupAiCommunicateMode? FbInstance;

	protected IGroupAiCommunicateMode_SetValue? PocoInterface;

	public virtual EGroupAiCommunicateType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EGroupAiCommunicateType.AddTag;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IGroupAiCommunicateMode_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IGroupAiCommunicateMode 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IGroupAiCommunicateMode_SetValue());
	}

	public static IGroupAiCommunicateMode Create(Aki.TDConfigMgr.Action.Fb.IGroupAiCommunicateMode? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IGroupAiCommunicateMode
		{
			FbInstance = instance
		};
	}

	public static IGroupAiCommunicateMode CreateFromSetValue(IGroupAiCommunicateMode_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IGroupAiCommunicateMode
		{
			PocoInterface = value
		};
	}

	public IGroupAiCommunicateMode_SetValue ToSetValue()
	{
		return new IGroupAiCommunicateMode_SetValue
		{
			Type = Type
		};
	}
}
