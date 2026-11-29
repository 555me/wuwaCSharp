using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IFoxPickUp : ILeisureInteractType
{
	protected new Aki.TDConfigMgr.Action.Fb.IFoxPickUp? FbInstance;

	protected new IFoxPickUp_SetValue? PocoInterface;

	public override ELeisureInteract Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ELeisureInteract.CustomSkill;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual int DataTableIndex
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.DataTableIndex;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.DataTableIndex;
		}
		set
		{
			GetOrCreatePoco().DataTableIndex = value;
		}
	}

	public virtual bool? MouthOpen
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.MouthOpen;
			}
			return PocoInterface?.MouthOpen;
		}
		set
		{
			GetOrCreatePoco().MouthOpen = value;
		}
	}

	private IFoxPickUp_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IFoxPickUp 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IFoxPickUp_SetValue());
	}

	public static IFoxPickUp Create(Aki.TDConfigMgr.Action.Fb.IFoxPickUp? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IFoxPickUp
		{
			FbInstance = instance
		};
	}

	public static IFoxPickUp CreateFromSetValue(IFoxPickUp_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IFoxPickUp
		{
			PocoInterface = value
		};
	}

	public new IFoxPickUp_SetValue ToSetValue()
	{
		return new IFoxPickUp_SetValue
		{
			Type = Type,
			DataTableIndex = DataTableIndex,
			MouthOpen = MouthOpen
		};
	}
}
