using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IClientTpToStreamingTargetSuccessEffect
{
	protected Aki.TDConfigMgr.Action.Fb.IClientTpToStreamingTargetSuccessEffect? FbInstance;

	protected IClientTpToStreamingTargetSuccessEffect_SetValue? PocoInterface;

	public virtual string? SceneEffectDaPath
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.SceneEffectDaPath;
			}
			return PocoInterface?.SceneEffectDaPath;
		}
		set
		{
			GetOrCreatePoco().SceneEffectDaPath = value;
		}
	}

	private IClientTpToStreamingTargetSuccessEffect_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IClientTpToStreamingTargetSuccessEffect 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IClientTpToStreamingTargetSuccessEffect_SetValue());
	}

	public static IClientTpToStreamingTargetSuccessEffect Create(Aki.TDConfigMgr.Action.Fb.IClientTpToStreamingTargetSuccessEffect? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IClientTpToStreamingTargetSuccessEffect
		{
			FbInstance = instance
		};
	}

	public static IClientTpToStreamingTargetSuccessEffect CreateFromSetValue(IClientTpToStreamingTargetSuccessEffect_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IClientTpToStreamingTargetSuccessEffect
		{
			PocoInterface = value
		};
	}

	public IClientTpToStreamingTargetSuccessEffect_SetValue ToSetValue()
	{
		return new IClientTpToStreamingTargetSuccessEffect_SetValue
		{
			SceneEffectDaPath = SceneEffectDaPath
		};
	}
}
