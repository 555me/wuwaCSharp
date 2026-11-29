using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IDoubleViewBossStateViewStyle : IBossStateViewStyle
{
	protected new Aki.TDConfigMgr.Component.Fb.IDoubleViewBossStateViewStyle? FbInstance;

	protected new IDoubleViewBossStateViewStyle_SetValue? PocoInterface;

	private IMarkMainStateTextTarget _MainStateTextTargetCache;

	private bool _MainStateTextTargetInited;

	public override EBossStateViewStyle Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EBossStateViewStyle.DoubleView;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual EDoubleViewSlot Slot
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Slot;
			}
			if (PocoInterface == null)
			{
				return EDoubleViewSlot.Left;
			}
			return PocoInterface.Slot;
		}
		set
		{
			GetOrCreatePoco().Slot = value;
		}
	}

	public virtual IMarkMainStateTextTarget? MainStateTextTarget
	{
		get
		{
			if (_MainStateTextTargetInited)
			{
				return _MainStateTextTargetCache;
			}
			_MainStateTextTargetInited = true;
			if (FbInstance != null)
			{
				_MainStateTextTargetCache = IMarkMainStateTextTarget.Create(FbInstance.MainStateTextTarget);
			}
			else
			{
				_MainStateTextTargetCache = PocoInterface?.MainStateTextTarget;
			}
			return _MainStateTextTargetCache;
		}
		set
		{
			GetOrCreatePoco().MainStateTextTarget = value;
			_MainStateTextTargetInited = false;
		}
	}

	public virtual int? BindMonsterEntityId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.BindMonsterEntityId;
			}
			return PocoInterface?.BindMonsterEntityId;
		}
		set
		{
			GetOrCreatePoco().BindMonsterEntityId = value;
		}
	}

	private IDoubleViewBossStateViewStyle_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IDoubleViewBossStateViewStyle 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IDoubleViewBossStateViewStyle_SetValue());
	}

	public static IDoubleViewBossStateViewStyle Create(Aki.TDConfigMgr.Component.Fb.IDoubleViewBossStateViewStyle? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IDoubleViewBossStateViewStyle
		{
			FbInstance = instance
		};
	}

	public static IDoubleViewBossStateViewStyle CreateFromSetValue(IDoubleViewBossStateViewStyle_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IDoubleViewBossStateViewStyle
		{
			PocoInterface = value
		};
	}

	public new IDoubleViewBossStateViewStyle_SetValue ToSetValue()
	{
		return new IDoubleViewBossStateViewStyle_SetValue
		{
			Type = Type,
			Slot = Slot,
			MainStateTextTarget = MainStateTextTarget,
			BindMonsterEntityId = BindMonsterEntityId
		};
	}
}
