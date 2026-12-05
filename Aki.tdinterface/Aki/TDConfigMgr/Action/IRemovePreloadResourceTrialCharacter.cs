using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IRemovePreloadResourceTrialCharacter : IRemovePreloadResourceCharacterType
{
	protected new Aki.TDConfigMgr.Action.Fb.IRemovePreloadResourceTrialCharacter? FbInstance;

	protected new IRemovePreloadResourceTrialCharacter_SetValue? PocoInterface;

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

	public virtual List<int> CharacterGroup
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.CharacterGroup;
			}
			return PocoInterface?.CharacterGroup;
		}
		set
		{
			GetOrCreatePoco().CharacterGroup = value;
		}
	}

	private IRemovePreloadResourceTrialCharacter_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IRemovePreloadResourceTrialCharacter 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IRemovePreloadResourceTrialCharacter_SetValue());
	}

	public static IRemovePreloadResourceTrialCharacter Create(Aki.TDConfigMgr.Action.Fb.IRemovePreloadResourceTrialCharacter? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IRemovePreloadResourceTrialCharacter
		{
			FbInstance = instance
		};
	}

	public static IRemovePreloadResourceTrialCharacter CreateFromSetValue(IRemovePreloadResourceTrialCharacter_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IRemovePreloadResourceTrialCharacter
		{
			PocoInterface = value
		};
	}

	public new IRemovePreloadResourceTrialCharacter_SetValue ToSetValue()
	{
		return new IRemovePreloadResourceTrialCharacter_SetValue
		{
			Type = Type,
			CharacterGroup = CharacterGroup
		};
	}
}
