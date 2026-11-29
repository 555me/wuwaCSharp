using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Entity;

public struct IEntityState : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int EntityId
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

	public IEntityData? Data
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IEntityData).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IEntityState GetRootAsIEntityState(ByteBuffer _bb)
	{
		return GetRootAsIEntityState(_bb, default);
	}

	public static IEntityState GetRootAsIEntityState(ByteBuffer _bb, IEntityState obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IEntityState __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IEntityState> CreateIEntityState(FlatBufferBuilder builder, int EntityId = 0, Offset<IEntityData> DataOffset = default(Offset<IEntityData>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddData(builder, DataOffset);
		AddEntityId(builder, EntityId);
		return EndIEntityState(builder);
	}

	public static void StartIEntityState(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddEntityId(FlatBufferBuilder builder, int entityId)
	{
		builder.AddInt(0, entityId, 0);
	}

	public static void AddData(FlatBufferBuilder builder, Offset<IEntityData> dataOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, dataOffset.Value, 0);
	}

	public static Offset<IEntityState> EndIEntityState(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IEntityState>(builder.EndTable());
	}

	public IEntityStateT UnPack()
	{
		IEntityStateT entityStateT = new IEntityStateT();
		UnPackTo(entityStateT);
		return entityStateT;
	}

	public void UnPackTo(IEntityStateT _o)
	{
		_o.EntityId = EntityId;
		_o.Data = (Data.HasValue ? Data.Value.UnPack() : null);
	}

	public static Offset<IEntityState> Pack(FlatBufferBuilder builder, IEntityStateT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IEntityData> dataOffset = ((_o.Data == null) ? default(Offset<IEntityData>) : IEntityData.Pack(builder, _o.Data));
		return CreateIEntityState(builder, _o.EntityId, dataOffset);
	}
}
