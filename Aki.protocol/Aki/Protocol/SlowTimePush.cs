using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.SlowTimePush)]
public sealed class SlowTimePush : IMessage<SlowTimePush>, IMessage, IEquatable<SlowTimePush>, IDeepCloneable<SlowTimePush>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int FlagFieldNumber = 9;

	private bool flag_;

	public const int DilationFieldNumber = 14;

	private float dilation_;

	public const int DurationFieldNumber = 3;

	private int duration_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Flag
	{
		get
		{
			return flag_;
		}
		set
		{
			flag_ = value;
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

	public static SlowTimePush Create()
	{
		return new SlowTimePush();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SlowTimePush()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SlowTimePush(SlowTimePush other)
		: this()
	{
		flag_ = other.flag_;
		dilation_ = other.dilation_;
		duration_ = other.duration_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SlowTimePush Clone()
	{
		return new SlowTimePush(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as SlowTimePush);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(SlowTimePush other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Flag != other.Flag)
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(Dilation, other.Dilation))
		{
			return false;
		}
		if (Duration != other.Duration)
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
		if (Flag)
		{
			num ^= Flag.GetHashCode();
		}
		if (Dilation != 0f)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(Dilation);
		}
		if (Duration != 0)
		{
			num ^= Duration.GetHashCode();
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
			output.WriteRawTag((byte)24);
			output.WriteInt32(Duration);
		}
		if (Flag)
		{
			output.WriteRawTag((byte)72);
			output.WriteBool(Flag);
		}
		if (Dilation != 0f)
		{
			output.WriteRawTag((byte)117);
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
		if (Flag)
		{
			num += 2;
		}
		if (Dilation != 0f)
		{
			num += 5;
		}
		if (Duration != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Duration);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(SlowTimePush other)
	{
		if (other != null)
		{
			if (other.Flag)
			{
				Flag = other.Flag;
			}
			if (other.Dilation != 0f)
			{
				Dilation = other.Dilation;
			}
			if (other.Duration != 0)
			{
				Duration = other.Duration;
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
			case 24u:
				Duration = input.ReadInt32();
				break;
			case 72u:
				Flag = input.ReadBool();
				break;
			case 117u:
				Dilation = input.ReadFloat();
				break;
			}
		}
	}
}
