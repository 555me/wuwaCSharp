using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IEntityLookAtPerformRender : IFlatbufferObject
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

	public IMontageId? OverlapMontageId
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(IMontageId).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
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

	public static IEntityLookAtPerformRender GetRootAsIEntityLookAtPerformRender(ByteBuffer _bb)
	{
		return GetRootAsIEntityLookAtPerformRender(_bb, default);
	}

	public static IEntityLookAtPerformRender GetRootAsIEntityLookAtPerformRender(ByteBuffer _bb, IEntityLookAtPerformRender obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IEntityLookAtPerformRender __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IEntityLookAtPerformRender> CreateIEntityLookAtPerformRender(FlatBufferBuilder builder, int EntityId = 0, int FaceExpressionId = 0, Offset<IMontageId> OverlapMontageIdOffset = default(Offset<IMontageId>), Offset<ILookAtPerformOverlapMontageConfig> OverlapMontageConfigOffset = default(Offset<ILookAtPerformOverlapMontageConfig>), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddOverlapMontageConfig(builder, OverlapMontageConfigOffset);
		AddOverlapMontageId(builder, OverlapMontageIdOffset);
		AddFaceExpressionId(builder, FaceExpressionId);
		AddEntityId(builder, EntityId);
		AddNullMask(builder, NullMask);
		return EndIEntityLookAtPerformRender(builder);
	}

	public static void StartIEntityLookAtPerformRender(FlatBufferBuilder builder)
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

	public static void AddOverlapMontageId(FlatBufferBuilder builder, Offset<IMontageId> overlapMontageIdOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, overlapMontageIdOffset.Value, 0);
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

	public static Offset<IEntityLookAtPerformRender> EndIEntityLookAtPerformRender(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IEntityLookAtPerformRender>(builder.EndTable());
	}

	public IEntityLookAtPerformRenderT UnPack()
	{
		IEntityLookAtPerformRenderT entityLookAtPerformRenderT = new IEntityLookAtPerformRenderT();
		UnPackTo(entityLookAtPerformRenderT);
		return entityLookAtPerformRenderT;
	}

	public void UnPackTo(IEntityLookAtPerformRenderT _o)
	{
		_o.EntityId = EntityId;
		_o.FaceExpressionId = FaceExpressionId;
		_o.OverlapMontageId = (OverlapMontageId.HasValue ? OverlapMontageId.Value.UnPack() : null);
		_o.OverlapMontageConfig = (OverlapMontageConfig.HasValue ? OverlapMontageConfig.Value.UnPack() : null);
		_o.NullMask = NullMask;
	}

	public static Offset<IEntityLookAtPerformRender> Pack(FlatBufferBuilder builder, IEntityLookAtPerformRenderT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IMontageId> overlapMontageIdOffset = ((_o.OverlapMontageId == null) ? default(Offset<IMontageId>) : IMontageId.Pack(builder, _o.OverlapMontageId));
		Offset<ILookAtPerformOverlapMontageConfig> overlapMontageConfigOffset = ((_o.OverlapMontageConfig == null) ? default(Offset<ILookAtPerformOverlapMontageConfig>) : ILookAtPerformOverlapMontageConfig.Pack(builder, _o.OverlapMontageConfig));
		return CreateIEntityLookAtPerformRender(builder, _o.EntityId, _o.FaceExpressionId, overlapMontageIdOffset, overlapMontageConfigOffset, _o.NullMask);
	}
}
