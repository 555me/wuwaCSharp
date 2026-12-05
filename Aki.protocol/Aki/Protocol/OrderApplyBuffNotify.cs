using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.OrderApplyBuffNotify)]
public sealed class OrderApplyBuffNotify : IMessage<OrderApplyBuffNotify>, IMessage, IEquatable<OrderApplyBuffNotify>, IDeepCloneable<OrderApplyBuffNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int IdFieldNumber = 3;

	private long id_;

	public const int LevelFieldNumber = 6;

	private int level_;

	public const int InstigatorIdFieldNumber = 14;

	private long instigatorId_;

	public const int ApplyTypeFieldNumber = 4;

	private ApplyGEType applyType_;

	public const int DurationFieldNumber = 12;

	private static readonly float DurationDefaultValue;

	private float duration_;

	public const int ServerIdFieldNumber = 11;

	private int serverId_;

	public const int StackCountFieldNumber = 13;

	private int stackCount_;

	public const int IsIterableFieldNumber = 9;

	private bool isIterable_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long Id
	{
		get
		{
			return id_;
		}
		set
		{
			id_ = value;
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
	public float Duration
	{
		get
		{
			if ((_hasBits0 & 1) != 0)
			{
				return duration_;
			}
			return DurationDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			duration_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasDuration => (_hasBits0 & 1) != 0;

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

	public static OrderApplyBuffNotify Create()
	{
		return new OrderApplyBuffNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OrderApplyBuffNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OrderApplyBuffNotify(OrderApplyBuffNotify other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		id_ = other.id_;
		level_ = other.level_;
		instigatorId_ = other.instigatorId_;
		applyType_ = other.applyType_;
		duration_ = other.duration_;
		serverId_ = other.serverId_;
		stackCount_ = other.stackCount_;
		isIterable_ = other.isIterable_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OrderApplyBuffNotify Clone()
	{
		return new OrderApplyBuffNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearDuration()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as OrderApplyBuffNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(OrderApplyBuffNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Id != other.Id)
		{
			return false;
		}
		if (Level != other.Level)
		{
			return false;
		}
		if (InstigatorId != other.InstigatorId)
		{
			return false;
		}
		if (ApplyType != other.ApplyType)
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(Duration, other.Duration))
		{
			return false;
		}
		if (ServerId != other.ServerId)
		{
			return false;
		}
		if (StackCount != other.StackCount)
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
		if (Id != 0L)
		{
			num ^= Id.GetHashCode();
		}
		if (Level != 0)
		{
			num ^= Level.GetHashCode();
		}
		if (InstigatorId != 0L)
		{
			num ^= InstigatorId.GetHashCode();
		}
		if (ApplyType != ApplyGEType.Common)
		{
			num ^= ApplyType.GetHashCode();
		}
		if (HasDuration)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(Duration);
		}
		if (ServerId != 0)
		{
			num ^= ServerId.GetHashCode();
		}
		if (StackCount != 0)
		{
			num ^= StackCount.GetHashCode();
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
		if (Id != 0L)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt64(Id);
		}
		if (ApplyType != ApplyGEType.Common)
		{
			output.WriteRawTag((byte)32);
			output.WriteEnum((int)ApplyType);
		}
		if (Level != 0)
		{
			output.WriteRawTag((byte)48);
			output.WriteInt32(Level);
		}
		if (IsIterable)
		{
			output.WriteRawTag((byte)72);
			output.WriteBool(IsIterable);
		}
		if (ServerId != 0)
		{
			output.WriteRawTag((byte)88);
			output.WriteInt32(ServerId);
		}
		if (HasDuration)
		{
			output.WriteRawTag((byte)101);
			output.WriteFloat(Duration);
		}
		if (StackCount != 0)
		{
			output.WriteRawTag((byte)104);
			output.WriteInt32(StackCount);
		}
		if (InstigatorId != 0L)
		{
			output.WriteRawTag((byte)112);
			output.WriteInt64(InstigatorId);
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
		if (Id != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(Id);
		}
		if (Level != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Level);
		}
		if (InstigatorId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(InstigatorId);
		}
		if (ApplyType != ApplyGEType.Common)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)ApplyType);
		}
		if (HasDuration)
		{
			num += 5;
		}
		if (ServerId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ServerId);
		}
		if (StackCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(StackCount);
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
	public void MergeFrom(OrderApplyBuffNotify other)
	{
		if (other != null)
		{
			if (other.Id != 0L)
			{
				Id = other.Id;
			}
			if (other.Level != 0)
			{
				Level = other.Level;
			}
			if (other.InstigatorId != 0L)
			{
				InstigatorId = other.InstigatorId;
			}
			if (other.ApplyType != ApplyGEType.Common)
			{
				ApplyType = other.ApplyType;
			}
			if (other.HasDuration)
			{
				Duration = other.Duration;
			}
			if (other.ServerId != 0)
			{
				ServerId = other.ServerId;
			}
			if (other.StackCount != 0)
			{
				StackCount = other.StackCount;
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
			case 24u:
				Id = input.ReadInt64();
				break;
			case 32u:
				ApplyType = (ApplyGEType)input.ReadEnum();
				break;
			case 48u:
				Level = input.ReadInt32();
				break;
			case 72u:
				IsIterable = input.ReadBool();
				break;
			case 88u:
				ServerId = input.ReadInt32();
				break;
			case 101u:
				Duration = input.ReadFloat();
				break;
			case 104u:
				StackCount = input.ReadInt32();
				break;
			case 112u:
				InstigatorId = input.ReadInt64();
				break;
			}
		}
	}
}
