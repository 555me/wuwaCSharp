using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IEntityLookAtPerform : IFlatbufferObject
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

	public int FaceExpressionId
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

	public int OverlapMontageId
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public ILookAtPerformOverlapMontageConfig? OverlapMontageConfig
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return default(ILookAtPerformOverlapMontageConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IEntityLookAtPerform GetRootAsIEntityLookAtPerform(ByteBuffer _bb)
	{
		return GetRootAsIEntityLookAtPerform(_bb, default);
	}

	public static IEntityLookAtPerform GetRootAsIEntityLookAtPerform(ByteBuffer _bb, IEntityLookAtPerform obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IEntityLookAtPerform __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IEntityLookAtPerform> CreateIEntityLookAtPerform(FlatBufferBuilder builder, int EntityId = 0, int FaceExpressionId = 0, int OverlapMontageId = 0, Offset<ILookAtPerformOverlapMontageConfig> OverlapMontageConfigOffset = default(Offset<ILookAtPerformOverlapMontageConfig>), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddOverlapMontageConfig(builder, OverlapMontageConfigOffset);
		AddOverlapMontageId(builder, OverlapMontageId);
		AddFaceExpressionId(builder, FaceExpressionId);
		AddEntityId(builder, EntityId);
		AddNullMask(builder, NullMask);
		return EndIEntityLookAtPerform(builder);
	}

	public static void StartIEntityLookAtPerform(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
	}

	public static void AddEntityId(FlatBufferBuilder builder, int entityId)
	{
		builder.AddInt(0, entityId, 0);
	}

	public static void AddFaceExpressionId(FlatBufferBuilder builder, int faceExpressionId)
	{
		builder.AddInt(1, faceExpressionId, 0);
	}

	public static void AddOverlapMontageId(FlatBufferBuilder builder, int overlapMontageId)
	{
		builder.AddInt(2, overlapMontageId, 0);
	}

	public static void AddOverlapMontageConfig(FlatBufferBuilder builder, Offset<ILookAtPerformOverlapMontageConfig> overlapMontageConfigOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, overlapMontageConfigOffset.Value, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(4, nullMask, (byte)0);
	}

	public static Offset<IEntityLookAtPerform> EndIEntityLookAtPerform(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IEntityLookAtPerform>(builder.EndTable());
	}

	public IEntityLookAtPerformT UnPack()
	{
		IEntityLookAtPerformT entityLookAtPerformT = new IEntityLookAtPerformT();
		UnPackTo(entityLookAtPerformT);
		return entityLookAtPerformT;
	}

	public void UnPackTo(IEntityLookAtPerformT _o)
	{
		_o.EntityId = EntityId;
		_o.FaceExpressionId = FaceExpressionId;
		_o.OverlapMontageId = OverlapMontageId;
		_o.OverlapMontageConfig = (OverlapMontageConfig.HasValue ? OverlapMontageConfig.Value.UnPack() : null);
		_o.NullMask = NullMask;
	}

	public static Offset<IEntityLookAtPerform> Pack(FlatBufferBuilder builder, IEntityLookAtPerformT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<ILookAtPerformOverlapMontageConfig> overlapMontageConfigOffset = ((_o.OverlapMontageConfig == null) ? default(Offset<ILookAtPerformOverlapMontageConfig>) : ILookAtPerformOverlapMontageConfig.Pack(builder, _o.OverlapMontageConfig));
		return CreateIEntityLookAtPerform(builder, _o.EntityId, _o.FaceExpressionId, _o.OverlapMontageId, overlapMontageConfigOffset, _o.NullMask);
	}
}
