using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class AddGuestCharacter : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.AddGuestCharacter? FbInstance;

	protected AddGuestCharacter_SetValue? PocoInterface;

	private IActiveRange _ActiveRangeCache;

	private bool _ActiveRangeInited;

	public virtual int GuestCharacterId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.GuestCharacterId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.GuestCharacterId;
		}
		set
		{
			GetOrCreatePoco().GuestCharacterId = value;
		}
	}

	public virtual IActiveRange? ActiveRange
	{
		get
		{
			if (_ActiveRangeInited)
			{
				return _ActiveRangeCache;
			}
			_ActiveRangeInited = true;
			if (FbInstance != null)
			{
				_ActiveRangeCache = IActiveRange.Create(FbInstance.ActiveRange);
			}
			else
			{
				_ActiveRangeCache = PocoInterface?.ActiveRange;
			}
			return _ActiveRangeCache;
		}
		set
		{
			GetOrCreatePoco().ActiveRange = value;
			_ActiveRangeInited = false;
		}
	}

	private AddGuestCharacter_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("AddGuestCharacter 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new AddGuestCharacter_SetValue());
	}

	public static AddGuestCharacter Create(Aki.TDConfigMgr.Action.Fb.AddGuestCharacter? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new AddGuestCharacter
		{
			FbInstance = instance
		};
	}

	public static AddGuestCharacter CreateFromSetValue(AddGuestCharacter_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new AddGuestCharacter
		{
			PocoInterface = value
		};
	}

	public AddGuestCharacter_SetValue ToSetValue()
	{
		return new AddGuestCharacter_SetValue
		{
			GuestCharacterId = GuestCharacterId,
			ActiveRange = ActiveRange
		};
	}
}
