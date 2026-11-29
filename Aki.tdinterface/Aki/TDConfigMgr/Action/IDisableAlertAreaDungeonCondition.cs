using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IDisableAlertAreaDungeonCondition : IDisableAlertAreaCondition
{
	protected new Aki.TDConfigMgr.Action.Fb.IDisableAlertAreaDungeonCondition? FbInstance;

	protected new IDisableAlertAreaDungeonCondition_SetValue? PocoInterface;

	public override EDisableAlertAreaCondition Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EDisableAlertAreaCondition.DungeonCondition;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual int RelatedDungeonId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.RelatedDungeonId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.RelatedDungeonId;
		}
		set
		{
			GetOrCreatePoco().RelatedDungeonId = value;
		}
	}

	private IDisableAlertAreaDungeonCondition_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IDisableAlertAreaDungeonCondition 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IDisableAlertAreaDungeonCondition_SetValue());
	}

	public static IDisableAlertAreaDungeonCondition Create(Aki.TDConfigMgr.Action.Fb.IDisableAlertAreaDungeonCondition? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IDisableAlertAreaDungeonCondition
		{
			FbInstance = instance
		};
	}

	public static IDisableAlertAreaDungeonCondition CreateFromSetValue(IDisableAlertAreaDungeonCondition_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IDisableAlertAreaDungeonCondition
		{
			PocoInterface = value
		};
	}

	public new IDisableAlertAreaDungeonCondition_SetValue ToSetValue()
	{
		return new IDisableAlertAreaDungeonCondition_SetValue
		{
			Type = Type,
			RelatedDungeonId = RelatedDungeonId
		};
	}
}
