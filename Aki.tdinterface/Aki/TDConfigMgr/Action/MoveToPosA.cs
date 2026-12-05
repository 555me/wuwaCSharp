using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class MoveToPosA : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.MoveToPosA? FbInstance;

	protected MoveToPosA_SetValue? PocoInterface;

	private PosA _PosCache;

	private bool _PosInited;

	public virtual float Timeout
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Timeout;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.Timeout;
		}
		set
		{
			GetOrCreatePoco().Timeout = value;
		}
	}

	public virtual PosA Pos
	{
		get
		{
			if (_PosInited)
			{
				return _PosCache;
			}
			_PosInited = true;
			if (FbInstance != null)
			{
				_PosCache = PosA.Create(FbInstance.Pos);
			}
			else
			{
				_PosCache = PocoInterface?.Pos;
			}
			return _PosCache;
		}
		set
		{
			GetOrCreatePoco().Pos = value;
			_PosInited = false;
		}
	}

	private MoveToPosA_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("MoveToPosA 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new MoveToPosA_SetValue());
	}

	public static MoveToPosA Create(Aki.TDConfigMgr.Action.Fb.MoveToPosA? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new MoveToPosA
		{
			FbInstance = instance
		};
	}

	public static MoveToPosA CreateFromSetValue(MoveToPosA_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new MoveToPosA
		{
			PocoInterface = value
		};
	}

	public MoveToPosA_SetValue ToSetValue()
	{
		return new MoveToPosA_SetValue
		{
			Timeout = Timeout,
			Pos = Pos
		};
	}
}
