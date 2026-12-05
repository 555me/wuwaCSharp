using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ISceneUiSubtitleLanguageOverride
{
	protected Aki.TDConfigMgr.Action.Fb.ISceneUiSubtitleLanguageOverride? FbInstance;

	protected ISceneUiSubtitleLanguageOverride_SetValue? PocoInterface;

	public virtual string Language
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Language;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.Language;
		}
		set
		{
			GetOrCreatePoco().Language = value;
		}
	}

	public virtual ISceneUiSubtitlePositionBase? Position
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Position;
			}
			return PocoInterface?.Position;
		}
		set
		{
			GetOrCreatePoco().Position = value;
		}
	}

	public virtual float? Scale
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Scale;
			}
			return PocoInterface?.Scale;
		}
		set
		{
			GetOrCreatePoco().Scale = value;
		}
	}

	private ISceneUiSubtitleLanguageOverride_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ISceneUiSubtitleLanguageOverride 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ISceneUiSubtitleLanguageOverride_SetValue());
	}

	public static ISceneUiSubtitleLanguageOverride Create(Aki.TDConfigMgr.Action.Fb.ISceneUiSubtitleLanguageOverride? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISceneUiSubtitleLanguageOverride
		{
			FbInstance = instance
		};
	}

	public static ISceneUiSubtitleLanguageOverride CreateFromSetValue(ISceneUiSubtitleLanguageOverride_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISceneUiSubtitleLanguageOverride
		{
			PocoInterface = value
		};
	}

	public ISceneUiSubtitleLanguageOverride_SetValue ToSetValue()
	{
		return new ISceneUiSubtitleLanguageOverride_SetValue
		{
			Language = Language,
			Position = Position,
			Scale = Scale
		};
	}
}
