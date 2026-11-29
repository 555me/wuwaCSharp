using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Entity;

public struct IEntityVoxelInfo : IFlatbufferObject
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

	public IVoxelInfo? VoxelInfo
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IVoxelInfo).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IEntityVoxelInfo GetRootAsIEntityVoxelInfo(ByteBuffer _bb)
	{
		return GetRootAsIEntityVoxelInfo(_bb, default);
	}

	public static IEntityVoxelInfo GetRootAsIEntityVoxelInfo(ByteBuffer _bb, IEntityVoxelInfo obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IEntityVoxelInfo __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IEntityVoxelInfo> CreateIEntityVoxelInfo(FlatBufferBuilder builder, int EntityId = 0, Offset<IVoxelInfo> VoxelInfoOffset = default(Offset<IVoxelInfo>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddVoxelInfo(builder, VoxelInfoOffset);
		AddEntityId(builder, EntityId);
		return EndIEntityVoxelInfo(builder);
	}

	public static void StartIEntityVoxelInfo(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddEntityId(FlatBufferBuilder builder, int entityId)
	{
		builder.AddInt(0, entityId, 0);
	}

	public static void AddVoxelInfo(FlatBufferBuilder builder, Offset<IVoxelInfo> voxelInfoOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, voxelInfoOffset.Value, 0);
	}

	public static Offset<IEntityVoxelInfo> EndIEntityVoxelInfo(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IEntityVoxelInfo>(builder.EndTable());
	}

	public IEntityVoxelInfoT UnPack()
	{
		IEntityVoxelInfoT entityVoxelInfoT = new IEntityVoxelInfoT();
		UnPackTo(entityVoxelInfoT);
		return entityVoxelInfoT;
	}

	public void UnPackTo(IEntityVoxelInfoT _o)
	{
		_o.EntityId = EntityId;
		_o.VoxelInfo = (VoxelInfo.HasValue ? VoxelInfo.Value.UnPack() : null);
	}

	public static Offset<IEntityVoxelInfo> Pack(FlatBufferBuilder builder, IEntityVoxelInfoT _o)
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
		Offset<IVoxelInfo> voxelInfoOffset = ((_o.VoxelInfo == null) ? default(Offset<IVoxelInfo>) : IVoxelInfo.Pack(builder, _o.VoxelInfo));
		return CreateIEntityVoxelInfo(builder, _o.EntityId, voxelInfoOffset);
	}
}
