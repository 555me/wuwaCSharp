using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class IFastReturnPosBase
{
	protected Aki.TDConfigMgr.Quest.Fb.IFastReturnPosBase? FbInstance;

	protected IFastReturnPosBase_SetValue? PocoInterface;

	public virtual EFastReturnPosType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EFastReturnPosType.EntityPos;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IFastReturnPosBase_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IFastReturnPosBase 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IFastReturnPosBase_SetValue());
	}

	public static IFastReturnPosBase Create(Aki.TDConfigMgr.Quest.Fb.IFastReturnPosBase? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IFastReturnPosBase
		{
			FbInstance = instance
		};
	}

	public static IFastReturnPosBase CreateFromSetValue(IFastReturnPosBase_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IFastReturnPosBase
		{
			PocoInterface = value
		};
	}

	public IFastReturnPosBase_SetValue ToSetValue()
	{
		return new IFastReturnPosBase_SetValue
		{
			Type = Type
		};
	}
}
