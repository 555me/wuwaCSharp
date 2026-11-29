using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ISetAlertUiVisible : IAlertSystemOption
{
	protected new Aki.TDConfigMgr.Action.Fb.ISetAlertUiVisible? FbInstance;

	protected new ISetAlertUiVisible_SetValue? PocoInterface;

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

	public virtual bool IsVisible
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IsVisible;
			}
			if (PocoInterface == null)
			{
				return false;
			}
			return PocoInterface.IsVisible;
		}
		set
		{
			GetOrCreatePoco().IsVisible = value;
		}
	}

	private ISetAlertUiVisible_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ISetAlertUiVisible 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ISetAlertUiVisible_SetValue());
	}

	public static ISetAlertUiVisible Create(Aki.TDConfigMgr.Action.Fb.ISetAlertUiVisible? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISetAlertUiVisible
		{
			FbInstance = instance
		};
	}

	public static ISetAlertUiVisible CreateFromSetValue(ISetAlertUiVisible_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISetAlertUiVisible
		{
			PocoInterface = value
		};
	}

	public new ISetAlertUiVisible_SetValue ToSetValue()
	{
		return new ISetAlertUiVisible_SetValue
		{
			Type = Type,
			AreaId = AreaId,
			IsVisible = IsVisible
		};
	}
}
