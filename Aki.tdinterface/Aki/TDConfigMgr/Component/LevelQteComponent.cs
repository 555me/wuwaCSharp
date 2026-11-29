using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class LevelQteComponent : IComponentBase
{
	protected new Aki.TDConfigMgr.Component.Fb.LevelQteComponent? FbInstance;

	protected new LevelQteComponent_SetValue? PocoInterface;

	private ISingleBtnQte _QteConfigCache;

	private bool _QteConfigInited;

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

	public virtual ISingleBtnQte QteConfig
	{
		get
		{
			if (_QteConfigInited)
			{
				return _QteConfigCache;
			}
			_QteConfigInited = true;
			if (FbInstance != null)
			{
				_QteConfigCache = ISingleBtnQte.Create(FbInstance.QteConfig);
			}
			else
			{
				_QteConfigCache = PocoInterface?.QteConfig;
			}
			return _QteConfigCache;
		}
		set
		{
			GetOrCreatePoco().QteConfig = value;
			_QteConfigInited = false;
		}
	}

	private LevelQteComponent_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("LevelQteComponent 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new LevelQteComponent_SetValue());
	}

	public static LevelQteComponent Create(Aki.TDConfigMgr.Component.Fb.LevelQteComponent? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new LevelQteComponent
		{
			FbInstance = instance
		};
	}

	public static LevelQteComponent CreateFromSetValue(LevelQteComponent_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new LevelQteComponent
		{
			PocoInterface = value
		};
	}

	public new LevelQteComponent_SetValue ToSetValue()
	{
		return new LevelQteComponent_SetValue
		{
			Disabled = Disabled,
			EdIsLocked = EdIsLocked,
			QteConfig = QteConfig
		};
	}
}
