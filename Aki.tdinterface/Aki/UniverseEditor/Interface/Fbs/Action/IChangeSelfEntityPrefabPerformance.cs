using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IChangeSelfEntityPrefabPerformance : IFlatbufferObject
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

	public string PerformanceTag
	{
		get
		{
			int num = __p.__offset(6);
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

	public static IChangeSelfEntityPrefabPerformance GetRootAsIChangeSelfEntityPrefabPerformance(ByteBuffer _bb)
	{
		return GetRootAsIChangeSelfEntityPrefabPerformance(_bb, default);
	}

	public static IChangeSelfEntityPrefabPerformance GetRootAsIChangeSelfEntityPrefabPerformance(ByteBuffer _bb, IChangeSelfEntityPrefabPerformance obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IChangeSelfEntityPrefabPerformance __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetPerformanceTagBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetPerformanceTagArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public static Offset<IChangeSelfEntityPrefabPerformance> CreateIChangeSelfEntityPrefabPerformance(FlatBufferBuilder builder, EChangeEntityPrefabPerformanceType Type = EChangeEntityPrefabPerformanceType.Target, StringOffset PerformanceTagOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddPerformanceTag(builder, PerformanceTagOffset);
		AddType(builder, Type);
		return EndIChangeSelfEntityPrefabPerformance(builder);
	}

	public static void StartIChangeSelfEntityPrefabPerformance(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EChangeEntityPrefabPerformanceType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddPerformanceTag(FlatBufferBuilder builder, StringOffset performanceTagOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, performanceTagOffset.Value, 0);
	}

	public static Offset<IChangeSelfEntityPrefabPerformance> EndIChangeSelfEntityPrefabPerformance(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IChangeSelfEntityPrefabPerformance>(builder.EndTable());
	}

	public IChangeSelfEntityPrefabPerformanceT UnPack()
	{
		IChangeSelfEntityPrefabPerformanceT changeSelfEntityPrefabPerformanceT = new IChangeSelfEntityPrefabPerformanceT();
		UnPackTo(changeSelfEntityPrefabPerformanceT);
		return changeSelfEntityPrefabPerformanceT;
	}

	public void UnPackTo(IChangeSelfEntityPrefabPerformanceT _o)
	{
		_o.Type = Type;
		_o.PerformanceTag = PerformanceTag;
	}

	public static Offset<IChangeSelfEntityPrefabPerformance> Pack(FlatBufferBuilder builder, IChangeSelfEntityPrefabPerformanceT _o)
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
		StringOffset performanceTagOffset = ((_o.PerformanceTag == null) ? default(StringOffset) : builder.CreateString(_o.PerformanceTag));
		return CreateIChangeSelfEntityPrefabPerformance(builder, _o.Type, performanceTagOffset);
	}
}
