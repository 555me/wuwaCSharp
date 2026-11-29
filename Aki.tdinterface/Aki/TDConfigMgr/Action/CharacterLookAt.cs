using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class CharacterLookAt : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.CharacterLookAt? FbInstance;

	protected CharacterLookAt_SetValue? PocoInterface;

	public virtual int CharEntityId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.CharEntityId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.CharEntityId;
		}
		set
		{
			GetOrCreatePoco().CharEntityId = value;
		}
	}

	public virtual ICharacterLookAtData Target
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Target;
			}
			return PocoInterface?.Target;
		}
		set
		{
			GetOrCreatePoco().Target = value;
		}
	}

	private CharacterLookAt_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("CharacterLookAt 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new CharacterLookAt_SetValue());
	}

	public static CharacterLookAt Create(Aki.TDConfigMgr.Action.Fb.CharacterLookAt? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new CharacterLookAt
		{
			FbInstance = instance
		};
	}

	public static CharacterLookAt CreateFromSetValue(CharacterLookAt_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new CharacterLookAt
		{
			PocoInterface = value
		};
	}

	public CharacterLookAt_SetValue ToSetValue()
	{
		return new CharacterLookAt_SetValue
		{
			CharEntityId = CharEntityId,
			Target = Target
		};
	}
}
