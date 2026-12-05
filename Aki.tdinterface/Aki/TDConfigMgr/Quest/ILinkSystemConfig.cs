using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class ILinkSystemConfig : IEnableSystemConfig
{
	protected new Aki.TDConfigMgr.Quest.Fb.ILinkSystemConfig? FbInstance;

	protected new ILinkSystemConfig_SetValue? PocoInterface;

	public override EEnableSystemType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EEnableSystemType.GradingSystem;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual int LinkDataId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.LinkDataId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.LinkDataId;
		}
		set
		{
			GetOrCreatePoco().LinkDataId = value;
		}
	}

	private ILinkSystemConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ILinkSystemConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ILinkSystemConfig_SetValue());
	}

	public static ILinkSystemConfig Create(Aki.TDConfigMgr.Quest.Fb.ILinkSystemConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ILinkSystemConfig
		{
			FbInstance = instance
		};
	}

	public static ILinkSystemConfig CreateFromSetValue(ILinkSystemConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ILinkSystemConfig
		{
			PocoInterface = value
		};
	}

	public new ILinkSystemConfig_SetValue ToSetValue()
	{
		return new ILinkSystemConfig_SetValue
		{
			Type = Type,
			LinkDataId = LinkDataId
		};
	}
}
