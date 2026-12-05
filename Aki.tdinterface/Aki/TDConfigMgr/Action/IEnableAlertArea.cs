using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IEnableAlertArea : IAlertSystemOption
{
	protected new Aki.TDConfigMgr.Action.Fb.IEnableAlertArea? FbInstance;

	protected new IEnableAlertArea_SetValue? PocoInterface;

	public override EAlertSystemOption Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EAlertSystemOption.EnableAlertArea;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public override int AreaId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.AreaId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.AreaId;
		}
		set
		{
			GetOrCreatePoco().AreaId = value;
		}
	}

	public virtual bool IsEnable
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IsEnable;
			}
			if (PocoInterface == null)
			{
				return false;
			}
			return PocoInterface.IsEnable;
		}
		set
		{
			GetOrCreatePoco().IsEnable = value;
		}
	}

	public virtual IDisableAlertAreaCondition? AutoDisableCondition
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.AutoDisableCondition;
			}
			return PocoInterface?.AutoDisableCondition;
		}
		set
		{
			GetOrCreatePoco().AutoDisableCondition = value;
		}
	}

	private IEnableAlertArea_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IEnableAlertArea 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IEnableAlertArea_SetValue());
	}

	public static IEnableAlertArea Create(Aki.TDConfigMgr.Action.Fb.IEnableAlertArea? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IEnableAlertArea
		{
			FbInstance = instance
		};
	}

	public static IEnableAlertArea CreateFromSetValue(IEnableAlertArea_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IEnableAlertArea
		{
			PocoInterface = value
		};
	}

	public new IEnableAlertArea_SetValue ToSetValue()
	{
		return new IEnableAlertArea_SetValue
		{
			Type = Type,
			AreaId = AreaId,
			IsEnable = IsEnable,
			AutoDisableCondition = AutoDisableCondition
		};
	}
}
