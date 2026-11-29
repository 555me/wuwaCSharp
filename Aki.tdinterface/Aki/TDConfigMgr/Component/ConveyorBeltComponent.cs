using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class ConveyorBeltComponent : IComponentBase
{
	protected new Aki.TDConfigMgr.Component.Fb.ConveyorBeltComponent? FbInstance;

	protected new ConveyorBeltComponent_SetValue? PocoInterface;

	private List<IConveyorBeltState> _StateGroupsCache;

	private bool _StateGroupsInited;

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

	public virtual List<IConveyorBeltState> StateGroups
	{
		get
		{
			if (_StateGroupsInited)
			{
				return _StateGroupsCache;
			}
			_StateGroupsInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Component.Fb.IConveyorBeltState> stateGroups = FbInstance.StateGroups;
				if (stateGroups != null)
				{
					_StateGroupsCache = new List<IConveyorBeltState>(stateGroups.Count);
					for (int i = 0; i < stateGroups.Count; i++)
					{
						_StateGroupsCache.Add(IConveyorBeltState.Create(stateGroups[i]));
					}
				}
			}
			else
			{
				_StateGroupsCache = PocoInterface?.StateGroups;
			}
			return _StateGroupsCache;
		}
		set
		{
			GetOrCreatePoco().StateGroups = value;
			_StateGroupsInited = false;
		}
	}

	private ConveyorBeltComponent_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ConveyorBeltComponent 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ConveyorBeltComponent_SetValue());
	}

	public static ConveyorBeltComponent Create(Aki.TDConfigMgr.Component.Fb.ConveyorBeltComponent? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ConveyorBeltComponent
		{
			FbInstance = instance
		};
	}

	public static ConveyorBeltComponent CreateFromSetValue(ConveyorBeltComponent_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ConveyorBeltComponent
		{
			PocoInterface = value
		};
	}

	public new ConveyorBeltComponent_SetValue ToSetValue()
	{
		return new ConveyorBeltComponent_SetValue
		{
			Disabled = Disabled,
			EdIsLocked = EdIsLocked,
			StateGroups = StateGroups
		};
	}
}
