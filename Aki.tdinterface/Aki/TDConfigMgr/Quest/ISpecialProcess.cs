using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class ISpecialProcess
{
	protected Aki.TDConfigMgr.Quest.Fb.ISpecialProcess? FbInstance;

	protected ISpecialProcess_SetValue? PocoInterface;

	public virtual ESpecialProcess Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ESpecialProcess.LowMemorySceneSwitch;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private ISpecialProcess_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ISpecialProcess 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ISpecialProcess_SetValue());
	}

	public static ISpecialProcess Create(Aki.TDConfigMgr.Quest.Fb.ISpecialProcess? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISpecialProcess
		{
			FbInstance = instance
		};
	}

	public static ISpecialProcess CreateFromSetValue(ISpecialProcess_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISpecialProcess
		{
			PocoInterface = value
		};
	}

	public ISpecialProcess_SetValue ToSetValue()
	{
		return new ISpecialProcess_SetValue
		{
			Type = Type
		};
	}
}
