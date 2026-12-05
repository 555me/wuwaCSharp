using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class ICommonEventEntityStateChange : IEventTypeConfig
{
	protected new Aki.TDConfigMgr.Quest.Fb.ICommonEventEntityStateChange? FbInstance;

	protected new ICommonEventEntityStateChange_SetValue? PocoInterface;

	public override ECommonEventType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ECommonEventType.VarValueChange;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual int EntityId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.EntityId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.EntityId;
		}
		set
		{
			GetOrCreatePoco().EntityId = value;
		}
	}

	private ICommonEventEntityStateChange_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ICommonEventEntityStateChange 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ICommonEventEntityStateChange_SetValue());
	}

	public static ICommonEventEntityStateChange Create(Aki.TDConfigMgr.Quest.Fb.ICommonEventEntityStateChange? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ICommonEventEntityStateChange
		{
			FbInstance = instance
		};
	}

	public static ICommonEventEntityStateChange CreateFromSetValue(ICommonEventEntityStateChange_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ICommonEventEntityStateChange
		{
			PocoInterface = value
		};
	}

	public new ICommonEventEntityStateChange_SetValue ToSetValue()
	{
		return new ICommonEventEntityStateChange_SetValue
		{
			Type = Type,
			EntityId = EntityId
		};
	}
}
