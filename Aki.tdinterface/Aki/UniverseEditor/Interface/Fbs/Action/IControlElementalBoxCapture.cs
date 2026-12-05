using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IControlElementalBoxCapture : IFlatbufferObject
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

	public string CaptureCompleteSeq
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

	public static IControlElementalBoxCapture GetRootAsIControlElementalBoxCapture(ByteBuffer _bb)
	{
		return GetRootAsIControlElementalBoxCapture(_bb, default);
	}

	public static IControlElementalBoxCapture GetRootAsIControlElementalBoxCapture(ByteBuffer _bb, IControlElementalBoxCapture obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IControlElementalBoxCapture __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetCaptureCompleteSeqBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetCaptureCompleteSeqArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public static Offset<IControlElementalBoxCapture> CreateIControlElementalBoxCapture(FlatBufferBuilder builder, EControlElementalBoxType Type = EControlElementalBoxType.Capture, StringOffset CaptureCompleteSeqOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddCaptureCompleteSeq(builder, CaptureCompleteSeqOffset);
		AddType(builder, Type);
		return EndIControlElementalBoxCapture(builder);
	}

	public static void StartIControlElementalBoxCapture(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EControlElementalBoxType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddCaptureCompleteSeq(FlatBufferBuilder builder, StringOffset captureCompleteSeqOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, captureCompleteSeqOffset.Value, 0);
	}

	public static Offset<IControlElementalBoxCapture> EndIControlElementalBoxCapture(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IControlElementalBoxCapture>(builder.EndTable());
	}

	public IControlElementalBoxCaptureT UnPack()
	{
		IControlElementalBoxCaptureT controlElementalBoxCaptureT = new IControlElementalBoxCaptureT();
		UnPackTo(controlElementalBoxCaptureT);
		return controlElementalBoxCaptureT;
	}

	public void UnPackTo(IControlElementalBoxCaptureT _o)
	{
		_o.Type = Type;
		_o.CaptureCompleteSeq = CaptureCompleteSeq;
	}

	public static Offset<IControlElementalBoxCapture> Pack(FlatBufferBuilder builder, IControlElementalBoxCaptureT _o)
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
		StringOffset captureCompleteSeqOffset = ((_o.CaptureCompleteSeq == null) ? default(StringOffset) : builder.CreateString(_o.CaptureCompleteSeq));
		return CreateIControlElementalBoxCapture(builder, _o.Type, captureCompleteSeqOffset);
	}
}
