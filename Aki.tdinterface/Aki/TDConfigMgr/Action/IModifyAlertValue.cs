using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IModifyAlertValue : IAlertSystemOption
{
	protected new Aki.TDConfigMgr.Action.Fb.IModifyAlertValue? FbInstance;

	protected new IModifyAlertValue_SetValue? PocoInterface;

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

	public virtual ISetAlertValueType? SetType
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.SetType;
			}
			return PocoInterface?.SetType;
		}
		set
		{
			GetOrCreatePoco().SetType = value;
		}
	}

	public virtual IAlertValueSpeedChangeType? ChangeSpeed
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ChangeSpeed;
			}
			return PocoInterface?.ChangeSpeed;
		}
		set
		{
			GetOrCreatePoco().ChangeSpeed = value;
		}
	}

	private IModifyAlertValue_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IModifyAlertValue 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IModifyAlertValue_SetValue());
	}

	public static IModifyAlertValue Create(Aki.TDConfigMgr.Action.Fb.IModifyAlertValue? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IModifyAlertValue
		{
			FbInstance = instance
		};
	}

	public static IModifyAlertValue CreateFromSetValue(IModifyAlertValue_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IModifyAlertValue
		{
			PocoInterface = value
		};
	}

	public new IModifyAlertValue_SetValue ToSetValue()
	{
		return new IModifyAlertValue_SetValue
		{
			Type = Type,
			AreaId = AreaId,
			SetType = SetType,
			ChangeSpeed = ChangeSpeed
		};
	}
}
