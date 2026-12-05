using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.BuffStackCountNotify)]
public sealed class BuffStackCountNotify : IMessage<BuffStackCountNotify>, IMessage, IEquatable<BuffStackCountNotify>, IDeepCloneable<BuffStackCountNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int HandleIdFieldNumber = 5;

	private int handleId_;

	public const int NewStackCountFieldNumber = 6;

	private int newStackCount_;

	public const int DurationFieldNumber = 13;

	private static readonly float DurationDefaultValue;

	private float duration_;

	public const int LeftDurationFieldNumber = 2;

	private static readonly float LeftDurationDefaultValue;

	private float leftDuration_;

	public const int InstigatorIdFieldNumber = 10;

	private long instigatorId_;

	public const int NotRefreshDurationFieldNumber = 7;

	private bool notRefreshDuration_;

	public const int NotRefreshPeriodFieldNumber = 15;

	private bool notRefreshPeriod_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int HandleId
	{
		get
		{
			return handleId_;
		}
		set
		{
			handleId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int NewStackCount
	{
		get
		{
			return newStackCount_;
		}
		set
		{
			newStackCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float Duration
	{
		get
		{
			if ((_hasBits0 & 2) != 0)
			{
				return duration_;
			}
			return DurationDefaultValue;
		}
		set
		{
			_hasBits0 |= 2;
			duration_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasDuration => (_hasBits0 & 2) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float LeftDuration
	{
		get
		{
			if ((_hasBits0 & 1) != 0)
			{
				return leftDuration_;
			}
			return LeftDurationDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			leftDuration_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasLeftDuration => (_hasBits0 & 1) != 0;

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
	public bool NotRefreshDuration
	{
		get
		{
			return notRefreshDuration_;
		}
		set
		{
			notRefreshDuration_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool NotRefreshPeriod
	{
		get
		{
			return notRefreshPeriod_;
		}
		set
		{
			notRefreshPeriod_ = value;
		}
	}

	public static BuffStackCountNotify Create()
	{
		return new BuffStackCountNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BuffStackCountNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BuffStackCountNotify(BuffStackCountNotify other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		handleId_ = other.handleId_;
		newStackCount_ = other.newStackCount_;
		duration_ = other.duration_;
		leftDuration_ = other.leftDuration_;
		instigatorId_ = other.instigatorId_;
		notRefreshDuration_ = other.notRefreshDuration_;
		notRefreshPeriod_ = other.notRefreshPeriod_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BuffStackCountNotify Clone()
	{
		return new BuffStackCountNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearDuration()
	{
		_hasBits0 &= -3;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearLeftDuration()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as BuffStackCountNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(BuffStackCountNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (HandleId != other.HandleId)
		{
			return false;
		}
		if (NewStackCount != other.NewStackCount)
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(Duration, other.Duration))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(LeftDuration, other.LeftDuration))
		{
			return false;
		}
		if (InstigatorId != other.InstigatorId)
		{
			return false;
		}
		if (NotRefreshDuration != other.NotRefreshDuration)
		{
			return false;
		}
		if (NotRefreshPeriod != other.NotRefreshPeriod)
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
		if (HandleId != 0)
		{
			num ^= HandleId.GetHashCode();
		}
		if (NewStackCount != 0)
		{
			num ^= NewStackCount.GetHashCode();
		}
		if (HasDuration)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(Duration);
		}
		if (HasLeftDuration)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(LeftDuration);
		}
		if (InstigatorId != 0L)
		{
			num ^= InstigatorId.GetHashCode();
		}
		if (NotRefreshDuration)
		{
			num ^= NotRefreshDuration.GetHashCode();
		}
		if (NotRefreshPeriod)
		{
			num ^= NotRefreshPeriod.GetHashCode();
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
		if (HasLeftDuration)
		{
			output.WriteRawTag((byte)21);
			output.WriteFloat(LeftDuration);
		}
		if (HandleId != 0)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt32(HandleId);
		}
		if (NewStackCount != 0)
		{
			output.WriteRawTag((byte)48);
			output.WriteInt32(NewStackCount);
		}
		if (NotRefreshDuration)
		{
			output.WriteRawTag((byte)56);
			output.WriteBool(NotRefreshDuration);
		}
		if (InstigatorId != 0L)
		{
			output.WriteRawTag((byte)80);
			output.WriteInt64(InstigatorId);
		}
		if (HasDuration)
		{
			output.WriteRawTag((byte)109);
			output.WriteFloat(Duration);
		}
		if (NotRefreshPeriod)
		{
			output.WriteRawTag((byte)120);
			output.WriteBool(NotRefreshPeriod);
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
		if (HandleId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(HandleId);
		}
		if (NewStackCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NewStackCount);
		}
		if (HasDuration)
		{
			num += 5;
		}
		if (HasLeftDuration)
		{
			num += 5;
		}
		if (InstigatorId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(InstigatorId);
		}
		if (NotRefreshDuration)
		{
			num += 2;
		}
		if (NotRefreshPeriod)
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
	public void MergeFrom(BuffStackCountNotify other)
	{
		if (other != null)
		{
			if (other.HandleId != 0)
			{
				HandleId = other.HandleId;
			}
			if (other.NewStackCount != 0)
			{
				NewStackCount = other.NewStackCount;
			}
			if (other.HasDuration)
			{
				Duration = other.Duration;
			}
			if (other.HasLeftDuration)
			{
				LeftDuration = other.LeftDuration;
			}
			if (other.InstigatorId != 0L)
			{
				InstigatorId = other.InstigatorId;
			}
			if (other.NotRefreshDuration)
			{
				NotRefreshDuration = other.NotRefreshDuration;
			}
			if (other.NotRefreshPeriod)
			{
				NotRefreshPeriod = other.NotRefreshPeriod;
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
			case 21u:
				LeftDuration = input.ReadFloat();
				break;
			case 40u:
				HandleId = input.ReadInt32();
				break;
			case 48u:
				NewStackCount = input.ReadInt32();
				break;
			case 56u:
				NotRefreshDuration = input.ReadBool();
				break;
			case 80u:
				InstigatorId = input.ReadInt64();
				break;
			case 109u:
				Duration = input.ReadFloat();
				break;
			case 120u:
				NotRefreshPeriod = input.ReadBool();
				break;
			}
		}
	}
}
