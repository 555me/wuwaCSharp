using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using UnrealEngine;

namespace Aki.Protocol;

public sealed class Rotator : IRotator, IMessage<Rotator>, IMessage, IEquatable<Rotator>, IDeepCloneable<Rotator>, IBufferMessage
{
	private static readonly MessageParser<Rotator> _parser = new MessageParser<Rotator>((Func<Rotator>)(() => new Rotator()));

	private UnknownFieldSet _unknownFields;

	public const int PitchFieldNumber = 1;

	private float pitch_;

	public const int YawFieldNumber = 2;

	private float yaw_;

	public const int RollFieldNumber = 3;

	private float roll_;

	float IRotator.Pitch
	{
		get
		{
			return Pitch;
		}
		set
		{
			Pitch = value;
		}
	}

	float IRotator.Yaw
	{
		get
		{
			return Yaw;
		}
		set
		{
			Yaw = value;
		}
	}

	float IRotator.Roll
	{
		get
		{
			return Roll;
		}
		set
		{
			Roll = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<Rotator> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float Pitch
	{
		get
		{
			return pitch_;
		}
		set
		{
			pitch_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float Yaw
	{
		get
		{
			return yaw_;
		}
		set
		{
			yaw_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float Roll
	{
		get
		{
			return roll_;
		}
		set
		{
			roll_ = value;
		}
	}

	public static Rotator Create()
	{
		return new Rotator();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Rotator()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Rotator(Rotator other)
		: this()
	{
		pitch_ = other.pitch_;
		yaw_ = other.yaw_;
		roll_ = other.roll_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Rotator Clone()
	{
		return new Rotator(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as Rotator);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(Rotator other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(Pitch, other.Pitch))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(Yaw, other.Yaw))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(Roll, other.Roll))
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
		if (Pitch != 0f)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(Pitch);
		}
		if (Yaw != 0f)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(Yaw);
		}
		if (Roll != 0f)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(Roll);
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
		if (Pitch != 0f)
		{
			output.WriteRawTag((byte)13);
			output.WriteFloat(Pitch);
		}
		if (Yaw != 0f)
		{
			output.WriteRawTag((byte)21);
			output.WriteFloat(Yaw);
		}
		if (Roll != 0f)
		{
			output.WriteRawTag((byte)29);
			output.WriteFloat(Roll);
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
		if (Pitch != 0f)
		{
			num += 5;
		}
		if (Yaw != 0f)
		{
			num += 5;
		}
		if (Roll != 0f)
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
	public void MergeFrom(Rotator other)
	{
		if (other != null)
		{
			if (other.Pitch != 0f)
			{
				Pitch = other.Pitch;
			}
			if (other.Yaw != 0f)
			{
				Yaw = other.Yaw;
			}
			if (other.Roll != 0f)
			{
				Roll = other.Roll;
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
			case 13u:
				Pitch = input.ReadFloat();
				break;
			case 21u:
				Yaw = input.ReadFloat();
				break;
			case 29u:
				Roll = input.ReadFloat();
				break;
			}
		}
	}
}
