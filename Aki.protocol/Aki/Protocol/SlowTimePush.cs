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

	public const int FlagFieldNumber = 15;

	private bool flag_;

	public const int DilationFieldNumber = 14;

	private float dilation_;

	public const int DurationFieldNumber = 1;

	private int duration_;

	public const int ModeFieldNumber = 4;

	private ETimeStopMode mode_;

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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ETimeStopMode Mode
	{
		get
		{
			return mode_;
		}
		set
		{
			mode_ = value;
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
		mode_ = other.mode_;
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
		if (Mode != other.Mode)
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
		if (Mode != ETimeStopMode.None)
		{
			num ^= Mode.GetHashCode();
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
			output.WriteRawTag((byte)8);
			output.WriteInt32(Duration);
		}
		if (Mode != ETimeStopMode.None)
		{
			output.WriteRawTag((byte)32);
			output.WriteEnum((int)Mode);
		}
		if (Dilation != 0f)
		{
			output.WriteRawTag((byte)117);
			output.WriteFloat(Dilation);
		}
		if (Flag)
		{
			output.WriteRawTag((byte)120);
			output.WriteBool(Flag);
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
		if (Mode != ETimeStopMode.None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Mode);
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
			if (other.Mode != ETimeStopMode.None)
			{
				Mode = other.Mode;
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
				Duration = input.ReadInt32();
				break;
			case 32u:
				Mode = (ETimeStopMode)input.ReadEnum();
				break;
			case 117u:
				Dilation = input.ReadFloat();
				break;
			case 120u:
				Flag = input.ReadBool();
				break;
			}
		}
	}
}
