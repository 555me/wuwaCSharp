using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.TimeCheckRequest)]
public sealed class TimeCheckRequest : IMessage<TimeCheckRequest>, IMessage, IEquatable<TimeCheckRequest>, IDeepCloneable<TimeCheckRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ClientTimeFieldNumber = 8;

	private long clientTime_;

	public const int DilationFieldNumber = 15;

	private float dilation_;

	public const int RDilationFieldNumber = 7;

	private float rDilation_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long ClientTime
	{
		get
		{
			return clientTime_;
		}
		set
		{
			clientTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float Dilation
	{
		get
		{
			return dilation_;
		}
		set
		{
			dilation_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float RDilation
	{
		get
		{
			return rDilation_;
		}
		set
		{
			rDilation_ = value;
		}
	}

	public static TimeCheckRequest Create()
	{
		return new TimeCheckRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TimeCheckRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TimeCheckRequest(TimeCheckRequest other)
		: this()
	{
		clientTime_ = other.clientTime_;
		dilation_ = other.dilation_;
		rDilation_ = other.rDilation_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TimeCheckRequest Clone()
	{
		return new TimeCheckRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as TimeCheckRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(TimeCheckRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ClientTime != other.ClientTime)
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(Dilation, other.Dilation))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(RDilation, other.RDilation))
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
		if (ClientTime != 0L)
		{
			num ^= ClientTime.GetHashCode();
		}
		if (Dilation != 0f)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(Dilation);
		}
		if (RDilation != 0f)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(RDilation);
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
		if (RDilation != 0f)
		{
			output.WriteRawTag((byte)61);
			output.WriteFloat(RDilation);
		}
		if (ClientTime != 0L)
		{
			output.WriteRawTag((byte)64);
			output.WriteInt64(ClientTime);
		}
		if (Dilation != 0f)
		{
			output.WriteRawTag((byte)125);
			output.WriteFloat(Dilation);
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
		if (ClientTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(ClientTime);
		}
		if (Dilation != 0f)
		{
			num += 5;
		}
		if (RDilation != 0f)
		{
			num += 5;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(TimeCheckRequest other)
	{
		if (other != null)
		{
			if (other.ClientTime != 0L)
			{
				ClientTime = other.ClientTime;
			}
			if (other.Dilation != 0f)
			{
				Dilation = other.Dilation;
			}
			if (other.RDilation != 0f)
			{
				RDilation = other.RDilation;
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
			case 61u:
				RDilation = input.ReadFloat();
				break;
			case 64u:
				ClientTime = input.ReadInt64();
				break;
			case 125u:
				Dilation = input.ReadFloat();
				break;
			}
		}
	}
}
