using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class SetPosA : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.SetPosA? FbInstance;

	protected SetPosA_SetValue? PocoInterface;

	private PosA _PosCache;

	private bool _PosInited;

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

	private SetPosA_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("SetPosA 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new SetPosA_SetValue());
	}

	public static SetPosA Create(Aki.TDConfigMgr.Action.Fb.SetPosA? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new SetPosA
		{
			FbInstance = instance
		};
	}

	public static SetPosA CreateFromSetValue(SetPosA_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new SetPosA
		{
			PocoInterface = value
		};
	}

	public SetPosA_SetValue ToSetValue()
	{
		return new SetPosA_SetValue
		{
			Pos = Pos
		};
	}
}
