using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IHandInItemViewStyle : IDeliverItemProbeCollectibleViewStyle
{
	protected new Aki.TDConfigMgr.Action.Fb.IHandInItemViewStyle? FbInstance;

	protected new IHandInItemViewStyle_SetValue? PocoInterface;

	public override EDeliverItemProbeCollectibleViewStyle Type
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

	public virtual string TidDescText
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TidDescText;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.TidDescText;
		}
		set
		{
			GetOrCreatePoco().TidDescText = value;
		}
	}

	public virtual string? EdTidDescText
	{
		get
		{
			if (PocoInterface != null)
			{
				return PocoInterface.EdTidDescText;
			}
			return null;
		}
		set
		{
			GetOrCreatePoco().EdTidDescText = value;
		}
	}

	private IHandInItemViewStyle_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IHandInItemViewStyle 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IHandInItemViewStyle_SetValue());
	}

	public static IHandInItemViewStyle Create(Aki.TDConfigMgr.Action.Fb.IHandInItemViewStyle? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IHandInItemViewStyle
		{
			FbInstance = instance
		};
	}

	public static IHandInItemViewStyle CreateFromSetValue(IHandInItemViewStyle_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IHandInItemViewStyle
		{
			PocoInterface = value
		};
	}

	public new IHandInItemViewStyle_SetValue ToSetValue()
	{
		return new IHandInItemViewStyle_SetValue
		{
			Type = Type,
			TidDescText = TidDescText,
			EdTidDescText = EdTidDescText
		};
	}
}
