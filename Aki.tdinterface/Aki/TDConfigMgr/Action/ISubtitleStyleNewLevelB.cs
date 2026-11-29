using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ISubtitleStyleNewLevelB : ISubtitleStyleBase
{
	protected new Aki.TDConfigMgr.Action.Fb.ISubtitleStyleNewLevelB? FbInstance;

	protected new ISubtitleStyleNewLevelB_SetValue? PocoInterface;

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

	private ISubtitleStyleNewLevelB_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ISubtitleStyleNewLevelB 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ISubtitleStyleNewLevelB_SetValue());
	}

	public static ISubtitleStyleNewLevelB Create(Aki.TDConfigMgr.Action.Fb.ISubtitleStyleNewLevelB? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISubtitleStyleNewLevelB
		{
			FbInstance = instance
		};
	}

	public static ISubtitleStyleNewLevelB CreateFromSetValue(ISubtitleStyleNewLevelB_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISubtitleStyleNewLevelB
		{
			PocoInterface = value
		};
	}

	public new ISubtitleStyleNewLevelB_SetValue ToSetValue()
	{
		return new ISubtitleStyleNewLevelB_SetValue
		{
			Type = Type
		};
	}
}
