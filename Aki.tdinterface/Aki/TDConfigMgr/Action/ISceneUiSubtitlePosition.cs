using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ISceneUiSubtitlePosition : ISceneUiSubtitlePositionBase
{
	protected new Aki.TDConfigMgr.Action.Fb.ISceneUiSubtitlePosition? FbInstance;

	protected new ISceneUiSubtitlePosition_SetValue? PocoInterface;

	private PosAndRot _PosCache;

	private bool _PosInited;

	public override ESceneUiSubtitlePositionType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ESceneUiSubtitlePositionType.Position;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual PosAndRot Pos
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
				_PosCache = PosAndRot.Create(FbInstance.Pos);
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

	private ISceneUiSubtitlePosition_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ISceneUiSubtitlePosition 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ISceneUiSubtitlePosition_SetValue());
	}

	public static ISceneUiSubtitlePosition Create(Aki.TDConfigMgr.Action.Fb.ISceneUiSubtitlePosition? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISceneUiSubtitlePosition
		{
			FbInstance = instance
		};
	}

	public static ISceneUiSubtitlePosition CreateFromSetValue(ISceneUiSubtitlePosition_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISceneUiSubtitlePosition
		{
			PocoInterface = value
		};
	}

	public new ISceneUiSubtitlePosition_SetValue ToSetValue()
	{
		return new ISceneUiSubtitlePosition_SetValue
		{
			Type = Type,
			Pos = Pos
		};
	}
}
