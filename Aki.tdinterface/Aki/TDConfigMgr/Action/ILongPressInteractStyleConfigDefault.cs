using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ILongPressInteractStyleConfigDefault : ILongPressInteractStyleConfig
{
	protected new Aki.TDConfigMgr.Action.Fb.ILongPressInteractStyleConfigDefault? FbInstance;

	protected new ILongPressInteractStyleConfigDefault_SetValue? PocoInterface;

	public override ELongPressInteractStyle Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ELongPressInteractStyle.Default;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private ILongPressInteractStyleConfigDefault_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ILongPressInteractStyleConfigDefault 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ILongPressInteractStyleConfigDefault_SetValue());
	}

	public static ILongPressInteractStyleConfigDefault Create(Aki.TDConfigMgr.Action.Fb.ILongPressInteractStyleConfigDefault? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ILongPressInteractStyleConfigDefault
		{
			FbInstance = instance
		};
	}

	public static ILongPressInteractStyleConfigDefault CreateFromSetValue(ILongPressInteractStyleConfigDefault_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ILongPressInteractStyleConfigDefault
		{
			PocoInterface = value
		};
	}

	public new ILongPressInteractStyleConfigDefault_SetValue ToSetValue()
	{
		return new ILongPressInteractStyleConfigDefault_SetValue
		{
			Type = Type
		};
	}
}
