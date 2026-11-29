using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ILongPressInteractStyleConfig
{
	protected Aki.TDConfigMgr.Action.Fb.ILongPressInteractStyleConfig? FbInstance;

	protected ILongPressInteractStyleConfig_SetValue? PocoInterface;

	public virtual ELongPressInteractStyle Type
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

	private ILongPressInteractStyleConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ILongPressInteractStyleConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ILongPressInteractStyleConfig_SetValue());
	}

	public static ILongPressInteractStyleConfig Create(Aki.TDConfigMgr.Action.Fb.ILongPressInteractStyleConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ILongPressInteractStyleConfig
		{
			FbInstance = instance
		};
	}

	public static ILongPressInteractStyleConfig CreateFromSetValue(ILongPressInteractStyleConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ILongPressInteractStyleConfig
		{
			PocoInterface = value
		};
	}

	public ILongPressInteractStyleConfig_SetValue ToSetValue()
	{
		return new ILongPressInteractStyleConfig_SetValue
		{
			Type = Type
		};
	}
}
