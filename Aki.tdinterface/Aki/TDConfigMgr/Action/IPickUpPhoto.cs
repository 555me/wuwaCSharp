using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IPickUpPhoto : ILeisureInteractType
{
	protected new Aki.TDConfigMgr.Action.Fb.IPickUpPhoto? FbInstance;

	protected new IPickUpPhoto_SetValue? PocoInterface;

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

	public virtual int PhotoEntityId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.PhotoEntityId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.PhotoEntityId;
		}
		set
		{
			GetOrCreatePoco().PhotoEntityId = value;
		}
	}

	private IPickUpPhoto_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("已绑定FbInstance，不允许set");
		}
		return PocoInterface ?? (PocoInterface = new IPickUpPhoto_SetValue());
	}

	public static IPickUpPhoto Create(Aki.TDConfigMgr.Action.Fb.IPickUpPhoto? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IPickUpPhoto
		{
			FbInstance = instance
		};
	}

	public static IPickUpPhoto CreateFromSetValue(IPickUpPhoto_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IPickUpPhoto
		{
			PocoInterface = value
		};
	}

	public new IPickUpPhoto_SetValue ToSetValue()
	{
		return new IPickUpPhoto_SetValue
		{
			Type = Type,
			PhotoEntityId = PhotoEntityId
		};
	}
}
