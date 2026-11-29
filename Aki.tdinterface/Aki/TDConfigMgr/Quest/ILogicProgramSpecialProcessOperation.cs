using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class ILogicProgramSpecialProcessOperation
{
	protected Aki.TDConfigMgr.Quest.Fb.ILogicProgramSpecialProcessOperation? FbInstance;

	protected ILogicProgramSpecialProcessOperation_SetValue? PocoInterface;

	public virtual ELogicProgramSpecialProcess Type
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

	private ILogicProgramSpecialProcessOperation_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ILogicProgramSpecialProcessOperation 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ILogicProgramSpecialProcessOperation_SetValue());
	}

	public static ILogicProgramSpecialProcessOperation Create(Aki.TDConfigMgr.Quest.Fb.ILogicProgramSpecialProcessOperation? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ILogicProgramSpecialProcessOperation
		{
			FbInstance = instance
		};
	}

	public static ILogicProgramSpecialProcessOperation CreateFromSetValue(ILogicProgramSpecialProcessOperation_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ILogicProgramSpecialProcessOperation
		{
			PocoInterface = value
		};
	}

	public ILogicProgramSpecialProcessOperation_SetValue ToSetValue()
	{
		return new ILogicProgramSpecialProcessOperation_SetValue
		{
			Type = Type
		};
	}
}
