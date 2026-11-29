using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IPreloadMp4s : IPreloadCharacterType
{
	protected new Aki.TDConfigMgr.Action.Fb.IPreloadMp4s? FbInstance;

	protected new IPreloadMp4s_SetValue? PocoInterface;

	public override EPreloadObjectType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EPreloadObjectType.PreloadTrialCharacterForSkill;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual List<string> Mp4s
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Mp4s;
			}
			return PocoInterface?.Mp4s;
		}
		set
		{
			GetOrCreatePoco().Mp4s = value;
		}
	}

	private IPreloadMp4s_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IPreloadMp4s 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IPreloadMp4s_SetValue());
	}

	public static IPreloadMp4s Create(Aki.TDConfigMgr.Action.Fb.IPreloadMp4s? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IPreloadMp4s
		{
			FbInstance = instance
		};
	}

	public static IPreloadMp4s CreateFromSetValue(IPreloadMp4s_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IPreloadMp4s
		{
			PocoInterface = value
		};
	}

	public new IPreloadMp4s_SetValue ToSetValue()
	{
		return new IPreloadMp4s_SetValue
		{
			Type = Type,
			Mp4s = Mp4s
		};
	}
}
