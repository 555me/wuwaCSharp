using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IBossStateViewStyle
{
	protected Aki.TDConfigMgr.Component.Fb.IBossStateViewStyle? FbInstance;

	protected IBossStateViewStyle_SetValue? PocoInterface;

	public virtual EBossStateViewStyle Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EBossStateViewStyle.DoubleView;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IBossStateViewStyle_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IBossStateViewStyle 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IBossStateViewStyle_SetValue());
	}

	public static IBossStateViewStyle Create(Aki.TDConfigMgr.Component.Fb.IBossStateViewStyle? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IBossStateViewStyle
		{
			FbInstance = instance
		};
	}

	public static IBossStateViewStyle CreateFromSetValue(IBossStateViewStyle_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IBossStateViewStyle
		{
			PocoInterface = value
		};
	}

	public IBossStateViewStyle_SetValue ToSetValue()
	{
		return new IBossStateViewStyle_SetValue
		{
			Type = Type
		};
	}
}
