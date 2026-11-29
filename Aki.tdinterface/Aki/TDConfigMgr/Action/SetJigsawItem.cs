using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class SetJigsawItem : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.SetJigsawItem? FbInstance;

	protected SetJigsawItem_SetValue? PocoInterface;

	private IMoveJigsawItem _ConfigCache;

	private bool _ConfigInited;

	public virtual IMoveJigsawItem Config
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
				_ConfigCache = IMoveJigsawItem.Create(FbInstance.Config);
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

	private SetJigsawItem_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("SetJigsawItem 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new SetJigsawItem_SetValue());
	}

	public static SetJigsawItem Create(Aki.TDConfigMgr.Action.Fb.SetJigsawItem? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new SetJigsawItem
		{
			FbInstance = instance
		};
	}

	public static SetJigsawItem CreateFromSetValue(SetJigsawItem_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new SetJigsawItem
		{
			PocoInterface = value
		};
	}

	public SetJigsawItem_SetValue ToSetValue()
	{
		return new SetJigsawItem_SetValue
		{
			Config = Config
		};
	}
}
