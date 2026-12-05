using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ModifySceneUiSubtitle : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.ModifySceneUiSubtitle? FbInstance;

	protected ModifySceneUiSubtitle_SetValue? PocoInterface;

	public virtual ISceneUiSubtitleOperationBase Config
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Config;
			}
			return PocoInterface?.Config;
		}
		set
		{
			GetOrCreatePoco().Config = value;
		}
	}

	private ModifySceneUiSubtitle_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ModifySceneUiSubtitle 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ModifySceneUiSubtitle_SetValue());
	}

	public static ModifySceneUiSubtitle Create(Aki.TDConfigMgr.Action.Fb.ModifySceneUiSubtitle? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ModifySceneUiSubtitle
		{
			FbInstance = instance
		};
	}

	public static ModifySceneUiSubtitle CreateFromSetValue(ModifySceneUiSubtitle_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ModifySceneUiSubtitle
		{
			PocoInterface = value
		};
	}

	public ModifySceneUiSubtitle_SetValue ToSetValue()
	{
		return new ModifySceneUiSubtitle_SetValue
		{
			Config = Config
		};
	}
}
