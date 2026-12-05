using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class INightmareSpawnPointTip : ICommonTipType
{
	protected new Aki.TDConfigMgr.Action.Fb.INightmareSpawnPointTip? FbInstance;

	protected new INightmareSpawnPointTip_SetValue? PocoInterface;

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

	public virtual string TidMainText
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TidMainText;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.TidMainText;
		}
		set
		{
			GetOrCreatePoco().TidMainText = value;
		}
	}

	public virtual string TidSubText
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TidSubText;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.TidSubText;
		}
		set
		{
			GetOrCreatePoco().TidSubText = value;
		}
	}

	public virtual string? EdTidMainText
	{
		get
		{
			if (PocoInterface != null)
			{
				return PocoInterface.EdTidMainText;
			}
			return null;
		}
		set
		{
			GetOrCreatePoco().EdTidMainText = value;
		}
	}

	public virtual string? EdTidSubText
	{
		get
		{
			if (PocoInterface != null)
			{
				return PocoInterface.EdTidSubText;
			}
			return null;
		}
		set
		{
			GetOrCreatePoco().EdTidSubText = value;
		}
	}

	private INightmareSpawnPointTip_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("INightmareSpawnPointTip 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new INightmareSpawnPointTip_SetValue());
	}

	public static INightmareSpawnPointTip Create(Aki.TDConfigMgr.Action.Fb.INightmareSpawnPointTip? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new INightmareSpawnPointTip
		{
			FbInstance = instance
		};
	}

	public static INightmareSpawnPointTip CreateFromSetValue(INightmareSpawnPointTip_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new INightmareSpawnPointTip
		{
			PocoInterface = value
		};
	}

	public new INightmareSpawnPointTip_SetValue ToSetValue()
	{
		return new INightmareSpawnPointTip_SetValue
		{
			Type = Type,
			TidMainText = TidMainText,
			TidSubText = TidSubText,
			EdTidMainText = EdTidMainText,
			EdTidSubText = EdTidSubText
		};
	}
}
