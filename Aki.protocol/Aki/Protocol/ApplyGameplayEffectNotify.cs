using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.ApplyGameplayEffectNotify)]
public sealed class ApplyGameplayEffectNotify : IMessage<ApplyGameplayEffectNotify>, IMessage, IEquatable<ApplyGameplayEffectNotify>, IDeepCloneable<ApplyGameplayEffectNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int HandleFieldNumber = 8;

	private int handle_;

	public const int IdFieldNumber = 9;

	private long id_;

	public const int LevelFieldNumber = 2;

	private int level_;

	public const int EntityIdFieldNumber = 12;

	private long entityId_;

	public const int InstigatorIdFieldNumber = 1;

	private long instigatorId_;

	public const int ApplyTypeFieldNumber = 13;

	private ApplyGEType applyType_;

	public const int DurationFieldNumber = 3;

	private static readonly float DurationDefaultValue;

	private float duration_;

	public const int IsActiveFieldNumber = 10;

	private bool isActive_;

	public const int ServerIdFieldNumber = 7;

	private int serverId_;

	public const int StackCountFieldNumber = 6;

	private int stackCount_;

	public const int LeftDurationFieldNumber = 15;

	private static readonly float LeftDurationDefaultValue;

	private float leftDuration_;

	public const int ConfBuffIdFieldNumber = 14;

	private long confBuffId_;

	public const int SourceStackKeyFieldNumber = 11;

	private long sourceStackKey_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Handle
	{
		get
		{
			return handle_;
		}
		set
		{
			handle_ = value;
		}
	}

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
	public long EntityId
	{
		get
		{
			return entityId_;
		}
		set
		{
			entityId_ = value;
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
	public bool IsActive
	{
		get
		{
			return isActive_;
		}
		set
		{
			isActive_ = value;
		}
	}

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
	public float LeftDuration
	{
		get
		{
			if ((_hasBits0 & 2) != 0)
			{
				return leftDuration_;
			}
			return LeftDurationDefaultValue;
		}
		set
		{
			_hasBits0 |= 2;
			leftDuration_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasLeftDuration => (_hasBits0 & 2) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long ConfBuffId
	{
		get
		{
			return confBuffId_;
		}
		set
		{
			confBuffId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long SourceStackKey
	{
		get
		{
			return sourceStackKey_;
		}
		set
		{
			sourceStackKey_ = value;
		}
	}

	public static ApplyGameplayEffectNotify Create()
	{
		return new ApplyGameplayEffectNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ApplyGameplayEffectNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ApplyGameplayEffectNotify(ApplyGameplayEffectNotify other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		handle_ = other.handle_;
		id_ = other.id_;
		level_ = other.level_;
		entityId_ = other.entityId_;
		instigatorId_ = other.instigatorId_;
		applyType_ = other.applyType_;
		duration_ = other.duration_;
		isActive_ = other.isActive_;
		serverId_ = other.serverId_;
		stackCount_ = other.stackCount_;
		leftDuration_ = other.leftDuration_;
		confBuffId_ = other.confBuffId_;
		sourceStackKey_ = other.sourceStackKey_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ApplyGameplayEffectNotify Clone()
	{
		return new ApplyGameplayEffectNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearDuration()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearLeftDuration()
	{
		_hasBits0 &= -3;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as ApplyGameplayEffectNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(ApplyGameplayEffectNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Handle != other.Handle)
		{
			return false;
		}
		if (Id != other.Id)
		{
			return false;
		}
		if (Level != other.Level)
		{
			return false;
		}
		if (EntityId != other.EntityId)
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
		if (IsActive != other.IsActive)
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
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(LeftDuration, other.LeftDuration))
		{
			return false;
		}
		if (ConfBuffId != other.ConfBuffId)
		{
			return false;
		}
		if (SourceStackKey != other.SourceStackKey)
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
		if (Handle != 0)
		{
			num ^= Handle.GetHashCode();
		}
		if (Id != 0L)
		{
			num ^= Id.GetHashCode();
		}
		if (Level != 0)
		{
			num ^= Level.GetHashCode();
		}
		if (EntityId != 0L)
		{
			num ^= EntityId.GetHashCode();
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
		if (IsActive)
		{
			num ^= IsActive.GetHashCode();
		}
		if (ServerId != 0)
		{
			num ^= ServerId.GetHashCode();
		}
		if (StackCount != 0)
		{
			num ^= StackCount.GetHashCode();
		}
		if (HasLeftDuration)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(LeftDuration);
		}
		if (ConfBuffId != 0L)
		{
			num ^= ConfBuffId.GetHashCode();
		}
		if (SourceStackKey != 0L)
		{
			num ^= SourceStackKey.GetHashCode();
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
		if (InstigatorId != 0L)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt64(InstigatorId);
		}
		if (Level != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(Level);
		}
		if (HasDuration)
		{
			output.WriteRawTag((byte)29);
			output.WriteFloat(Duration);
		}
		if (StackCount != 0)
		{
			output.WriteRawTag((byte)48);
			output.WriteInt32(StackCount);
		}
		if (ServerId != 0)
		{
			output.WriteRawTag((byte)56);
			output.WriteInt32(ServerId);
		}
		if (Handle != 0)
		{
			output.WriteRawTag((byte)64);
			output.WriteInt32(Handle);
		}
		if (Id != 0L)
		{
			output.WriteRawTag((byte)72);
			output.WriteInt64(Id);
		}
		if (IsActive)
		{
			output.WriteRawTag((byte)80);
			output.WriteBool(IsActive);
		}
		if (SourceStackKey != 0L)
		{
			output.WriteRawTag((byte)88);
			output.WriteInt64(SourceStackKey);
		}
		if (EntityId != 0L)
		{
			output.WriteRawTag((byte)96);
			output.WriteInt64(EntityId);
		}
		if (ApplyType != ApplyGEType.Common)
		{
			output.WriteRawTag((byte)104);
			output.WriteEnum((int)ApplyType);
		}
		if (ConfBuffId != 0L)
		{
			output.WriteRawTag((byte)112);
			output.WriteInt64(ConfBuffId);
		}
		if (HasLeftDuration)
		{
			output.WriteRawTag((byte)125);
			output.WriteFloat(LeftDuration);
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
		if (Handle != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Handle);
		}
		if (Id != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(Id);
		}
		if (Level != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Level);
		}
		if (EntityId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(EntityId);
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
		if (IsActive)
		{
			num += 2;
		}
		if (ServerId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ServerId);
		}
		if (StackCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(StackCount);
		}
		if (HasLeftDuration)
		{
			num += 5;
		}
		if (ConfBuffId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(ConfBuffId);
		}
		if (SourceStackKey != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(SourceStackKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(ApplyGameplayEffectNotify other)
	{
		if (other != null)
		{
			if (other.Handle != 0)
			{
				Handle = other.Handle;
			}
			if (other.Id != 0L)
			{
				Id = other.Id;
			}
			if (other.Level != 0)
			{
				Level = other.Level;
			}
			if (other.EntityId != 0L)
			{
				EntityId = other.EntityId;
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
			if (other.IsActive)
			{
				IsActive = other.IsActive;
			}
			if (other.ServerId != 0)
			{
				ServerId = other.ServerId;
			}
			if (other.StackCount != 0)
			{
				StackCount = other.StackCount;
			}
			if (other.HasLeftDuration)
			{
				LeftDuration = other.LeftDuration;
			}
			if (other.ConfBuffId != 0L)
			{
				ConfBuffId = other.ConfBuffId;
			}
			if (other.SourceStackKey != 0L)
			{
				SourceStackKey = other.SourceStackKey;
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
				InstigatorId = input.ReadInt64();
				break;
			case 16u:
				Level = input.ReadInt32();
				break;
			case 29u:
				Duration = input.ReadFloat();
				break;
			case 48u:
				StackCount = input.ReadInt32();
				break;
			case 56u:
				ServerId = input.ReadInt32();
				break;
			case 64u:
				Handle = input.ReadInt32();
				break;
			case 72u:
				Id = input.ReadInt64();
				break;
			case 80u:
				IsActive = input.ReadBool();
				break;
			case 88u:
				SourceStackKey = input.ReadInt64();
				break;
			case 96u:
				EntityId = input.ReadInt64();
				break;
			case 104u:
				ApplyType = (ApplyGEType)input.ReadEnum();
				break;
			case 112u:
				ConfBuffId = input.ReadInt64();
				break;
			case 125u:
				LeftDuration = input.ReadFloat();
				break;
			}
		}
	}
}
