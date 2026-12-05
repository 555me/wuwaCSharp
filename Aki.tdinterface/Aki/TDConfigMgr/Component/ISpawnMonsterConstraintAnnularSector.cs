using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class ISpawnMonsterConstraintAnnularSector : ISpwanMonsterMode
{
	protected new Aki.TDConfigMgr.Component.Fb.ISpawnMonsterConstraintAnnularSector? FbInstance;

	protected new ISpawnMonsterConstraintAnnularSector_SetValue? PocoInterface;

	public override ESpawnMonsterConstraint Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ESpawnMonsterConstraint.CharacterForwardAnnularSector;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual float InnerRadius
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.InnerRadius;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.InnerRadius;
		}
		set
		{
			GetOrCreatePoco().InnerRadius = value;
		}
	}

	public virtual float OuterRadius
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.OuterRadius;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.OuterRadius;
		}
		set
		{
			GetOrCreatePoco().OuterRadius = value;
		}
	}

	public virtual float Angle
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Angle;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.Angle;
		}
		set
		{
			GetOrCreatePoco().Angle = value;
		}
	}

	private ISpawnMonsterConstraintAnnularSector_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ISpawnMonsterConstraintAnnularSector 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ISpawnMonsterConstraintAnnularSector_SetValue());
	}

	public static ISpawnMonsterConstraintAnnularSector Create(Aki.TDConfigMgr.Component.Fb.ISpawnMonsterConstraintAnnularSector? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISpawnMonsterConstraintAnnularSector
		{
			FbInstance = instance
		};
	}

	public static ISpawnMonsterConstraintAnnularSector CreateFromSetValue(ISpawnMonsterConstraintAnnularSector_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISpawnMonsterConstraintAnnularSector
		{
			PocoInterface = value
		};
	}

	public new ISpawnMonsterConstraintAnnularSector_SetValue ToSetValue()
	{
		return new ISpawnMonsterConstraintAnnularSector_SetValue
		{
			Type = Type,
			InnerRadius = InnerRadius,
			OuterRadius = OuterRadius,
			Angle = Angle
		};
	}
}
