using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class DarkTideCreateDropBox : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.DarkTideCreateDropBox? FbInstance;

	protected DarkTideCreateDropBox_SetValue? PocoInterface;

	private IAwakeWithTransformVar _PositionCache;

	private bool _PositionInited;

	public virtual IAwakeWithTransformVar Position
	{
		get
		{
			if (_PositionInited)
			{
				return _PositionCache;
			}
			_PositionInited = true;
			if (FbInstance != null)
			{
				_PositionCache = IAwakeWithTransformVar.Create(FbInstance.Position);
			}
			else
			{
				_PositionCache = PocoInterface?.Position;
			}
			return _PositionCache;
		}
		set
		{
			GetOrCreatePoco().Position = value;
			_PositionInited = false;
		}
	}

	public virtual int BoxId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.BoxId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.BoxId;
		}
		set
		{
			GetOrCreatePoco().BoxId = value;
		}
	}

	private DarkTideCreateDropBox_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("DarkTideCreateDropBox 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new DarkTideCreateDropBox_SetValue());
	}

	public static DarkTideCreateDropBox Create(Aki.TDConfigMgr.Action.Fb.DarkTideCreateDropBox? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new DarkTideCreateDropBox
		{
			FbInstance = instance
		};
	}

	public static DarkTideCreateDropBox CreateFromSetValue(DarkTideCreateDropBox_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new DarkTideCreateDropBox
		{
			PocoInterface = value
		};
	}

	public DarkTideCreateDropBox_SetValue ToSetValue()
	{
		return new DarkTideCreateDropBox_SetValue
		{
			Position = Position,
			BoxId = BoxId
		};
	}
}
