using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ServerSetPlayerPos : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.ServerSetPlayerPos? FbInstance;

	protected ServerSetPlayerPos_SetValue? PocoInterface;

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

	private ServerSetPlayerPos_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ServerSetPlayerPos 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ServerSetPlayerPos_SetValue());
	}

	public static ServerSetPlayerPos Create(Aki.TDConfigMgr.Action.Fb.ServerSetPlayerPos? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ServerSetPlayerPos
		{
			FbInstance = instance
		};
	}

	public static ServerSetPlayerPos CreateFromSetValue(ServerSetPlayerPos_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ServerSetPlayerPos
		{
			PocoInterface = value
		};
	}

	public ServerSetPlayerPos_SetValue ToSetValue()
	{
		return new ServerSetPlayerPos_SetValue
		{
			Pos = Pos
		};
	}
}
