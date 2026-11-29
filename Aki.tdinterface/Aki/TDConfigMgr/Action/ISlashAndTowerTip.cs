using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ISlashAndTowerTip : ICommonTipType
{
	protected new Aki.TDConfigMgr.Action.Fb.ISlashAndTowerTip? FbInstance;

	protected new ISlashAndTowerTip_SetValue? PocoInterface;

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

	public virtual string WarningText
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.WarningText;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.WarningText;
		}
		set
		{
			GetOrCreatePoco().WarningText = value;
		}
	}

	private ISlashAndTowerTip_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ISlashAndTowerTip 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ISlashAndTowerTip_SetValue());
	}

	public static ISlashAndTowerTip Create(Aki.TDConfigMgr.Action.Fb.ISlashAndTowerTip? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISlashAndTowerTip
		{
			FbInstance = instance
		};
	}

	public static ISlashAndTowerTip CreateFromSetValue(ISlashAndTowerTip_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISlashAndTowerTip
		{
			PocoInterface = value
		};
	}

	public new ISlashAndTowerTip_SetValue ToSetValue()
	{
		return new ISlashAndTowerTip_SetValue
		{
			Type = Type,
			WarningText = WarningText
		};
	}
}
