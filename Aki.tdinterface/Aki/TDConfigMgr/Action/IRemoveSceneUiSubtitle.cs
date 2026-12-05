using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IRemoveSceneUiSubtitle : ISceneUiSubtitleOperationBase
{
	protected new Aki.TDConfigMgr.Action.Fb.IRemoveSceneUiSubtitle? FbInstance;

	protected new IRemoveSceneUiSubtitle_SetValue? PocoInterface;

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

	private IRemoveSceneUiSubtitle_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IRemoveSceneUiSubtitle 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IRemoveSceneUiSubtitle_SetValue());
	}

	public static IRemoveSceneUiSubtitle Create(Aki.TDConfigMgr.Action.Fb.IRemoveSceneUiSubtitle? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IRemoveSceneUiSubtitle
		{
			FbInstance = instance
		};
	}

	public static IRemoveSceneUiSubtitle CreateFromSetValue(IRemoveSceneUiSubtitle_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IRemoveSceneUiSubtitle
		{
			PocoInterface = value
		};
	}

	public new IRemoveSceneUiSubtitle_SetValue ToSetValue()
	{
		return new IRemoveSceneUiSubtitle_SetValue
		{
			Type = Type,
			Mark = Mark
		};
	}
}
