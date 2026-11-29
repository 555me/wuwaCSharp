using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ISceneUiSubtitleTextKey : ISceneUiSubtitleTextBase
{
	protected new Aki.TDConfigMgr.Action.Fb.ISceneUiSubtitleTextKey? FbInstance;

	protected new ISceneUiSubtitleTextKey_SetValue? PocoInterface;

	public override ESceneUiSubtitleTextType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ESceneUiSubtitleTextType.Flow;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual string TextKey
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TextKey;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.TextKey;
		}
		set
		{
			GetOrCreatePoco().TextKey = value;
		}
	}

	private ISceneUiSubtitleTextKey_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ISceneUiSubtitleTextKey 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ISceneUiSubtitleTextKey_SetValue());
	}

	public static ISceneUiSubtitleTextKey Create(Aki.TDConfigMgr.Action.Fb.ISceneUiSubtitleTextKey? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISceneUiSubtitleTextKey
		{
			FbInstance = instance
		};
	}

	public static ISceneUiSubtitleTextKey CreateFromSetValue(ISceneUiSubtitleTextKey_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISceneUiSubtitleTextKey
		{
			PocoInterface = value
		};
	}

	public new ISceneUiSubtitleTextKey_SetValue ToSetValue()
	{
		return new ISceneUiSubtitleTextKey_SetValue
		{
			Type = Type,
			TextKey = TextKey
		};
	}
}
