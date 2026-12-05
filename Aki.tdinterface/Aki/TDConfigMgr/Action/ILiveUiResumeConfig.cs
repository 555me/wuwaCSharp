using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ILiveUiResumeConfig : ILiveUiConfig
{
	protected new Aki.TDConfigMgr.Action.Fb.ILiveUiResumeConfig? FbInstance;

	protected new ILiveUiResumeConfig_SetValue? PocoInterface;

	public override ELiveUiType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ELiveUiType.Start;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private ILiveUiResumeConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ILiveUiResumeConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ILiveUiResumeConfig_SetValue());
	}

	public static ILiveUiResumeConfig Create(Aki.TDConfigMgr.Action.Fb.ILiveUiResumeConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ILiveUiResumeConfig
		{
			FbInstance = instance
		};
	}

	public static ILiveUiResumeConfig CreateFromSetValue(ILiveUiResumeConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ILiveUiResumeConfig
		{
			PocoInterface = value
		};
	}

	public new ILiveUiResumeConfig_SetValue ToSetValue()
	{
		return new ILiveUiResumeConfig_SetValue
		{
			Type = Type
		};
	}
}
