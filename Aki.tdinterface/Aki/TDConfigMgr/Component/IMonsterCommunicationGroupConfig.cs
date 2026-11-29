using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IMonsterCommunicationGroupConfig
{
	protected Aki.TDConfigMgr.Component.Fb.IMonsterCommunicationGroupConfig? FbInstance;

	protected IMonsterCommunicationGroupConfig_SetValue? PocoInterface;

	public virtual int GroupId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.GroupId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.GroupId;
		}
		set
		{
			GetOrCreatePoco().GroupId = value;
		}
	}

	private IMonsterCommunicationGroupConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IMonsterCommunicationGroupConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IMonsterCommunicationGroupConfig_SetValue());
	}

	public static IMonsterCommunicationGroupConfig Create(Aki.TDConfigMgr.Component.Fb.IMonsterCommunicationGroupConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IMonsterCommunicationGroupConfig
		{
			FbInstance = instance
		};
	}

	public static IMonsterCommunicationGroupConfig CreateFromSetValue(IMonsterCommunicationGroupConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IMonsterCommunicationGroupConfig
		{
			PocoInterface = value
		};
	}

	public IMonsterCommunicationGroupConfig_SetValue ToSetValue()
	{
		return new IMonsterCommunicationGroupConfig_SetValue
		{
			GroupId = GroupId
		};
	}
}
