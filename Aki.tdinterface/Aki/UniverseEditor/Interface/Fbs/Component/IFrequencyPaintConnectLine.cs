using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IFrequencyPaintConnectLine : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EFrequencyPaintLineType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EFrequencyPaintLineType.Straight;
			}
			return (EFrequencyPaintLineType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int EntityTarget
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

	public string EntityState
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

	public static IFrequencyPaintConnectLine GetRootAsIFrequencyPaintConnectLine(ByteBuffer _bb)
	{
		return GetRootAsIFrequencyPaintConnectLine(_bb, default);
	}

	public static IFrequencyPaintConnectLine GetRootAsIFrequencyPaintConnectLine(ByteBuffer _bb, IFrequencyPaintConnectLine obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IFrequencyPaintConnectLine __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetEntityStateBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetEntityStateArray()
	{
		return __p.__vector_as_array<byte>(8);
	}

	public static Offset<IFrequencyPaintConnectLine> CreateIFrequencyPaintConnectLine(FlatBufferBuilder builder, EFrequencyPaintLineType Type = EFrequencyPaintLineType.Straight, int EntityTarget = 0, StringOffset EntityStateOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddEntityState(builder, EntityStateOffset);
		AddEntityTarget(builder, EntityTarget);
		AddType(builder, Type);
		return EndIFrequencyPaintConnectLine(builder);
	}

	public static void StartIFrequencyPaintConnectLine(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, EFrequencyPaintLineType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddEntityTarget(FlatBufferBuilder builder, int entityTarget)
	{
		builder.AddInt(1, entityTarget, 0);
	}

	public static void AddEntityState(FlatBufferBuilder builder, StringOffset entityStateOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, entityStateOffset.Value, 0);
	}

	public static Offset<IFrequencyPaintConnectLine> EndIFrequencyPaintConnectLine(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IFrequencyPaintConnectLine>(builder.EndTable());
	}

	public IFrequencyPaintConnectLineT UnPack()
	{
		IFrequencyPaintConnectLineT frequencyPaintConnectLineT = new IFrequencyPaintConnectLineT();
		UnPackTo(frequencyPaintConnectLineT);
		return frequencyPaintConnectLineT;
	}

	public void UnPackTo(IFrequencyPaintConnectLineT _o)
	{
		_o.Type = Type;
		_o.EntityTarget = EntityTarget;
		_o.EntityState = EntityState;
	}

	public static Offset<IFrequencyPaintConnectLine> Pack(FlatBufferBuilder builder, IFrequencyPaintConnectLineT _o)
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
		StringOffset entityStateOffset = ((_o.EntityState == null) ? default(StringOffset) : builder.CreateString(_o.EntityState));
		return CreateIFrequencyPaintConnectLine(builder, _o.Type, _o.EntityTarget, entityStateOffset);
	}
}
