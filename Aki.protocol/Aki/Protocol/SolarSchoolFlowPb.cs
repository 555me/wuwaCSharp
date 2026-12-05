using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class SolarSchoolFlowPb : IMessage<SolarSchoolFlowPb>, IMessage, IEquatable<SolarSchoolFlowPb>, IDeepCloneable<SolarSchoolFlowPb>, IBufferMessage
{
	private static readonly MessageParser<SolarSchoolFlowPb> _parser = new MessageParser<SolarSchoolFlowPb>((Func<SolarSchoolFlowPb>)(() => new SolarSchoolFlowPb()));

	private UnknownFieldSet _unknownFields;

	public const int SolarSchoolFlowIdFieldNumber = 1;

	private int solarSchoolFlowId_;

	public const int ReadPlotFlatBitFieldNumber = 3;

	private static readonly FieldCodec<long> _repeated_readPlotFlatBit_codec = FieldCodec.ForInt64(26u);

	private readonly RepeatedField<long> readPlotFlatBit_ = new RepeatedField<long>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<SolarSchoolFlowPb> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int SolarSchoolFlowId
	{
		get
		{
			return solarSchoolFlowId_;
		}
		set
		{
			solarSchoolFlowId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<long> ReadPlotFlatBit => readPlotFlatBit_;

	public static SolarSchoolFlowPb Create()
	{
		return new SolarSchoolFlowPb();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SolarSchoolFlowPb()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SolarSchoolFlowPb(SolarSchoolFlowPb other)
		: this()
	{
		solarSchoolFlowId_ = other.solarSchoolFlowId_;
		readPlotFlatBit_ = other.readPlotFlatBit_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SolarSchoolFlowPb Clone()
	{
		return new SolarSchoolFlowPb(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as SolarSchoolFlowPb);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(SolarSchoolFlowPb other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (SolarSchoolFlowId != other.SolarSchoolFlowId)
		{
			return false;
		}
		if (!readPlotFlatBit_.Equals(other.readPlotFlatBit_))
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
		if (SolarSchoolFlowId != 0)
		{
			num ^= SolarSchoolFlowId.GetHashCode();
		}
		num ^= ((object)readPlotFlatBit_).GetHashCode();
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
		if (SolarSchoolFlowId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(SolarSchoolFlowId);
		}
		readPlotFlatBit_.WriteTo(ref output, _repeated_readPlotFlatBit_codec);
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
		if (SolarSchoolFlowId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SolarSchoolFlowId);
		}
		num += readPlotFlatBit_.CalculateSize(_repeated_readPlotFlatBit_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(SolarSchoolFlowPb other)
	{
		if (other != null)
		{
			if (other.SolarSchoolFlowId != 0)
			{
				SolarSchoolFlowId = other.SolarSchoolFlowId;
			}
			readPlotFlatBit_.Add((IEnumerable<long>)other.readPlotFlatBit_);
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
				SolarSchoolFlowId = input.ReadInt32();
				break;
			case 24u:
			case 26u:
				readPlotFlatBit_.AddEntriesFrom(ref input, _repeated_readPlotFlatBit_codec);
				break;
			}
		}
	}
}
