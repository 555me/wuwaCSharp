using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IFixedPos : ITeleportConfig
{
	protected new Aki.TDConfigMgr.Action.Fb.IFixedPos? FbInstance;

	protected new IFixedPos_SetValue? PocoInterface;

	private PosA _TargetPosCache;

	private bool _TargetPosInited;

	public override ETeleportType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ETeleportType.FixedPos;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual PosA TargetPos
	{
		get
		{
			if (_TargetPosInited)
			{
				return _TargetPosCache;
			}
			_TargetPosInited = true;
			if (FbInstance != null)
			{
				_TargetPosCache = PosA.Create(FbInstance.TargetPos);
			}
			else
			{
				_TargetPosCache = PocoInterface?.TargetPos;
			}
			return _TargetPosCache;
		}
		set
		{
			GetOrCreatePoco().TargetPos = value;
			_TargetPosInited = false;
		}
	}

	private IFixedPos_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IFixedPos 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IFixedPos_SetValue());
	}

	public static IFixedPos Create(Aki.TDConfigMgr.Action.Fb.IFixedPos? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IFixedPos
		{
			FbInstance = instance
		};
	}

	public static IFixedPos CreateFromSetValue(IFixedPos_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IFixedPos
		{
			PocoInterface = value
		};
	}

	public new IFixedPos_SetValue ToSetValue()
	{
		return new IFixedPos_SetValue
		{
			Type = Type,
			TargetPos = TargetPos
		};
	}
}
