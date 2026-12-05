using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ITalkItemStyleInnerVoice : ITalkItemStyle
{
	protected new Aki.TDConfigMgr.Action.Fb.ITalkItemStyleInnerVoice? FbInstance;

	protected new ITalkItemStyleInnerVoice_SetValue? PocoInterface;

	public override ETalkItemStyle Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ETalkItemStyle.InnerVoice;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private ITalkItemStyleInnerVoice_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ITalkItemStyleInnerVoice 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ITalkItemStyleInnerVoice_SetValue());
	}

	public static ITalkItemStyleInnerVoice Create(Aki.TDConfigMgr.Action.Fb.ITalkItemStyleInnerVoice? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ITalkItemStyleInnerVoice
		{
			FbInstance = instance
		};
	}

	public static ITalkItemStyleInnerVoice CreateFromSetValue(ITalkItemStyleInnerVoice_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ITalkItemStyleInnerVoice
		{
			PocoInterface = value
		};
	}

	public new ITalkItemStyleInnerVoice_SetValue ToSetValue()
	{
		return new ITalkItemStyleInnerVoice_SetValue
		{
			Type = Type
		};
	}
}
