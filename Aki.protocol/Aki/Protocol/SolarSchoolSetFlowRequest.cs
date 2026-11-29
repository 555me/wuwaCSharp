using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.SolarSchoolSetFlowRequest)]
public sealed class SolarSchoolSetFlowRequest : IMessage<SolarSchoolSetFlowRequest>, IMessage, IEquatable<SolarSchoolSetFlowRequest>, IDeepCloneable<SolarSchoolSetFlowRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int SolarSchoolFlowIdFieldNumber = 13;

	private int solarSchoolFlowId_;

	public const int ReadPlotFieldNumber = 15;

	private static readonly FieldCodec<int> _repeated_readPlot_codec = FieldCodec.ForInt32(122u);

	private readonly RepeatedField<int> readPlot_ = new RepeatedField<int>();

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
	public RepeatedField<int> ReadPlot => readPlot_;

	public static SolarSchoolSetFlowRequest Create()
	{
		return new SolarSchoolSetFlowRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SolarSchoolSetFlowRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SolarSchoolSetFlowRequest(SolarSchoolSetFlowRequest other)
		: this()
	{
		solarSchoolFlowId_ = other.solarSchoolFlowId_;
		readPlot_ = other.readPlot_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SolarSchoolSetFlowRequest Clone()
	{
		return new SolarSchoolSetFlowRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as SolarSchoolSetFlowRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(SolarSchoolSetFlowRequest other)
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
		if (!readPlot_.Equals(other.readPlot_))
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
		num ^= ((object)readPlot_).GetHashCode();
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
			output.WriteRawTag((byte)104);
			output.WriteInt32(SolarSchoolFlowId);
		}
		readPlot_.WriteTo(ref output, _repeated_readPlot_codec);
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
		num += readPlot_.CalculateSize(_repeated_readPlot_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(SolarSchoolSetFlowRequest other)
	{
		if (other != null)
		{
			if (other.SolarSchoolFlowId != 0)
			{
				SolarSchoolFlowId = other.SolarSchoolFlowId;
			}
			readPlot_.Add((IEnumerable<int>)other.readPlot_);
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
			case 104u:
				SolarSchoolFlowId = input.ReadInt32();
				break;
			case 120u:
			case 122u:
				readPlot_.AddEntriesFrom(ref input, _repeated_readPlot_codec);
				break;
			}
		}
	}
}
