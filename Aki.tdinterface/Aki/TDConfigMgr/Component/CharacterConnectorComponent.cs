using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class CharacterConnectorComponent : IComponentBase
{
	protected new Aki.TDConfigMgr.Component.Fb.CharacterConnectorComponent? FbInstance;

	protected new CharacterConnectorComponent_SetValue? PocoInterface;

	private ICharacterConnectorRange _LogicTypeCache;

	private bool _LogicTypeInited;

	public override bool? Disabled
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Disabled;
			}
			return PocoInterface?.Disabled;
		}
		set
		{
			GetOrCreatePoco().Disabled = value;
		}
	}

	public override bool? EdIsLocked
	{
		get
		{
			if (PocoInterface != null)
			{
				return PocoInterface.EdIsLocked;
			}
			return null;
		}
		set
		{
			GetOrCreatePoco().EdIsLocked = value;
		}
	}

	public virtual ICharacterConnectorRange LogicType
	{
		get
		{
			if (_LogicTypeInited)
			{
				return _LogicTypeCache;
			}
			_LogicTypeInited = true;
			if (FbInstance != null)
			{
				_LogicTypeCache = ICharacterConnectorRange.Create(FbInstance.LogicType);
			}
			else
			{
				_LogicTypeCache = PocoInterface?.LogicType;
			}
			return _LogicTypeCache;
		}
		set
		{
			GetOrCreatePoco().LogicType = value;
			_LogicTypeInited = false;
		}
	}

	private CharacterConnectorComponent_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("CharacterConnectorComponent 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new CharacterConnectorComponent_SetValue());
	}

	public static CharacterConnectorComponent Create(Aki.TDConfigMgr.Component.Fb.CharacterConnectorComponent? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new CharacterConnectorComponent
		{
			FbInstance = instance
		};
	}

	public static CharacterConnectorComponent CreateFromSetValue(CharacterConnectorComponent_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new CharacterConnectorComponent
		{
			PocoInterface = value
		};
	}

	public new CharacterConnectorComponent_SetValue ToSetValue()
	{
		return new CharacterConnectorComponent_SetValue
		{
			Disabled = Disabled,
			EdIsLocked = EdIsLocked,
			LogicType = LogicType
		};
	}
}
