using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ISpawnSceneUiSubtitle : ISceneUiSubtitleOperationBase
{
	protected new Aki.TDConfigMgr.Action.Fb.ISpawnSceneUiSubtitle? FbInstance;

	protected new ISpawnSceneUiSubtitle_SetValue? PocoInterface;

	public override ESceneUiSubtitleOperationType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ESceneUiSubtitleOperationType.Spawn;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual string Mark
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Mark;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.Mark;
		}
		set
		{
			GetOrCreatePoco().Mark = value;
		}
	}

	public virtual ISceneUiSubtitleStyleBase Style
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Style;
			}
			return PocoInterface?.Style;
		}
		set
		{
			GetOrCreatePoco().Style = value;
		}
	}

	public virtual ISceneUiSubtitleTextBase Text
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Text;
			}
			return PocoInterface?.Text;
		}
		set
		{
			GetOrCreatePoco().Text = value;
		}
	}

	public virtual bool? RemoveAfterPlay
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.RemoveAfterPlay;
			}
			return PocoInterface?.RemoveAfterPlay;
		}
		set
		{
			GetOrCreatePoco().RemoveAfterPlay = value;
		}
	}

	private ISpawnSceneUiSubtitle_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ISpawnSceneUiSubtitle 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ISpawnSceneUiSubtitle_SetValue());
	}

	public static ISpawnSceneUiSubtitle Create(Aki.TDConfigMgr.Action.Fb.ISpawnSceneUiSubtitle? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISpawnSceneUiSubtitle
		{
			FbInstance = instance
		};
	}

	public static ISpawnSceneUiSubtitle CreateFromSetValue(ISpawnSceneUiSubtitle_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISpawnSceneUiSubtitle
		{
			PocoInterface = value
		};
	}

	public new ISpawnSceneUiSubtitle_SetValue ToSetValue()
	{
		return new ISpawnSceneUiSubtitle_SetValue
		{
			Type = Type,
			Mark = Mark,
			Style = Style,
			Text = Text,
			RemoveAfterPlay = RemoveAfterPlay
		};
	}
}
