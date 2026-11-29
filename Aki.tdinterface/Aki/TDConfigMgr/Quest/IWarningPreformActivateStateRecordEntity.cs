using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class IWarningPreformActivateStateRecordEntity : IWarningPreformType
{
	protected new Aki.TDConfigMgr.Quest.Fb.IWarningPreformActivateStateRecordEntity? FbInstance;

	protected new IWarningPreformActivateStateRecordEntity_SetValue? PocoInterface;

	public override EWarningPreformType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EWarningPreformType.FadeInScreen;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual List<int> TargetEntityIds
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TargetEntityIds;
			}
			return PocoInterface?.TargetEntityIds;
		}
		set
		{
			GetOrCreatePoco().TargetEntityIds = value;
		}
	}

	private IWarningPreformActivateStateRecordEntity_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IWarningPreformActivateStateRecordEntity 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IWarningPreformActivateStateRecordEntity_SetValue());
	}

	public static IWarningPreformActivateStateRecordEntity Create(Aki.TDConfigMgr.Quest.Fb.IWarningPreformActivateStateRecordEntity? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IWarningPreformActivateStateRecordEntity
		{
			FbInstance = instance
		};
	}

	public static IWarningPreformActivateStateRecordEntity CreateFromSetValue(IWarningPreformActivateStateRecordEntity_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IWarningPreformActivateStateRecordEntity
		{
			PocoInterface = value
		};
	}

	public new IWarningPreformActivateStateRecordEntity_SetValue ToSetValue()
	{
		return new IWarningPreformActivateStateRecordEntity_SetValue
		{
			Type = Type,
			TargetEntityIds = TargetEntityIds
		};
	}
}
