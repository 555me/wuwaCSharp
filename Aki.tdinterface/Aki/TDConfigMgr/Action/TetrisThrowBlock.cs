using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class TetrisThrowBlock : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.TetrisThrowBlock? FbInstance;

	protected TetrisThrowBlock_SetValue? PocoInterface;

	public virtual string ShapeName
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ShapeName;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.ShapeName;
		}
		set
		{
			GetOrCreatePoco().ShapeName = value;
		}
	}

	public virtual int PosIndex
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.PosIndex;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.PosIndex;
		}
		set
		{
			GetOrCreatePoco().PosIndex = value;
		}
	}

	public virtual int HeightIndex
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.HeightIndex;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.HeightIndex;
		}
		set
		{
			GetOrCreatePoco().HeightIndex = value;
		}
	}

	public virtual ETetrisRotation Rotation
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Rotation;
			}
			if (PocoInterface == null)
			{
				return ETetrisRotation.Origin;
			}
			return PocoInterface.Rotation;
		}
		set
		{
			GetOrCreatePoco().Rotation = value;
		}
	}

	public virtual bool? IsDelayFall
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IsDelayFall;
			}
			return PocoInterface?.IsDelayFall;
		}
		set
		{
			GetOrCreatePoco().IsDelayFall = value;
		}
	}

	public virtual int? FallSpeed
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.FallSpeed;
			}
			return PocoInterface?.FallSpeed;
		}
		set
		{
			GetOrCreatePoco().FallSpeed = value;
		}
	}

	public virtual int? FallAcceleration
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.FallAcceleration;
			}
			return PocoInterface?.FallAcceleration;
		}
		set
		{
			GetOrCreatePoco().FallAcceleration = value;
		}
	}

	private TetrisThrowBlock_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("TetrisThrowBlock 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new TetrisThrowBlock_SetValue());
	}

	public static TetrisThrowBlock Create(Aki.TDConfigMgr.Action.Fb.TetrisThrowBlock? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new TetrisThrowBlock
		{
			FbInstance = instance
		};
	}

	public static TetrisThrowBlock CreateFromSetValue(TetrisThrowBlock_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new TetrisThrowBlock
		{
			PocoInterface = value
		};
	}

	public TetrisThrowBlock_SetValue ToSetValue()
	{
		return new TetrisThrowBlock_SetValue
		{
			ShapeName = ShapeName,
			PosIndex = PosIndex,
			HeightIndex = HeightIndex,
			Rotation = Rotation,
			IsDelayFall = IsDelayFall,
			FallSpeed = FallSpeed,
			FallAcceleration = FallAcceleration
		};
	}
}
