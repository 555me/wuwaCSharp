using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ILongPressInteractStyleCoreFix : ILongPressInteractStyleConfig
{
	protected new Aki.TDConfigMgr.Action.Fb.ILongPressInteractStyleCoreFix? FbInstance;

	protected new ILongPressInteractStyleCoreFix_SetValue? PocoInterface;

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

	private ILongPressInteractStyleCoreFix_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("已绑定FbInstance，不允许set");
		}
		return PocoInterface ?? (PocoInterface = new ILongPressInteractStyleCoreFix_SetValue());
	}

	public static ILongPressInteractStyleCoreFix Create(Aki.TDConfigMgr.Action.Fb.ILongPressInteractStyleCoreFix? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ILongPressInteractStyleCoreFix
		{
			FbInstance = instance
		};
	}

	public static ILongPressInteractStyleCoreFix CreateFromSetValue(ILongPressInteractStyleCoreFix_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ILongPressInteractStyleCoreFix
		{
			PocoInterface = value
		};
	}

	public new ILongPressInteractStyleCoreFix_SetValue ToSetValue()
	{
		return new ILongPressInteractStyleCoreFix_SetValue
		{
			Type = Type
		};
	}
}
