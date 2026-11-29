using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IOpenLevelQte : IOpenQteConfig
{
	protected new Aki.TDConfigMgr.Action.Fb.IOpenLevelQte? FbInstance;

	protected new IOpenLevelQte_SetValue? PocoInterface;

	public override EOpenQteType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EOpenQteType.PanelQte;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual ITargetEntityType LevelQteEntity
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.LevelQteEntity;
			}
			return PocoInterface?.LevelQteEntity;
		}
		set
		{
			GetOrCreatePoco().LevelQteEntity = value;
		}
	}

	private IOpenLevelQte_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IOpenLevelQte 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IOpenLevelQte_SetValue());
	}

	public static IOpenLevelQte Create(Aki.TDConfigMgr.Action.Fb.IOpenLevelQte? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IOpenLevelQte
		{
			FbInstance = instance
		};
	}

	public static IOpenLevelQte CreateFromSetValue(IOpenLevelQte_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IOpenLevelQte
		{
			PocoInterface = value
		};
	}

	public new IOpenLevelQte_SetValue ToSetValue()
	{
		return new IOpenLevelQte_SetValue
		{
			Type = Type,
			LevelQteEntity = LevelQteEntity
		};
	}
}
