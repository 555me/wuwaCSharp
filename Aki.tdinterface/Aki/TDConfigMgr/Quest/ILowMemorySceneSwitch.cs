using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class ILowMemorySceneSwitch : ISpecialProcess
{
	protected new Aki.TDConfigMgr.Quest.Fb.ILowMemorySceneSwitch? FbInstance;

	protected new ILowMemorySceneSwitch_SetValue? PocoInterface;

	public override ESpecialProcess Type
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

	public virtual List<IOperation> Operations
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Operations;
			}
			return PocoInterface?.Operations;
		}
		set
		{
			GetOrCreatePoco().Operations = value;
		}
	}

	private ILowMemorySceneSwitch_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ILowMemorySceneSwitch 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ILowMemorySceneSwitch_SetValue());
	}

	public static ILowMemorySceneSwitch Create(Aki.TDConfigMgr.Quest.Fb.ILowMemorySceneSwitch? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ILowMemorySceneSwitch
		{
			FbInstance = instance
		};
	}

	public static ILowMemorySceneSwitch CreateFromSetValue(ILowMemorySceneSwitch_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ILowMemorySceneSwitch
		{
			PocoInterface = value
		};
	}

	public new ILowMemorySceneSwitch_SetValue ToSetValue()
	{
		return new ILowMemorySceneSwitch_SetValue
		{
			Type = Type,
			Operations = Operations
		};
	}
}
