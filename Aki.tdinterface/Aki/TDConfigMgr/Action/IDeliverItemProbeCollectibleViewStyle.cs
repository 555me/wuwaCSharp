using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IDeliverItemProbeCollectibleViewStyle
{
	protected Aki.TDConfigMgr.Action.Fb.IDeliverItemProbeCollectibleViewStyle? FbInstance;

	protected IDeliverItemProbeCollectibleViewStyle_SetValue? PocoInterface;

	public virtual EDeliverItemProbeCollectibleViewStyle Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EDeliverItemProbeCollectibleViewStyle.HandInItemStyle;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IDeliverItemProbeCollectibleViewStyle_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IDeliverItemProbeCollectibleViewStyle 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IDeliverItemProbeCollectibleViewStyle_SetValue());
	}

	public static IDeliverItemProbeCollectibleViewStyle Create(Aki.TDConfigMgr.Action.Fb.IDeliverItemProbeCollectibleViewStyle? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IDeliverItemProbeCollectibleViewStyle
		{
			FbInstance = instance
		};
	}

	public static IDeliverItemProbeCollectibleViewStyle CreateFromSetValue(IDeliverItemProbeCollectibleViewStyle_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IDeliverItemProbeCollectibleViewStyle
		{
			PocoInterface = value
		};
	}

	public IDeliverItemProbeCollectibleViewStyle_SetValue ToSetValue()
	{
		return new IDeliverItemProbeCollectibleViewStyle_SetValue
		{
			Type = Type
		};
	}
}
