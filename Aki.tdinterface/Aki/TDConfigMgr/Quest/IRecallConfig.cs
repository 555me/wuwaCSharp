using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class IRecallConfig
{
	protected Aki.TDConfigMgr.Quest.Fb.IRecallConfig? FbInstance;

	protected IRecallConfig_SetValue? PocoInterface;

	public virtual int RecallId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.RecallId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.RecallId;
		}
		set
		{
			GetOrCreatePoco().RecallId = value;
		}
	}

	private IRecallConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("已绑定FbInstance，不允许set");
		}
		return PocoInterface ?? (PocoInterface = new IRecallConfig_SetValue());
	}

	public static IRecallConfig Create(Aki.TDConfigMgr.Quest.Fb.IRecallConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IRecallConfig
		{
			FbInstance = instance
		};
	}

	public static IRecallConfig CreateFromSetValue(IRecallConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IRecallConfig
		{
			PocoInterface = value
		};
	}

	public IRecallConfig_SetValue ToSetValue()
	{
		return new IRecallConfig_SetValue
		{
			RecallId = RecallId
		};
	}
}
