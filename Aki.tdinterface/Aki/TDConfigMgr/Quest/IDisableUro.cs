using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class IDisableUro : ILogicProgramSpecialProcessOperation
{
	protected new Aki.TDConfigMgr.Quest.Fb.IDisableUro? FbInstance;

	protected new IDisableUro_SetValue? PocoInterface;

	public override ELogicProgramSpecialProcess Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ELogicProgramSpecialProcess.DisableURO;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual List<int> EntityIds
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.EntityIds;
			}
			return PocoInterface?.EntityIds;
		}
		set
		{
			GetOrCreatePoco().EntityIds = value;
		}
	}

	private IDisableUro_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IDisableUro 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IDisableUro_SetValue());
	}

	public static IDisableUro Create(Aki.TDConfigMgr.Quest.Fb.IDisableUro? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IDisableUro
		{
			FbInstance = instance
		};
	}

	public static IDisableUro CreateFromSetValue(IDisableUro_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IDisableUro
		{
			PocoInterface = value
		};
	}

	public new IDisableUro_SetValue ToSetValue()
	{
		return new IDisableUro_SetValue
		{
			Type = Type,
			EntityIds = EntityIds
		};
	}
}
