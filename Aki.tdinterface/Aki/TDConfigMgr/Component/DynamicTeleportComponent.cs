using System;
using Aki.TDConfigMgr.Action;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class DynamicTeleportComponent : IComponentBase
{
	protected new Aki.TDConfigMgr.Component.Fb.DynamicTeleportComponent? FbInstance;

	protected new DynamicTeleportComponent_SetValue? PocoInterface;

	private PosA _OffsetCache;

	private bool _OffsetInited;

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

	public virtual PosA Offset
	{
		get
		{
			if (_OffsetInited)
			{
				return _OffsetCache;
			}
			_OffsetInited = true;
			if (FbInstance != null)
			{
				_OffsetCache = PosA.Create(FbInstance.Offset);
			}
			else
			{
				_OffsetCache = PocoInterface?.Offset;
			}
			return _OffsetCache;
		}
		set
		{
			GetOrCreatePoco().Offset = value;
			_OffsetInited = false;
		}
	}

	public virtual int PhantomSkillId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.PhantomSkillId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.PhantomSkillId;
		}
		set
		{
			GetOrCreatePoco().PhantomSkillId = value;
		}
	}

	private DynamicTeleportComponent_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("DynamicTeleportComponent 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new DynamicTeleportComponent_SetValue());
	}

	public static DynamicTeleportComponent Create(Aki.TDConfigMgr.Component.Fb.DynamicTeleportComponent? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new DynamicTeleportComponent
		{
			FbInstance = instance
		};
	}

	public static DynamicTeleportComponent CreateFromSetValue(DynamicTeleportComponent_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new DynamicTeleportComponent
		{
			PocoInterface = value
		};
	}

	public new DynamicTeleportComponent_SetValue ToSetValue()
	{
		return new DynamicTeleportComponent_SetValue
		{
			Disabled = Disabled,
			EdIsLocked = EdIsLocked,
			Offset = Offset,
			PhantomSkillId = PhantomSkillId
		};
	}
}
