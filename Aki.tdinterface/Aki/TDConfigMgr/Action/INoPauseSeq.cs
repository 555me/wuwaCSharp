using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class INoPauseSeq : IProgramSpecialConfigBase
{
	protected new Aki.TDConfigMgr.Action.Fb.INoPauseSeq? FbInstance;

	protected new INoPauseSeq_SetValue? PocoInterface;

	public override EPlayMovieProgramSpecialConfigType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EPlayMovieProgramSpecialConfigType.Mp4UiReplaceMaterial;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private INoPauseSeq_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("已绑定FbInstance，不允许set");
		}
		return PocoInterface ?? (PocoInterface = new INoPauseSeq_SetValue());
	}

	public static INoPauseSeq Create(Aki.TDConfigMgr.Action.Fb.INoPauseSeq? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new INoPauseSeq
		{
			FbInstance = instance
		};
	}

	public static INoPauseSeq CreateFromSetValue(INoPauseSeq_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new INoPauseSeq
		{
			PocoInterface = value
		};
	}

	public new INoPauseSeq_SetValue ToSetValue()
	{
		return new INoPauseSeq_SetValue
		{
			Type = Type
		};
	}
}
