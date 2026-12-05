using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IChangeTargetEntityPrefabPerformance : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EChangeEntityPrefabPerformanceType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EChangeEntityPrefabPerformanceType.Target;
			}
			return (EChangeEntityPrefabPerformanceType)__p.bb.Get(num + __p.bb_pos);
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

	public string PerformanceTag
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IChangeTargetEntityPrefabPerformance GetRootAsIChangeTargetEntityPrefabPerformance(ByteBuffer _bb)
	{
		return GetRootAsIChangeTargetEntityPrefabPerformance(_bb, default);
	}

	public static IChangeTargetEntityPrefabPerformance GetRootAsIChangeTargetEntityPrefabPerformance(ByteBuffer _bb, IChangeTargetEntityPrefabPerformance obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IChangeTargetEntityPrefabPerformance __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetPerformanceTagBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetPerformanceTagArray()
	{
		return __p.__vector_as_array<byte>(8);
	}

	public static Offset<IChangeTargetEntityPrefabPerformance> CreateIChangeTargetEntityPrefabPerformance(FlatBufferBuilder builder, EChangeEntityPrefabPerformanceType Type = EChangeEntityPrefabPerformanceType.Target, int EntityId = 0, StringOffset PerformanceTagOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddPerformanceTag(builder, PerformanceTagOffset);
		AddEntityId(builder, EntityId);
		AddType(builder, Type);
		return EndIChangeTargetEntityPrefabPerformance(builder);
	}

	public static void StartIChangeTargetEntityPrefabPerformance(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, EChangeEntityPrefabPerformanceType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddEntityId(FlatBufferBuilder builder, int entityId)
	{
		builder.AddInt(1, entityId, 0);
	}

	public static void AddPerformanceTag(FlatBufferBuilder builder, StringOffset performanceTagOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, performanceTagOffset.Value, 0);
	}

	public static Offset<IChangeTargetEntityPrefabPerformance> EndIChangeTargetEntityPrefabPerformance(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IChangeTargetEntityPrefabPerformance>(builder.EndTable());
	}

	public IChangeTargetEntityPrefabPerformanceT UnPack()
	{
		IChangeTargetEntityPrefabPerformanceT changeTargetEntityPrefabPerformanceT = new IChangeTargetEntityPrefabPerformanceT();
		UnPackTo(changeTargetEntityPrefabPerformanceT);
		return changeTargetEntityPrefabPerformanceT;
	}

	public void UnPackTo(IChangeTargetEntityPrefabPerformanceT _o)
	{
		_o.Type = Type;
		_o.EntityId = EntityId;
		_o.PerformanceTag = PerformanceTag;
	}

	public static Offset<IChangeTargetEntityPrefabPerformance> Pack(FlatBufferBuilder builder, IChangeTargetEntityPrefabPerformanceT _o)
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
		StringOffset performanceTagOffset = ((_o.PerformanceTag == null) ? default(StringOffset) : builder.CreateString(_o.PerformanceTag));
		return CreateIChangeTargetEntityPrefabPerformance(builder, _o.Type, _o.EntityId, performanceTagOffset);
	}
}
