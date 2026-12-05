using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IControlElementalBoxReturn : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EControlElementalBoxType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EControlElementalBoxType.Capture;
			}
			return (EControlElementalBoxType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public string ReturnBeforeMoveSeq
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

	public static IControlElementalBoxReturn GetRootAsIControlElementalBoxReturn(ByteBuffer _bb)
	{
		return GetRootAsIControlElementalBoxReturn(_bb, default);
	}

	public static IControlElementalBoxReturn GetRootAsIControlElementalBoxReturn(ByteBuffer _bb, IControlElementalBoxReturn obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IControlElementalBoxReturn __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetReturnBeforeMoveSeqBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetReturnBeforeMoveSeqArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public static Offset<IControlElementalBoxReturn> CreateIControlElementalBoxReturn(FlatBufferBuilder builder, EControlElementalBoxType Type = EControlElementalBoxType.Capture, StringOffset ReturnBeforeMoveSeqOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddReturnBeforeMoveSeq(builder, ReturnBeforeMoveSeqOffset);
		AddType(builder, Type);
		return EndIControlElementalBoxReturn(builder);
	}

	public static void StartIControlElementalBoxReturn(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EControlElementalBoxType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddReturnBeforeMoveSeq(FlatBufferBuilder builder, StringOffset returnBeforeMoveSeqOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, returnBeforeMoveSeqOffset.Value, 0);
	}

	public static Offset<IControlElementalBoxReturn> EndIControlElementalBoxReturn(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IControlElementalBoxReturn>(builder.EndTable());
	}

	public IControlElementalBoxReturnT UnPack()
	{
		IControlElementalBoxReturnT controlElementalBoxReturnT = new IControlElementalBoxReturnT();
		UnPackTo(controlElementalBoxReturnT);
		return controlElementalBoxReturnT;
	}

	public void UnPackTo(IControlElementalBoxReturnT _o)
	{
		_o.Type = Type;
		_o.ReturnBeforeMoveSeq = ReturnBeforeMoveSeq;
	}

	public static Offset<IControlElementalBoxReturn> Pack(FlatBufferBuilder builder, IControlElementalBoxReturnT _o)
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
		StringOffset returnBeforeMoveSeqOffset = ((_o.ReturnBeforeMoveSeq == null) ? default(StringOffset) : builder.CreateString(_o.ReturnBeforeMoveSeq));
		return CreateIControlElementalBoxReturn(builder, _o.Type, returnBeforeMoveSeqOffset);
	}
}
