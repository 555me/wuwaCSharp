using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class MechaZonePaintPb : IMessage<MechaZonePaintPb>, IMessage, IEquatable<MechaZonePaintPb>, IDeepCloneable<MechaZonePaintPb>, IBufferMessage
{
	private static readonly MessageParser<MechaZonePaintPb> _parser = new MessageParser<MechaZonePaintPb>((Func<MechaZonePaintPb>)(() => new MechaZonePaintPb()));

	private UnknownFieldSet _unknownFields;

	public const int PartIdFieldNumber = 1;

	private int partId_;

	public const int ColorIdFieldNumber = 2;

	private int colorId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<MechaZonePaintPb> Parser => _parser;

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
	public int ColorId
	{
		get
		{
			return colorId_;
		}
		set
		{
			colorId_ = value;
		}
	}

	public static MechaZonePaintPb Create()
	{
		return new MechaZonePaintPb();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MechaZonePaintPb()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MechaZonePaintPb(MechaZonePaintPb other)
		: this()
	{
		partId_ = other.partId_;
		colorId_ = other.colorId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MechaZonePaintPb Clone()
	{
		return new MechaZonePaintPb(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as MechaZonePaintPb);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MechaZonePaintPb other)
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
		if (ColorId != other.ColorId)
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
		if (ColorId != 0)
		{
			num ^= ColorId.GetHashCode();
		}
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
		if (ColorId != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(ColorId);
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
		if (ColorId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ColorId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(MechaZonePaintPb other)
	{
		if (other != null)
		{
			if (other.PartId != 0)
			{
				PartId = other.PartId;
			}
			if (other.ColorId != 0)
			{
				ColorId = other.ColorId;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
		}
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
			case 16u:
				ColorId = input.ReadInt32();
				break;
			}
		}
	}
}
