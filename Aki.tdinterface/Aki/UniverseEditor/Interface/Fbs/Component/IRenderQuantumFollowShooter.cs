using Aki.UniverseEditor.Interface.Fbs.Action;
using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IRenderQuantumFollowShooter : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ERenderSpecifiedRangeType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ERenderSpecifiedRangeType.FlowerBridge;
			}
			return (ERenderSpecifiedRangeType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public TTargetEntity CenterTargetType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TTargetEntity.NONE;
			}
			return (TTargetEntity)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IVectorInfo? Center
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return default(IVectorInfo).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IVectorInfo? Size
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return null;
			}
			return default(IVectorInfo).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IVectorInfo? Rotator
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return null;
			}
			return default(IVectorInfo).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static IRenderQuantumFollowShooter GetRootAsIRenderQuantumFollowShooter(ByteBuffer _bb)
	{
		return GetRootAsIRenderQuantumFollowShooter(_bb, default);
	}

	public static IRenderQuantumFollowShooter GetRootAsIRenderQuantumFollowShooter(ByteBuffer _bb, IRenderQuantumFollowShooter obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IRenderQuantumFollowShooter __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? CenterTarget<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IPlayerEntity CenterTargetAsIPlayerEntity()
	{
		return this.CenterTarget<IPlayerEntity>().Value;
	}

	public ISelfEntity CenterTargetAsISelfEntity()
	{
		return this.CenterTarget<ISelfEntity>().Value;
	}

	public ITargetEntity CenterTargetAsITargetEntity()
	{
		return this.CenterTarget<ITargetEntity>().Value;
	}

	public ITriggeredEntity CenterTargetAsITriggeredEntity()
	{
		return this.CenterTarget<ITriggeredEntity>().Value;
	}

	public IVehicleEntity CenterTargetAsIVehicleEntity()
	{
		return this.CenterTarget<IVehicleEntity>().Value;
	}
}
