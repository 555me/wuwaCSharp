using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.RTimeStopAnimPush)]
public sealed class RTimeStopAnimPush : IMessage<RTimeStopAnimPush>, IMessage, IEquatable<RTimeStopAnimPush>, IDeepCloneable<RTimeStopAnimPush>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int DurationFieldNumber = 6;

	private int duration_;

	public const int DilationFieldNumber = 14;

	private int dilation_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Duration
	{
		get
		{
			return duration_;
		}
		set
		{
			duration_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Dilation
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

	public static RTimeStopAnimPush Create()
	{
		return new RTimeStopAnimPush();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RTimeStopAnimPush()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RTimeStopAnimPush(RTimeStopAnimPush other)
		: this()
	{
		duration_ = other.duration_;
		dilation_ = other.dilation_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RTimeStopAnimPush Clone()
	{
		return new RTimeStopAnimPush(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RTimeStopAnimPush);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RTimeStopAnimPush other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Duration != other.Duration)
		{
			return false;
		}
		if (Dilation != other.Dilation)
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
		if (Duration != 0)
		{
			num ^= Duration.GetHashCode();
		}
		if (Dilation != 0)
		{
			num ^= Dilation.GetHashCode();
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
		if (Duration != 0)
		{
			output.WriteRawTag((byte)48);
			output.WriteInt32(Duration);
		}
		if (Dilation != 0)
		{
			output.WriteRawTag((byte)112);
			output.WriteInt32(Dilation);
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
		if (Duration != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Duration);
		}
		if (Dilation != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Dilation);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RTimeStopAnimPush other)
	{
		if (other != null)
		{
			if (other.Duration != 0)
			{
				Duration = other.Duration;
			}
			if (other.Dilation != 0)
			{
				Dilation = other.Dilation;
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
			case 48u:
				Duration = input.ReadInt32();
				break;
			case 112u:
				Dilation = input.ReadInt32();
				break;
			}
		}
	}
}
