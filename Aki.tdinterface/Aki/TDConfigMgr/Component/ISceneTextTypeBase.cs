using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class ISceneTextTypeBase
{
	protected Aki.TDConfigMgr.Component.Fb.ISceneTextTypeBase? FbInstance;

	protected ISceneTextTypeBase_SetValue? PocoInterface;

	public virtual ESceneTextType Type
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

	private ISceneTextTypeBase_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ISceneTextTypeBase 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ISceneTextTypeBase_SetValue());
	}

	public static ISceneTextTypeBase Create(Aki.TDConfigMgr.Component.Fb.ISceneTextTypeBase? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISceneTextTypeBase
		{
			FbInstance = instance
		};
	}

	public static ISceneTextTypeBase CreateFromSetValue(ISceneTextTypeBase_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISceneTextTypeBase
		{
			PocoInterface = value
		};
	}

	public ISceneTextTypeBase_SetValue ToSetValue()
	{
		return new ISceneTextTypeBase_SetValue
		{
			Type = Type
		};
	}
}
