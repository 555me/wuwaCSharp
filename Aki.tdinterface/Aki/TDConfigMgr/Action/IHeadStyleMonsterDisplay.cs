using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IHeadStyleMonsterDisplay : IHeadStyle
{
	protected new Aki.TDConfigMgr.Action.Fb.IHeadStyleMonsterDisplay? FbInstance;

	protected new IHeadStyleMonsterDisplay_SetValue? PocoInterface;

	public override EHeadStyle Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EHeadStyle.Normal;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual int MonsterDisplayId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.MonsterDisplayId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.MonsterDisplayId;
		}
		set
		{
			GetOrCreatePoco().MonsterDisplayId = value;
		}
	}

	private IHeadStyleMonsterDisplay_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IHeadStyleMonsterDisplay 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IHeadStyleMonsterDisplay_SetValue());
	}

	public static IHeadStyleMonsterDisplay Create(Aki.TDConfigMgr.Action.Fb.IHeadStyleMonsterDisplay? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IHeadStyleMonsterDisplay
		{
			FbInstance = instance
		};
	}

	public static IHeadStyleMonsterDisplay CreateFromSetValue(IHeadStyleMonsterDisplay_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IHeadStyleMonsterDisplay
		{
			PocoInterface = value
		};
	}

	public new IHeadStyleMonsterDisplay_SetValue ToSetValue()
	{
		return new IHeadStyleMonsterDisplay_SetValue
		{
			Type = Type,
			MonsterDisplayId = MonsterDisplayId
		};
	}
}
