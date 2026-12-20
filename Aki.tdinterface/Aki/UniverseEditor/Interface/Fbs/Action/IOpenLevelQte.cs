using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IOpenLevelQte : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EOpenQteType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EOpenQteType.PanelQte;
			}
			return (EOpenQteType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public TTargetEntity LevelQteEntityType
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

	public static IOpenLevelQte GetRootAsIOpenLevelQte(ByteBuffer _bb)
	{
		return GetRootAsIOpenLevelQte(_bb, default);
	}

	public static IOpenLevelQte GetRootAsIOpenLevelQte(ByteBuffer _bb, IOpenLevelQte obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IOpenLevelQte __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? LevelQteEntity<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IPlayerEntity LevelQteEntityAsIPlayerEntity()
	{
		return this.LevelQteEntity<IPlayerEntity>().Value;
	}

	public ISelfEntity LevelQteEntityAsISelfEntity()
	{
		return this.LevelQteEntity<ISelfEntity>().Value;
	}

	public ITargetEntity LevelQteEntityAsITargetEntity()
	{
		return this.LevelQteEntity<ITargetEntity>().Value;
	}

	public ITriggeredEntity LevelQteEntityAsITriggeredEntity()
	{
		return this.LevelQteEntity<ITriggeredEntity>().Value;
	}

	public IVehicleEntity LevelQteEntityAsIVehicleEntity()
	{
		return this.LevelQteEntity<IVehicleEntity>().Value;
	}
}
