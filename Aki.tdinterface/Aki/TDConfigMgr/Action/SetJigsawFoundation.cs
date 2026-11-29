using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class SetJigsawFoundation : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.SetJigsawFoundation? FbInstance;

	protected SetJigsawFoundation_SetValue? PocoInterface;

	private ISetPieceState _ConfigCache;

	private bool _ConfigInited;

	public virtual ISetPieceState Config
	{
		get
		{
			if (_ConfigInited)
			{
				return _ConfigCache;
			}
			_ConfigInited = true;
			if (FbInstance != null)
			{
				_ConfigCache = ISetPieceState.Create(FbInstance.Config);
			}
			else
			{
				_ConfigCache = PocoInterface?.Config;
			}
			return _ConfigCache;
		}
		set
		{
			GetOrCreatePoco().Config = value;
			_ConfigInited = false;
		}
	}

	private SetJigsawFoundation_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("SetJigsawFoundation 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new SetJigsawFoundation_SetValue());
	}

	public static SetJigsawFoundation Create(Aki.TDConfigMgr.Action.Fb.SetJigsawFoundation? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new SetJigsawFoundation
		{
			FbInstance = instance
		};
	}

	public static SetJigsawFoundation CreateFromSetValue(SetJigsawFoundation_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new SetJigsawFoundation
		{
			PocoInterface = value
		};
	}

	public SetJigsawFoundation_SetValue ToSetValue()
	{
		return new SetJigsawFoundation_SetValue
		{
			Config = Config
		};
	}
}
