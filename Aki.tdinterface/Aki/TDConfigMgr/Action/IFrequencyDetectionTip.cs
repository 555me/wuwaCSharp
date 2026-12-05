using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IFrequencyDetectionTip : ICommonTipType
{
	protected new Aki.TDConfigMgr.Action.Fb.IFrequencyDetectionTip? FbInstance;

	protected new IFrequencyDetectionTip_SetValue? PocoInterface;

	private ICommonTalkMessage _ContentCache;

	private bool _ContentInited;

	public override ECommonTipType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ECommonTipType.ChallengeCondition;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual ICommonTalkMessage Content
	{
		get
		{
			if (_ContentInited)
			{
				return _ContentCache;
			}
			_ContentInited = true;
			if (FbInstance != null)
			{
				_ContentCache = ICommonTalkMessage.Create(FbInstance.Content);
			}
			else
			{
				_ContentCache = PocoInterface?.Content;
			}
			return _ContentCache;
		}
		set
		{
			GetOrCreatePoco().Content = value;
			_ContentInited = false;
		}
	}

	private IFrequencyDetectionTip_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IFrequencyDetectionTip 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IFrequencyDetectionTip_SetValue());
	}

	public static IFrequencyDetectionTip Create(Aki.TDConfigMgr.Action.Fb.IFrequencyDetectionTip? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IFrequencyDetectionTip
		{
			FbInstance = instance
		};
	}

	public static IFrequencyDetectionTip CreateFromSetValue(IFrequencyDetectionTip_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IFrequencyDetectionTip
		{
			PocoInterface = value
		};
	}

	public new IFrequencyDetectionTip_SetValue ToSetValue()
	{
		return new IFrequencyDetectionTip_SetValue
		{
			Type = Type,
			Content = Content
		};
	}
}
