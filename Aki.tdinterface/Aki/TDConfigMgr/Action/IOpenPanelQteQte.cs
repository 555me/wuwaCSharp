using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IOpenPanelQteQte : IOpenQteConfig
{
	protected new Aki.TDConfigMgr.Action.Fb.IOpenPanelQteQte? FbInstance;

	protected new IOpenPanelQteQte_SetValue? PocoInterface;

	public override EOpenQteType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EOpenQteType.PanelQte;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual int Id
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Id;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.Id;
		}
		set
		{
			GetOrCreatePoco().Id = value;
		}
	}

	private IOpenPanelQteQte_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IOpenPanelQteQte 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IOpenPanelQteQte_SetValue());
	}

	public static IOpenPanelQteQte Create(Aki.TDConfigMgr.Action.Fb.IOpenPanelQteQte? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IOpenPanelQteQte
		{
			FbInstance = instance
		};
	}

	public static IOpenPanelQteQte CreateFromSetValue(IOpenPanelQteQte_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IOpenPanelQteQte
		{
			PocoInterface = value
		};
	}

	public new IOpenPanelQteQte_SetValue ToSetValue()
	{
		return new IOpenPanelQteQte_SetValue
		{
			Type = Type,
			Id = Id
		};
	}
}
