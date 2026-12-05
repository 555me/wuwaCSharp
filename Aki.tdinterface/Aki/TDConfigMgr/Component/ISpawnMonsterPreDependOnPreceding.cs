using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class ISpawnMonsterPreDependOnPreceding : ISpawnMonsterPreConditonType
{
	protected new Aki.TDConfigMgr.Component.Fb.ISpawnMonsterPreDependOnPreceding? FbInstance;

	protected new ISpawnMonsterPreDependOnPreceding_SetValue? PocoInterface;

	public override ESpawnMonsterPreCondition Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ESpawnMonsterPreCondition.DependOnPreceding;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual List<int> Ids
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Ids;
			}
			return PocoInterface?.Ids;
		}
		set
		{
			GetOrCreatePoco().Ids = value;
		}
	}

	private ISpawnMonsterPreDependOnPreceding_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ISpawnMonsterPreDependOnPreceding 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ISpawnMonsterPreDependOnPreceding_SetValue());
	}

	public static ISpawnMonsterPreDependOnPreceding Create(Aki.TDConfigMgr.Component.Fb.ISpawnMonsterPreDependOnPreceding? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISpawnMonsterPreDependOnPreceding
		{
			FbInstance = instance
		};
	}

	public static ISpawnMonsterPreDependOnPreceding CreateFromSetValue(ISpawnMonsterPreDependOnPreceding_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISpawnMonsterPreDependOnPreceding
		{
			PocoInterface = value
		};
	}

	public new ISpawnMonsterPreDependOnPreceding_SetValue ToSetValue()
	{
		return new ISpawnMonsterPreDependOnPreceding_SetValue
		{
			Type = Type,
			Ids = Ids
		};
	}
}
