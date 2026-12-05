using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ISubtitleStyleLevelA : ISubtitleStyleBase
{
	protected new Aki.TDConfigMgr.Action.Fb.ISubtitleStyleLevelA? FbInstance;

	protected new ISubtitleStyleLevelA_SetValue? PocoInterface;

	public override ESubtitleStyle Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ESubtitleStyle.LevelA;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private ISubtitleStyleLevelA_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ISubtitleStyleLevelA 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ISubtitleStyleLevelA_SetValue());
	}

	public static ISubtitleStyleLevelA Create(Aki.TDConfigMgr.Action.Fb.ISubtitleStyleLevelA? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISubtitleStyleLevelA
		{
			FbInstance = instance
		};
	}

	public static ISubtitleStyleLevelA CreateFromSetValue(ISubtitleStyleLevelA_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISubtitleStyleLevelA
		{
			PocoInterface = value
		};
	}

	public new ISubtitleStyleLevelA_SetValue ToSetValue()
	{
		return new ISubtitleStyleLevelA_SetValue
		{
			Type = Type
		};
	}
}
