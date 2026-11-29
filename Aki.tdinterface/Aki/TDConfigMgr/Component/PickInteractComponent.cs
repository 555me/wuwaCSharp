using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class PickInteractComponent : IComponentBase
{
	protected new Aki.TDConfigMgr.Component.Fb.PickInteractComponent? FbInstance;

	protected new PickInteractComponent_SetValue? PocoInterface;

	private IChessmanPickInteraction _PickInteractTypeCache;

	private bool _PickInteractTypeInited;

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

	public virtual IChessmanPickInteraction PickInteractType
	{
		get
		{
			if (_PickInteractTypeInited)
			{
				return _PickInteractTypeCache;
			}
			_PickInteractTypeInited = true;
			if (FbInstance != null)
			{
				_PickInteractTypeCache = IChessmanPickInteraction.Create(FbInstance.PickInteractType);
			}
			else
			{
				_PickInteractTypeCache = PocoInterface?.PickInteractType;
			}
			return _PickInteractTypeCache;
		}
		set
		{
			GetOrCreatePoco().PickInteractType = value;
			_PickInteractTypeInited = false;
		}
	}

	private PickInteractComponent_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("PickInteractComponent 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new PickInteractComponent_SetValue());
	}

	public static PickInteractComponent Create(Aki.TDConfigMgr.Component.Fb.PickInteractComponent? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new PickInteractComponent
		{
			FbInstance = instance
		};
	}

	public static PickInteractComponent CreateFromSetValue(PickInteractComponent_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new PickInteractComponent
		{
			PocoInterface = value
		};
	}

	public new PickInteractComponent_SetValue ToSetValue()
	{
		return new PickInteractComponent_SetValue
		{
			Disabled = Disabled,
			EdIsLocked = EdIsLocked,
			PickInteractType = PickInteractType
		};
	}
}
