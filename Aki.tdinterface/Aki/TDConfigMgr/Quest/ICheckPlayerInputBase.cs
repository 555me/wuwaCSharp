using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class ICheckPlayerInputBase
{
	protected Aki.TDConfigMgr.Quest.Fb.ICheckPlayerInputBase? FbInstance;

	protected ICheckPlayerInputBase_SetValue? PocoInterface;

	public virtual ECheckPlayerInputType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ECheckPlayerInputType.PressButton;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private ICheckPlayerInputBase_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ICheckPlayerInputBase 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ICheckPlayerInputBase_SetValue());
	}

	public static ICheckPlayerInputBase Create(Aki.TDConfigMgr.Quest.Fb.ICheckPlayerInputBase? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ICheckPlayerInputBase
		{
			FbInstance = instance
		};
	}

	public static ICheckPlayerInputBase CreateFromSetValue(ICheckPlayerInputBase_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ICheckPlayerInputBase
		{
			PocoInterface = value
		};
	}

	public ICheckPlayerInputBase_SetValue ToSetValue()
	{
		return new ICheckPlayerInputBase_SetValue
		{
			Type = Type
		};
	}
}
