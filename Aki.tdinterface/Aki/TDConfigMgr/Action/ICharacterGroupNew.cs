using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ICharacterGroupNew
{
	protected Aki.TDConfigMgr.Action.Fb.ICharacterGroupNew? FbInstance;

	protected ICharacterGroupNew_SetValue? PocoInterface;

	public virtual int CharacterId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.CharacterId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.CharacterId;
		}
		set
		{
			GetOrCreatePoco().CharacterId = value;
		}
	}

	public virtual bool IsAiCharacter
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IsAiCharacter;
			}
			if (PocoInterface == null)
			{
				return false;
			}
			return PocoInterface.IsAiCharacter;
		}
		set
		{
			GetOrCreatePoco().IsAiCharacter = value;
		}
	}

	private ICharacterGroupNew_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ICharacterGroupNew 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ICharacterGroupNew_SetValue());
	}

	public static ICharacterGroupNew Create(Aki.TDConfigMgr.Action.Fb.ICharacterGroupNew? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ICharacterGroupNew
		{
			FbInstance = instance
		};
	}

	public static ICharacterGroupNew CreateFromSetValue(ICharacterGroupNew_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ICharacterGroupNew
		{
			PocoInterface = value
		};
	}

	public ICharacterGroupNew_SetValue ToSetValue()
	{
		return new ICharacterGroupNew_SetValue
		{
			CharacterId = CharacterId,
			IsAiCharacter = IsAiCharacter
		};
	}
}
