using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class RacingBetsChangeHighData : IMessage<RacingBetsChangeHighData>, IMessage, IEquatable<RacingBetsChangeHighData>, IDeepCloneable<RacingBetsChangeHighData>, IBufferMessage
{
	private static readonly MessageParser<RacingBetsChangeHighData> _parser = new MessageParser<RacingBetsChangeHighData>((Func<RacingBetsChangeHighData>)(() => new RacingBetsChangeHighData()));

	private UnknownFieldSet _unknownFields;

	public const int DangoIdFieldNumber = 1;

	private int dangoId_;

	public const int HighFieldNumber = 2;

	private int high_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<RacingBetsChangeHighData> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int DangoId
	{
		get
		{
			return dangoId_;
		}
		set
		{
			dangoId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int High
	{
		get
		{
			return high_;
		}
		set
		{
			high_ = value;
		}
	}

	public static RacingBetsChangeHighData Create()
	{
		return new RacingBetsChangeHighData();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RacingBetsChangeHighData()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RacingBetsChangeHighData(RacingBetsChangeHighData other)
		: this()
	{
		dangoId_ = other.dangoId_;
		high_ = other.high_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RacingBetsChangeHighData Clone()
	{
		return new RacingBetsChangeHighData(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RacingBetsChangeHighData);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RacingBetsChangeHighData other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (DangoId != other.DangoId)
		{
			return false;
		}
		if (High != other.High)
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
		if (DangoId != 0)
		{
			num ^= DangoId.GetHashCode();
		}
		if (High != 0)
		{
			num ^= High.GetHashCode();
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
		if (DangoId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(DangoId);
		}
		if (High != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(High);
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
		if (DangoId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DangoId);
		}
		if (High != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(High);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RacingBetsChangeHighData other)
	{
		if (other != null)
		{
			if (other.DangoId != 0)
			{
				DangoId = other.DangoId;
			}
			if (other.High != 0)
			{
				High = other.High;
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
				DangoId = input.ReadInt32();
				break;
			case 16u:
				High = input.ReadInt32();
				break;
			}
		}
	}
}
