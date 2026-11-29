using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class MechaPartPaintPb : IMessage<MechaPartPaintPb>, IMessage, IEquatable<MechaPartPaintPb>, IDeepCloneable<MechaPartPaintPb>, IBufferMessage
{
	public enum PaintOneofCase
	{
		None = 0,
		Dye = 4,
		Chroma = 5
	}

	private static readonly MessageParser<MechaPartPaintPb> _parser = new MessageParser<MechaPartPaintPb>((Func<MechaPartPaintPb>)(() => new MechaPartPaintPb()));

	private UnknownFieldSet _unknownFields;

	public const int PartIdFieldNumber = 1;

	private int partId_;

	public const int DyeFieldNumber = 4;

	public const int ChromaFieldNumber = 5;

	private object paint_;

	private PaintOneofCase paintCase_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<MechaPartPaintPb> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int PartId
	{
		get
		{
			return partId_;
		}
		set
		{
			partId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MechaDyePaintPb Dye
	{
		get
		{
			if (paintCase_ != PaintOneofCase.Dye)
			{
				return null;
			}
			return (MechaDyePaintPb)paint_;
		}
		set
		{
			paint_ = value;
			paintCase_ = ((value != null) ? PaintOneofCase.Dye : PaintOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MechaChromaPaintPb Chroma
	{
		get
		{
			if (paintCase_ != PaintOneofCase.Chroma)
			{
				return null;
			}
			return (MechaChromaPaintPb)paint_;
		}
		set
		{
			paint_ = value;
			paintCase_ = ((value != null) ? PaintOneofCase.Chroma : PaintOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PaintOneofCase PaintCase => paintCase_;

	public static MechaPartPaintPb Create()
	{
		return new MechaPartPaintPb();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MechaPartPaintPb()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MechaPartPaintPb(MechaPartPaintPb other)
		: this()
	{
		partId_ = other.partId_;
		switch (other.PaintCase)
		{
		case PaintOneofCase.Dye:
			Dye = other.Dye.Clone();
			break;
		case PaintOneofCase.Chroma:
			Chroma = other.Chroma.Clone();
			break;
		}
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MechaPartPaintPb Clone()
	{
		return new MechaPartPaintPb(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearPaint()
	{
		paintCase_ = PaintOneofCase.None;
		paint_ = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as MechaPartPaintPb);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MechaPartPaintPb other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (PartId != other.PartId)
		{
			return false;
		}
		if (!object.Equals(Dye, other.Dye))
		{
			return false;
		}
		if (!object.Equals(Chroma, other.Chroma))
		{
			return false;
		}
		if (PaintCase != other.PaintCase)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (PartId != 0)
		{
			num ^= PartId.GetHashCode();
		}
		if (paintCase_ == PaintOneofCase.Dye)
		{
			num ^= Dye.GetHashCode();
		}
		if (paintCase_ == PaintOneofCase.Chroma)
		{
			num ^= Chroma.GetHashCode();
		}
		num ^= (int)paintCase_;
		if (_unknownFields != null)
		{
			num ^= ((object)_unknownFields).GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return GetType().Name;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream output)
	{
		output.WriteRawMessage((IMessage)(object)this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext output)
	{
		if (PartId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(PartId);
		}
		if (paintCase_ == PaintOneofCase.Dye)
		{
			output.WriteRawTag((byte)34);
			output.WriteMessage((IMessage)(object)Dye);
		}
		if (paintCase_ == PaintOneofCase.Chroma)
		{
			output.WriteRawTag((byte)42);
			output.WriteMessage((IMessage)(object)Chroma);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(ref output);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (PartId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PartId);
		}
		if (paintCase_ == PaintOneofCase.Dye)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Dye);
		}
		if (paintCase_ == PaintOneofCase.Chroma)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Chroma);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(MechaPartPaintPb other)
	{
		if (other == null)
		{
			return;
		}
		if (other.PartId != 0)
		{
			PartId = other.PartId;
		}
		switch (other.PaintCase)
		{
		case PaintOneofCase.Dye:
			if (Dye == null)
			{
				Dye = new MechaDyePaintPb();
			}
			Dye.MergeFrom(other.Dye);
			break;
		case PaintOneofCase.Chroma:
			if (Chroma == null)
			{
				Chroma = new MechaChromaPaintPb();
			}
			Chroma.MergeFrom(other.Chroma);
			break;
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream input)
	{
		input.ReadRawMessage((IMessage)(object)this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalMergeFrom(ref ParseContext input)
	{
		uint num;
		while ((num = input.ReadTag()) != 0 && (num & 7) != 4)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
				break;
			case 8u:
				PartId = input.ReadInt32();
				break;
			case 34u:
			{
				MechaDyePaintPb mechaDyePaintPb = new MechaDyePaintPb();
				if (paintCase_ == PaintOneofCase.Dye)
				{
					mechaDyePaintPb.MergeFrom(Dye);
				}
				input.ReadMessage((IMessage)(object)mechaDyePaintPb);
				Dye = mechaDyePaintPb;
				break;
			}
			case 42u:
			{
				MechaChromaPaintPb mechaChromaPaintPb = new MechaChromaPaintPb();
				if (paintCase_ == PaintOneofCase.Chroma)
				{
					mechaChromaPaintPb.MergeFrom(Chroma);
				}
				input.ReadMessage((IMessage)(object)mechaChromaPaintPb);
				Chroma = mechaChromaPaintPb;
				break;
			}
			}
		}
	}
}
