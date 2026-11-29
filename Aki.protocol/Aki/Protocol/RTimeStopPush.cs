using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.RTimeStopPush)]
public sealed class RTimeStopPush : IMessage<RTimeStopPush>, IMessage, IEquatable<RTimeStopPush>, IDeepCloneable<RTimeStopPush>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int IsStopCharacterFieldNumber = 4;

	private bool isStopCharacter_;

	public const int DurationFieldNumber = 11;

	private int duration_;

	public const int DilationFieldNumber = 5;

	private int dilation_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsStopCharacter
	{
		get
		{
			return isStopCharacter_;
		}
		set
		{
			isStopCharacter_ = value;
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

	public static RTimeStopPush Create()
	{
		return new RTimeStopPush();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RTimeStopPush()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RTimeStopPush(RTimeStopPush other)
		: this()
	{
		isStopCharacter_ = other.isStopCharacter_;
		duration_ = other.duration_;
		dilation_ = other.dilation_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RTimeStopPush Clone()
	{
		return new RTimeStopPush(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RTimeStopPush);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RTimeStopPush other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (IsStopCharacter != other.IsStopCharacter)
		{
			return false;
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
		if (IsStopCharacter)
		{
			num ^= IsStopCharacter.GetHashCode();
		}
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
		if (IsStopCharacter)
		{
			output.WriteRawTag((byte)32);
			output.WriteBool(IsStopCharacter);
		}
		if (Dilation != 0)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt32(Dilation);
		}
		if (Duration != 0)
		{
			output.WriteRawTag((byte)88);
			output.WriteInt32(Duration);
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
		if (IsStopCharacter)
		{
			num += 2;
		}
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
	public void MergeFrom(RTimeStopPush other)
	{
		if (other != null)
		{
			if (other.IsStopCharacter)
			{
				IsStopCharacter = other.IsStopCharacter;
			}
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
			case 32u:
				IsStopCharacter = input.ReadBool();
				break;
			case 40u:
				Dilation = input.ReadInt32();
				break;
			case 88u:
				Duration = input.ReadInt32();
				break;
			}
		}
	}
}
