using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class IPhoneMessageProgressTypeBase
{
	protected Aki.TDConfigMgr.Quest.Fb.IPhoneMessageProgressTypeBase? FbInstance;

	protected IPhoneMessageProgressTypeBase_SetValue? PocoInterface;

	public virtual EPhoneMessageProgressType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EPhoneMessageProgressType.CompleteMessage;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IPhoneMessageProgressTypeBase_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IPhoneMessageProgressTypeBase 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IPhoneMessageProgressTypeBase_SetValue());
	}

	public static IPhoneMessageProgressTypeBase Create(Aki.TDConfigMgr.Quest.Fb.IPhoneMessageProgressTypeBase? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IPhoneMessageProgressTypeBase
		{
			FbInstance = instance
		};
	}

	public static IPhoneMessageProgressTypeBase CreateFromSetValue(IPhoneMessageProgressTypeBase_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IPhoneMessageProgressTypeBase
		{
			PocoInterface = value
		};
	}

	public IPhoneMessageProgressTypeBase_SetValue ToSetValue()
	{
		return new IPhoneMessageProgressTypeBase_SetValue
		{
			Type = Type
		};
	}
}
