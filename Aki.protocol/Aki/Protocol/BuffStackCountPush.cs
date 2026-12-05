using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.BuffStackCountPush)]
public sealed class BuffStackCountPush : IMessage<BuffStackCountPush>, IMessage, IEquatable<BuffStackCountPush>, IDeepCloneable<BuffStackCountPush>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int HandleIdFieldNumber = 9;

	private int handleId_;

	public const int NewStackCountFieldNumber = 8;

	private int newStackCount_;

	public const int IsPrematureRemovalFieldNumber = 2;

	private bool isPrematureRemoval_;

	public const int InstigatorIdFieldNumber = 10;

	private long instigatorId_;

	public const int NotRefreshDurationFieldNumber = 3;

	private bool notRefreshDuration_;

	public const int NotRefreshPeriodFieldNumber = 1;

	private bool notRefreshPeriod_;

	public const int DurationFieldNumber = 5;

	private float duration_;

	public const int ReasonFieldNumber = 7;

	private string reason_ = "";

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
	public bool IsPrematureRemoval
	{
		get
		{
			return isPrematureRemoval_;
		}
		set
		{
			isPrematureRemoval_ = value;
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
	public string Reason
	{
		get
		{
			return reason_;
		}
		set
		{
			reason_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	public static BuffStackCountPush Create()
	{
		return new BuffStackCountPush();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BuffStackCountPush()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BuffStackCountPush(BuffStackCountPush other)
		: this()
	{
		handleId_ = other.handleId_;
		newStackCount_ = other.newStackCount_;
		isPrematureRemoval_ = other.isPrematureRemoval_;
		instigatorId_ = other.instigatorId_;
		notRefreshDuration_ = other.notRefreshDuration_;
		notRefreshPeriod_ = other.notRefreshPeriod_;
		duration_ = other.duration_;
		reason_ = other.reason_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BuffStackCountPush Clone()
	{
		return new BuffStackCountPush(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as BuffStackCountPush);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(BuffStackCountPush other)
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
		if (IsPrematureRemoval != other.IsPrematureRemoval)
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
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(Duration, other.Duration))
		{
			return false;
		}
		if (Reason != other.Reason)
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
		if (IsPrematureRemoval)
		{
			num ^= IsPrematureRemoval.GetHashCode();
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
		if (Duration != 0f)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(Duration);
		}
		if (Reason.Length != 0)
		{
			num ^= Reason.GetHashCode();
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
		if (NotRefreshPeriod)
		{
			output.WriteRawTag((byte)8);
			output.WriteBool(NotRefreshPeriod);
		}
		if (IsPrematureRemoval)
		{
			output.WriteRawTag((byte)16);
			output.WriteBool(IsPrematureRemoval);
		}
		if (NotRefreshDuration)
		{
			output.WriteRawTag((byte)24);
			output.WriteBool(NotRefreshDuration);
		}
		if (Duration != 0f)
		{
			output.WriteRawTag((byte)45);
			output.WriteFloat(Duration);
		}
		if (Reason.Length != 0)
		{
			output.WriteRawTag((byte)58);
			output.WriteString(Reason);
		}
		if (NewStackCount != 0)
		{
			output.WriteRawTag((byte)64);
			output.WriteInt32(NewStackCount);
		}
		if (HandleId != 0)
		{
			output.WriteRawTag((byte)72);
			output.WriteInt32(HandleId);
		}
		if (InstigatorId != 0L)
		{
			output.WriteRawTag((byte)80);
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
		if (HandleId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(HandleId);
		}
		if (NewStackCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NewStackCount);
		}
		if (IsPrematureRemoval)
		{
			num += 2;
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
		if (Duration != 0f)
		{
			num += 5;
		}
		if (Reason.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Reason);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(BuffStackCountPush other)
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
			if (other.IsPrematureRemoval)
			{
				IsPrematureRemoval = other.IsPrematureRemoval;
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
			if (other.Duration != 0f)
			{
				Duration = other.Duration;
			}
			if (other.Reason.Length != 0)
			{
				Reason = other.Reason;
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
				NotRefreshPeriod = input.ReadBool();
				break;
			case 16u:
				IsPrematureRemoval = input.ReadBool();
				break;
			case 24u:
				NotRefreshDuration = input.ReadBool();
				break;
			case 45u:
				Duration = input.ReadFloat();
				break;
			case 58u:
				Reason = input.ReadString();
				break;
			case 64u:
				NewStackCount = input.ReadInt32();
				break;
			case 72u:
				HandleId = input.ReadInt32();
				break;
			case 80u:
				InstigatorId = input.ReadInt64();
				break;
			}
		}
	}
}
