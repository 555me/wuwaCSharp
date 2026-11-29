using System;
using Aki.TDConfigMgr.Action;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IActivateSpecifiedPieceConfig
{
	protected Aki.TDConfigMgr.Component.Fb.IActivateSpecifiedPieceConfig? FbInstance;

	protected IActivateSpecifiedPieceConfig_SetValue? PocoInterface;

	private IJigsawConfig _JigsawCache;

	private bool _JigsawInited;

	public virtual IJigsawConfig Jigsaw
	{
		get
		{
			if (_JigsawInited)
			{
				return _JigsawCache;
			}
			_JigsawInited = true;
			if (FbInstance != null)
			{
				_JigsawCache = IJigsawConfig.Create(FbInstance.Jigsaw);
			}
			else
			{
				_JigsawCache = PocoInterface?.Jigsaw;
			}
			return _JigsawCache;
		}
		set
		{
			GetOrCreatePoco().Jigsaw = value;
			_JigsawInited = false;
		}
	}

	public virtual string SelfState
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.SelfState;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.SelfState;
		}
		set
		{
			GetOrCreatePoco().SelfState = value;
		}
	}

	private IActivateSpecifiedPieceConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IActivateSpecifiedPieceConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IActivateSpecifiedPieceConfig_SetValue());
	}

	public static IActivateSpecifiedPieceConfig Create(Aki.TDConfigMgr.Component.Fb.IActivateSpecifiedPieceConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IActivateSpecifiedPieceConfig
		{
			FbInstance = instance
		};
	}

	public static IActivateSpecifiedPieceConfig CreateFromSetValue(IActivateSpecifiedPieceConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IActivateSpecifiedPieceConfig
		{
			PocoInterface = value
		};
	}

	public IActivateSpecifiedPieceConfig_SetValue ToSetValue()
	{
		return new IActivateSpecifiedPieceConfig_SetValue
		{
			Jigsaw = Jigsaw,
			SelfState = SelfState
		};
	}
}
