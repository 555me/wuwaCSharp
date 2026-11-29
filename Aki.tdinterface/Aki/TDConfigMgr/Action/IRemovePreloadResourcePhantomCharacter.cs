using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IRemovePreloadResourcePhantomCharacter : IRemovePreloadResourceCharacterType
{
	protected new Aki.TDConfigMgr.Action.Fb.IRemovePreloadResourcePhantomCharacter? FbInstance;

	protected new IRemovePreloadResourcePhantomCharacter_SetValue? PocoInterface;

	private IDelayRemoveAfterSkillFinish _DelayReMoveCache;

	private bool _DelayReMoveInited;

	public override ERemovePreloadResourceObjectType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ERemovePreloadResourceObjectType.RemovePreloadResourceTrialCharacter;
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

	public virtual IDelayRemoveAfterSkillFinish? DelayReMove
	{
		get
		{
			if (_DelayReMoveInited)
			{
				return _DelayReMoveCache;
			}
			_DelayReMoveInited = true;
			if (FbInstance != null)
			{
				_DelayReMoveCache = IDelayRemoveAfterSkillFinish.Create(FbInstance.DelayReMove);
			}
			else
			{
				_DelayReMoveCache = PocoInterface?.DelayReMove;
			}
			return _DelayReMoveCache;
		}
		set
		{
			GetOrCreatePoco().DelayReMove = value;
			_DelayReMoveInited = false;
		}
	}

	private IRemovePreloadResourcePhantomCharacter_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IRemovePreloadResourcePhantomCharacter 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IRemovePreloadResourcePhantomCharacter_SetValue());
	}

	public static IRemovePreloadResourcePhantomCharacter Create(Aki.TDConfigMgr.Action.Fb.IRemovePreloadResourcePhantomCharacter? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IRemovePreloadResourcePhantomCharacter
		{
			FbInstance = instance
		};
	}

	public static IRemovePreloadResourcePhantomCharacter CreateFromSetValue(IRemovePreloadResourcePhantomCharacter_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IRemovePreloadResourcePhantomCharacter
		{
			PocoInterface = value
		};
	}

	public new IRemovePreloadResourcePhantomCharacter_SetValue ToSetValue()
	{
		return new IRemovePreloadResourcePhantomCharacter_SetValue
		{
			Type = Type,
			Id = Id,
			DelayReMove = DelayReMove
		};
	}
}
