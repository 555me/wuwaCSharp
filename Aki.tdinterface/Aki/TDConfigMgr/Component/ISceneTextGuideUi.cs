using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class ISceneTextGuideUi : ISceneTextTypeBase
{
	protected new Aki.TDConfigMgr.Component.Fb.ISceneTextGuideUi? FbInstance;

	protected new ISceneTextGuideUi_SetValue? PocoInterface;

	private ISceneTextGuideUiScaleConfig _ScaleConfigCache;

	private bool _ScaleConfigInited;

	private ISceneTextGuideUiContent _ContentCache;

	private bool _ContentInited;

	public override ESceneTextType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ESceneTextType.SubtitleWithVoice;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual ISceneTextGuideUiScaleConfig ScaleConfig
	{
		get
		{
			if (_ScaleConfigInited)
			{
				return _ScaleConfigCache;
			}
			_ScaleConfigInited = true;
			if (FbInstance != null)
			{
				_ScaleConfigCache = ISceneTextGuideUiScaleConfig.Create(FbInstance.ScaleConfig);
			}
			else
			{
				_ScaleConfigCache = PocoInterface?.ScaleConfig;
			}
			return _ScaleConfigCache;
		}
		set
		{
			GetOrCreatePoco().ScaleConfig = value;
			_ScaleConfigInited = false;
		}
	}

	public virtual ISceneTextGuideUiContent Content
	{
		get
		{
			if (_ContentInited)
			{
				return _ContentCache;
			}
			_ContentInited = true;
			if (FbInstance != null)
			{
				_ContentCache = ISceneTextGuideUiContent.Create(FbInstance.Content);
			}
			else
			{
				_ContentCache = PocoInterface?.Content;
			}
			return _ContentCache;
		}
		set
		{
			GetOrCreatePoco().Content = value;
			_ContentInited = false;
		}
	}

	public virtual int? EdGuideId
	{
		get
		{
			if (PocoInterface != null)
			{
				return PocoInterface.EdGuideId;
			}
			return null;
		}
		set
		{
			GetOrCreatePoco().EdGuideId = value;
		}
	}

	private ISceneTextGuideUi_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("已绑定FbInstance，不允许set");
		}
		return PocoInterface ?? (PocoInterface = new ISceneTextGuideUi_SetValue());
	}

	public static ISceneTextGuideUi Create(Aki.TDConfigMgr.Component.Fb.ISceneTextGuideUi? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISceneTextGuideUi
		{
			FbInstance = instance
		};
	}

	public static ISceneTextGuideUi CreateFromSetValue(ISceneTextGuideUi_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISceneTextGuideUi
		{
			PocoInterface = value
		};
	}

	public new ISceneTextGuideUi_SetValue ToSetValue()
	{
		return new ISceneTextGuideUi_SetValue
		{
			Type = Type,
			ScaleConfig = ScaleConfig,
			Content = Content,
			EdGuideId = EdGuideId
		};
	}
}
