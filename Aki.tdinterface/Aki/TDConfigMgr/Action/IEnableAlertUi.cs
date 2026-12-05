using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IEnableAlertUi : IAlertSystemOption
{
	protected new Aki.TDConfigMgr.Action.Fb.IEnableAlertUi? FbInstance;

	protected new IEnableAlertUi_SetValue? PocoInterface;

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

	private IEnableAlertUi_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IEnableAlertUi 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IEnableAlertUi_SetValue());
	}

	public static IEnableAlertUi Create(Aki.TDConfigMgr.Action.Fb.IEnableAlertUi? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IEnableAlertUi
		{
			FbInstance = instance
		};
	}

	public static IEnableAlertUi CreateFromSetValue(IEnableAlertUi_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IEnableAlertUi
		{
			PocoInterface = value
		};
	}

	public new IEnableAlertUi_SetValue ToSetValue()
	{
		return new IEnableAlertUi_SetValue
		{
			Type = Type,
			AreaId = AreaId,
			IsEnable = IsEnable
		};
	}
}
