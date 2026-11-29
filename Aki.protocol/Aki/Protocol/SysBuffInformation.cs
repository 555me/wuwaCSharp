using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class SysBuffInformation : IMessage<SysBuffInformation>, IMessage, IEquatable<SysBuffInformation>, IDeepCloneable<SysBuffInformation>, IBufferMessage
{
	private static readonly MessageParser<SysBuffInformation> _parser = new MessageParser<SysBuffInformation>((Func<SysBuffInformation>)(() => new SysBuffInformation()));

	private UnknownFieldSet _unknownFields;

	public const int ServerIdFieldNumber = 1;

	private int serverId_;

	public const int BuffIdFieldNumber = 2;

	private long buffId_;

	public const int LevelFieldNumber = 3;

	private int level_;

	public const int MessageIdFieldNumber = 4;

	private long messageId_;

	public const int InstigatorIdFieldNumber = 5;

	private long instigatorId_;

	public const int DurationFieldNumber = 6;

	private float duration_;

	public const int StackCountFieldNumber = 7;

	private int stackCount_;

	public const int ApplyTypeFieldNumber = 8;

	private ApplyGEType applyType_;

	public const int IsIterableFieldNumber = 9;

	private bool isIterable_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<SysBuffInformation> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ServerId
	{
		get
		{
			return serverId_;
		}
		set
		{
			serverId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long BuffId
	{
		get
		{
			return buffId_;
		}
		set
		{
			buffId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Level
	{
		get
		{
			return level_;
		}
		set
		{
			level_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long MessageId
	{
		get
		{
			return messageId_;
		}
		set
		{
			messageId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long InstigatorId
	{
		get
		{
			return instigatorId_;
		}
		set
		{
			instigatorId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float Duration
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
	public int StackCount
	{
		get
		{
			return stackCount_;
		}
		set
		{
			stackCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ApplyGEType ApplyType
	{
		get
		{
			return applyType_;
		}
		set
		{
			applyType_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsIterable
	{
		get
		{
			return isIterable_;
		}
		set
		{
			isIterable_ = value;
		}
	}

	public static SysBuffInformation Create()
	{
		return new SysBuffInformation();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SysBuffInformation()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SysBuffInformation(SysBuffInformation other)
		: this()
	{
		serverId_ = other.serverId_;
		buffId_ = other.buffId_;
		level_ = other.level_;
		messageId_ = other.messageId_;
		instigatorId_ = other.instigatorId_;
		duration_ = other.duration_;
		stackCount_ = other.stackCount_;
		applyType_ = other.applyType_;
		isIterable_ = other.isIterable_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SysBuffInformation Clone()
	{
		return new SysBuffInformation(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as SysBuffInformation);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(SysBuffInformation other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ServerId != other.ServerId)
		{
			return false;
		}
		if (BuffId != other.BuffId)
		{
			return false;
		}
		if (Level != other.Level)
		{
			return false;
		}
		if (MessageId != other.MessageId)
		{
			return false;
		}
		if (InstigatorId != other.InstigatorId)
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(Duration, other.Duration))
		{
			return false;
		}
		if (StackCount != other.StackCount)
		{
			return false;
		}
		if (ApplyType != other.ApplyType)
		{
			return false;
		}
		if (IsIterable != other.IsIterable)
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
		if (ServerId != 0)
		{
			num ^= ServerId.GetHashCode();
		}
		if (BuffId != 0L)
		{
			num ^= BuffId.GetHashCode();
		}
		if (Level != 0)
		{
			num ^= Level.GetHashCode();
		}
		if (MessageId != 0L)
		{
			num ^= MessageId.GetHashCode();
		}
		if (InstigatorId != 0L)
		{
			num ^= InstigatorId.GetHashCode();
		}
		if (Duration != 0f)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(Duration);
		}
		if (StackCount != 0)
		{
			num ^= StackCount.GetHashCode();
		}
		if (ApplyType != ApplyGEType.Common)
		{
			num ^= ApplyType.GetHashCode();
		}
		if (IsIterable)
		{
			num ^= IsIterable.GetHashCode();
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
		if (ServerId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(ServerId);
		}
		if (BuffId != 0L)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt64(BuffId);
		}
		if (Level != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(Level);
		}
		if (MessageId != 0L)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt64(MessageId);
		}
		if (InstigatorId != 0L)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt64(InstigatorId);
		}
		if (Duration != 0f)
		{
			output.WriteRawTag((byte)53);
			output.WriteFloat(Duration);
		}
		if (StackCount != 0)
		{
			output.WriteRawTag((byte)56);
			output.WriteInt32(StackCount);
		}
		if (ApplyType != ApplyGEType.Common)
		{
			output.WriteRawTag((byte)64);
			output.WriteEnum((int)ApplyType);
		}
		if (IsIterable)
		{
			output.WriteRawTag((byte)72);
			output.WriteBool(IsIterable);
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
		if (ServerId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ServerId);
		}
		if (BuffId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(BuffId);
		}
		if (Level != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Level);
		}
		if (MessageId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(MessageId);
		}
		if (InstigatorId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(InstigatorId);
		}
		if (Duration != 0f)
		{
			num += 5;
		}
		if (StackCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(StackCount);
		}
		if (ApplyType != ApplyGEType.Common)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)ApplyType);
		}
		if (IsIterable)
		{
			num += 2;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(SysBuffInformation other)
	{
		if (other != null)
		{
			if (other.ServerId != 0)
			{
				ServerId = other.ServerId;
			}
			if (other.BuffId != 0L)
			{
				BuffId = other.BuffId;
			}
			if (other.Level != 0)
			{
				Level = other.Level;
			}
			if (other.MessageId != 0L)
			{
				MessageId = other.MessageId;
			}
			if (other.InstigatorId != 0L)
			{
				InstigatorId = other.InstigatorId;
			}
			if (other.Duration != 0f)
			{
				Duration = other.Duration;
			}
			if (other.StackCount != 0)
			{
				StackCount = other.StackCount;
			}
			if (other.ApplyType != ApplyGEType.Common)
			{
				ApplyType = other.ApplyType;
			}
			if (other.IsIterable)
			{
				IsIterable = other.IsIterable;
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
				ServerId = input.ReadInt32();
				break;
			case 16u:
				BuffId = input.ReadInt64();
				break;
			case 24u:
				Level = input.ReadInt32();
				break;
			case 32u:
				MessageId = input.ReadInt64();
				break;
			case 40u:
				InstigatorId = input.ReadInt64();
				break;
			case 53u:
				Duration = input.ReadFloat();
				break;
			case 56u:
				StackCount = input.ReadInt32();
				break;
			case 64u:
				ApplyType = (ApplyGEType)input.ReadEnum();
				break;
			case 72u:
				IsIterable = input.ReadBool();
				break;
			}
		}
	}
}
