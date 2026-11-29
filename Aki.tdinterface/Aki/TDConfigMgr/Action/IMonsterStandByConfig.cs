using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IMonsterStandByConfig
{
	protected Aki.TDConfigMgr.Action.Fb.IMonsterStandByConfig? FbInstance;

	protected IMonsterStandByConfig_SetValue? PocoInterface;

	public virtual string Tag
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Tag;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.Tag;
		}
		set
		{
			GetOrCreatePoco().Tag = value;
		}
	}

	public virtual float? Duration
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Duration;
			}
			return PocoInterface?.Duration;
		}
		set
		{
			GetOrCreatePoco().Duration = value;
		}
	}

	public virtual int? RepeatTimes
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.RepeatTimes;
			}
			return PocoInterface?.RepeatTimes;
		}
		set
		{
			GetOrCreatePoco().RepeatTimes = value;
		}
	}

	public virtual int? EmotionId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.EmotionId;
			}
			return PocoInterface?.EmotionId;
		}
		set
		{
			GetOrCreatePoco().EmotionId = value;
		}
	}

	private IMonsterStandByConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IMonsterStandByConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IMonsterStandByConfig_SetValue());
	}

	public static IMonsterStandByConfig Create(Aki.TDConfigMgr.Action.Fb.IMonsterStandByConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IMonsterStandByConfig
		{
			FbInstance = instance
		};
	}

	public static IMonsterStandByConfig CreateFromSetValue(IMonsterStandByConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IMonsterStandByConfig
		{
			PocoInterface = value
		};
	}

	public IMonsterStandByConfig_SetValue ToSetValue()
	{
		return new IMonsterStandByConfig_SetValue
		{
			Tag = Tag,
			Duration = Duration,
			RepeatTimes = RepeatTimes,
			EmotionId = EmotionId
		};
	}
}
