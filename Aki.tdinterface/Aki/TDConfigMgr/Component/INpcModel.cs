using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class INpcModel : IModelConfig
{
	protected new Aki.TDConfigMgr.Component.Fb.INpcModel? FbInstance;

	protected new INpcModel_SetValue? PocoInterface;

	public override EModelType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EModelType.LevelPrefab;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual string BlueprintPath
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.BlueprintPath;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.BlueprintPath;
		}
		set
		{
			GetOrCreatePoco().BlueprintPath = value;
		}
	}

	public virtual INpcModelConfig? NpcModel
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.NpcModel;
			}
			return PocoInterface?.NpcModel;
		}
		set
		{
			GetOrCreatePoco().NpcModel = value;
		}
	}

	public virtual string Abp
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Abp;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.Abp;
		}
		set
		{
			GetOrCreatePoco().Abp = value;
		}
	}

	public virtual List<string>? BattleSockets
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.BattleSockets;
			}
			return PocoInterface?.BattleSockets;
		}
		set
		{
			GetOrCreatePoco().BattleSockets = value;
		}
	}

	public virtual List<string>? NormalSockets
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.NormalSockets;
			}
			return PocoInterface?.NormalSockets;
		}
		set
		{
			GetOrCreatePoco().NormalSockets = value;
		}
	}

	public virtual float? LookingUpAngle
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.LookingUpAngle;
			}
			return PocoInterface?.LookingUpAngle;
		}
		set
		{
			GetOrCreatePoco().LookingUpAngle = value;
		}
	}

	public virtual EBodyType? BodyType
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.BodyType;
			}
			return PocoInterface?.BodyType;
		}
		set
		{
			GetOrCreatePoco().BodyType = value;
		}
	}

	public virtual float? NameZaxisOffset
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.NameZaxisOffset;
			}
			return PocoInterface?.NameZaxisOffset;
		}
		set
		{
			GetOrCreatePoco().NameZaxisOffset = value;
		}
	}

	private INpcModel_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("INpcModel 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new INpcModel_SetValue());
	}

	public static INpcModel Create(Aki.TDConfigMgr.Component.Fb.INpcModel? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new INpcModel
		{
			FbInstance = instance
		};
	}

	public static INpcModel CreateFromSetValue(INpcModel_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new INpcModel
		{
			PocoInterface = value
		};
	}

	public new INpcModel_SetValue ToSetValue()
	{
		return new INpcModel_SetValue
		{
			Type = Type,
			BlueprintPath = BlueprintPath,
			NpcModel = NpcModel,
			Abp = Abp,
			BattleSockets = BattleSockets,
			NormalSockets = NormalSockets,
			LookingUpAngle = LookingUpAngle,
			BodyType = BodyType,
			NameZaxisOffset = NameZaxisOffset
		};
	}
}
