using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IEnableSubLevelTransitionType
{
	protected Aki.TDConfigMgr.Action.Fb.IEnableSubLevelTransitionType? FbInstance;

	protected IEnableSubLevelTransitionType_SetValue? PocoInterface;

	public virtual EEnableSubLevelTransitionType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EEnableSubLevelTransitionType.SceneCapture;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IEnableSubLevelTransitionType_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IEnableSubLevelTransitionType 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IEnableSubLevelTransitionType_SetValue());
	}

	public static IEnableSubLevelTransitionType Create(Aki.TDConfigMgr.Action.Fb.IEnableSubLevelTransitionType? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IEnableSubLevelTransitionType
		{
			FbInstance = instance
		};
	}

	public static IEnableSubLevelTransitionType CreateFromSetValue(IEnableSubLevelTransitionType_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IEnableSubLevelTransitionType
		{
			PocoInterface = value
		};
	}

	public IEnableSubLevelTransitionType_SetValue ToSetValue()
	{
		return new IEnableSubLevelTransitionType_SetValue
		{
			Type = Type
		};
	}
}
