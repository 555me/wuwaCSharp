using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class PreloadAction : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.PreloadAction? FbInstance;

	protected PreloadAction_SetValue? PocoInterface;

	public virtual IPreloadCharacterType PreloadObjectType
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.PreloadObjectType;
			}
			return PocoInterface?.PreloadObjectType;
		}
		set
		{
			GetOrCreatePoco().PreloadObjectType = value;
		}
	}

	private PreloadAction_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("PreloadAction 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new PreloadAction_SetValue());
	}

	public static PreloadAction Create(Aki.TDConfigMgr.Action.Fb.PreloadAction? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new PreloadAction
		{
			FbInstance = instance
		};
	}

	public static PreloadAction CreateFromSetValue(PreloadAction_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new PreloadAction
		{
			PocoInterface = value
		};
	}

	public PreloadAction_SetValue ToSetValue()
	{
		return new PreloadAction_SetValue
		{
			PreloadObjectType = PreloadObjectType
		};
	}
}
