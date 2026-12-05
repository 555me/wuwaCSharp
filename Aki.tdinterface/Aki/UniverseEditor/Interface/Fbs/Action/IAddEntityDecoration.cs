using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IAddEntityDecoration : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EEntityDecorationType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EEntityDecorationType.Add;
			}
			return (EEntityDecorationType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public string DecorationId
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

	public static IAddEntityDecoration GetRootAsIAddEntityDecoration(ByteBuffer _bb)
	{
		return GetRootAsIAddEntityDecoration(_bb, default);
	}

	public static IAddEntityDecoration GetRootAsIAddEntityDecoration(ByteBuffer _bb, IAddEntityDecoration obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IAddEntityDecoration __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetDecorationIdBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetDecorationIdArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public static Offset<IAddEntityDecoration> CreateIAddEntityDecoration(FlatBufferBuilder builder, EEntityDecorationType Type = EEntityDecorationType.Add, StringOffset DecorationIdOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddDecorationId(builder, DecorationIdOffset);
		AddType(builder, Type);
		return EndIAddEntityDecoration(builder);
	}

	public static void StartIAddEntityDecoration(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EEntityDecorationType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddDecorationId(FlatBufferBuilder builder, StringOffset decorationIdOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, decorationIdOffset.Value, 0);
	}

	public static Offset<IAddEntityDecoration> EndIAddEntityDecoration(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IAddEntityDecoration>(builder.EndTable());
	}

	public IAddEntityDecorationT UnPack()
	{
		IAddEntityDecorationT addEntityDecorationT = new IAddEntityDecorationT();
		UnPackTo(addEntityDecorationT);
		return addEntityDecorationT;
	}

	public void UnPackTo(IAddEntityDecorationT _o)
	{
		_o.Type = Type;
		_o.DecorationId = DecorationId;
	}

	public static Offset<IAddEntityDecoration> Pack(FlatBufferBuilder builder, IAddEntityDecorationT _o)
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
		StringOffset decorationIdOffset = ((_o.DecorationId == null) ? default(StringOffset) : builder.CreateString(_o.DecorationId));
		return CreateIAddEntityDecoration(builder, _o.Type, decorationIdOffset);
	}
}
