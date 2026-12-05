using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class ISearchSpawnMonsterPoint : IRangeConstraint
{
	protected new Aki.TDConfigMgr.Component.Fb.ISearchSpawnMonsterPoint? FbInstance;

	protected new ISearchSpawnMonsterPoint_SetValue? PocoInterface;

	public override ERangeConstraint Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ERangeConstraint.SearchSpawnMonsterPoint;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual int Radius
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Radius;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.Radius;
		}
		set
		{
			GetOrCreatePoco().Radius = value;
		}
	}

	public virtual int? TagId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TagId;
			}
			return PocoInterface?.TagId;
		}
		set
		{
			GetOrCreatePoco().TagId = value;
		}
	}

	private ISearchSpawnMonsterPoint_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ISearchSpawnMonsterPoint 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ISearchSpawnMonsterPoint_SetValue());
	}

	public static ISearchSpawnMonsterPoint Create(Aki.TDConfigMgr.Component.Fb.ISearchSpawnMonsterPoint? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISearchSpawnMonsterPoint
		{
			FbInstance = instance
		};
	}

	public static ISearchSpawnMonsterPoint CreateFromSetValue(ISearchSpawnMonsterPoint_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISearchSpawnMonsterPoint
		{
			PocoInterface = value
		};
	}

	public new ISearchSpawnMonsterPoint_SetValue ToSetValue()
	{
		return new ISearchSpawnMonsterPoint_SetValue
		{
			Type = Type,
			Radius = Radius,
			TagId = TagId
		};
	}
}
