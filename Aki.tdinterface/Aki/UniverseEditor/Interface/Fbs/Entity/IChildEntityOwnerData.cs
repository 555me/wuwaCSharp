using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Entity;

public struct IChildEntityOwnerData : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int LevelId
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int EntityId
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public IEntityOwnerEntity? Owner
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(IEntityOwnerEntity).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IChildEntityOwnerData GetRootAsIChildEntityOwnerData(ByteBuffer _bb)
	{
		return GetRootAsIChildEntityOwnerData(_bb, default);
	}

	public static IChildEntityOwnerData GetRootAsIChildEntityOwnerData(ByteBuffer _bb, IChildEntityOwnerData obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IChildEntityOwnerData __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IChildEntityOwnerData> CreateIChildEntityOwnerData(FlatBufferBuilder builder, int LevelId = 0, int EntityId = 0, Offset<IEntityOwnerEntity> OwnerOffset = default(Offset<IEntityOwnerEntity>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddOwner(builder, OwnerOffset);
		AddEntityId(builder, EntityId);
		AddLevelId(builder, LevelId);
		return EndIChildEntityOwnerData(builder);
	}

	public static void StartIChildEntityOwnerData(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddLevelId(FlatBufferBuilder builder, int levelId)
	{
		builder.AddInt(0, levelId, 0);
	}

	public static void AddEntityId(FlatBufferBuilder builder, int entityId)
	{
		builder.AddInt(1, entityId, 0);
	}

	public static void AddOwner(FlatBufferBuilder builder, Offset<IEntityOwnerEntity> ownerOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, ownerOffset.Value, 0);
	}

	public static Offset<IChildEntityOwnerData> EndIChildEntityOwnerData(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IChildEntityOwnerData>(builder.EndTable());
	}

	public IChildEntityOwnerDataT UnPack()
	{
		IChildEntityOwnerDataT childEntityOwnerDataT = new IChildEntityOwnerDataT();
		UnPackTo(childEntityOwnerDataT);
		return childEntityOwnerDataT;
	}

	public void UnPackTo(IChildEntityOwnerDataT _o)
	{
		_o.LevelId = LevelId;
		_o.EntityId = EntityId;
		_o.Owner = (Owner.HasValue ? Owner.Value.UnPack() : null);
	}

	public static Offset<IChildEntityOwnerData> Pack(FlatBufferBuilder builder, IChildEntityOwnerDataT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IEntityOwnerEntity> ownerOffset = ((_o.Owner == null) ? default(Offset<IEntityOwnerEntity>) : IEntityOwnerEntity.Pack(builder, _o.Owner));
		return CreateIChildEntityOwnerData(builder, _o.LevelId, _o.EntityId, ownerOffset);
	}
}
