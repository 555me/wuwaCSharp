using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IPreloadPhantomCharacterForSkill : IPreloadCharacterType
{
	protected new Aki.TDConfigMgr.Action.Fb.IPreloadPhantomCharacterForSkill? FbInstance;

	protected new IPreloadPhantomCharacterForSkill_SetValue? PocoInterface;

	public override EPreloadObjectType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EPreloadObjectType.PreloadTrialCharacterForSkill;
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

	private IPreloadPhantomCharacterForSkill_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IPreloadPhantomCharacterForSkill 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IPreloadPhantomCharacterForSkill_SetValue());
	}

	public static IPreloadPhantomCharacterForSkill Create(Aki.TDConfigMgr.Action.Fb.IPreloadPhantomCharacterForSkill? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IPreloadPhantomCharacterForSkill
		{
			FbInstance = instance
		};
	}

	public static IPreloadPhantomCharacterForSkill CreateFromSetValue(IPreloadPhantomCharacterForSkill_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IPreloadPhantomCharacterForSkill
		{
			PocoInterface = value
		};
	}

	public new IPreloadPhantomCharacterForSkill_SetValue ToSetValue()
	{
		return new IPreloadPhantomCharacterForSkill_SetValue
		{
			Type = Type,
			Id = Id
		};
	}
}
