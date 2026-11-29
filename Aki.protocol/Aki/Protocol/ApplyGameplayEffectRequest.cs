using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.ApplyGameplayEffectRequest)]
public sealed class ApplyGameplayEffectRequest : IMessage<ApplyGameplayEffectRequest>, IMessage, IEquatable<ApplyGameplayEffectRequest>, IDeepCloneable<ApplyGameplayEffectRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int HandleFieldNumber = 13;

	private int handle_;

	public const int IdFieldNumber = 7;

	private long id_;

	public const int LevelFieldNumber = 10;

	private int level_;

	public const int InstigatorIdFieldNumber = 14;

	private long instigatorId_;

	public const int ApplyTypeFieldNumber = 2;

	private ApplyGEType applyType_;

	public const int DurationFieldNumber = 8;

	private static readonly float DurationDefaultValue;

	private float duration_;

	public const int ServerIdFieldNumber = 6;

	private int serverId_;

	public const int StackCountFieldNumber = 4;

	private int stackCount_;

	public const int IsActiveFieldNumber = 5;

	private bool isActive_;

	public const int SourceStackKeyFieldNumber = 12;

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

	public static ApplyGameplayEffectRequest Create()
	{
		return new ApplyGameplayEffectRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ApplyGameplayEffectRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ApplyGameplayEffectRequest(ApplyGameplayEffectRequest other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		handle_ = other.handle_;
		id_ = other.id_;
		level_ = other.level_;
		instigatorId_ = other.instigatorId_;
		applyType_ = other.applyType_;
		duration_ = other.duration_;
		serverId_ = other.serverId_;
		stackCount_ = other.stackCount_;
		isActive_ = other.isActive_;
		sourceStackKey_ = other.sourceStackKey_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ApplyGameplayEffectRequest Clone()
	{
		return new ApplyGameplayEffectRequest(this);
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
		return Equals(other as ApplyGameplayEffectRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(ApplyGameplayEffectRequest other)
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
		if (IsActive != other.IsActive)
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
		if (IsActive)
		{
			num ^= IsActive.GetHashCode();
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
		if (ApplyType != ApplyGEType.Common)
		{
			output.WriteRawTag((byte)16);
			output.WriteEnum((int)ApplyType);
		}
		if (StackCount != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(StackCount);
		}
		if (IsActive)
		{
			output.WriteRawTag((byte)40);
			output.WriteBool(IsActive);
		}
		if (ServerId != 0)
		{
			output.WriteRawTag((byte)48);
			output.WriteInt32(ServerId);
		}
		if (Id != 0L)
		{
			output.WriteRawTag((byte)56);
			output.WriteInt64(Id);
		}
		if (HasDuration)
		{
			output.WriteRawTag((byte)69);
			output.WriteFloat(Duration);
		}
		if (Level != 0)
		{
			output.WriteRawTag((byte)80);
			output.WriteInt32(Level);
		}
		if (SourceStackKey != 0L)
		{
			output.WriteRawTag((byte)96);
			output.WriteInt64(SourceStackKey);
		}
		if (Handle != 0)
		{
			output.WriteRawTag((byte)104);
			output.WriteInt32(Handle);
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
		if (IsActive)
		{
			num += 2;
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
	public void MergeFrom(ApplyGameplayEffectRequest other)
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
			if (other.IsActive)
			{
				IsActive = other.IsActive;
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
			case 16u:
				ApplyType = (ApplyGEType)input.ReadEnum();
				break;
			case 32u:
				StackCount = input.ReadInt32();
				break;
			case 40u:
				IsActive = input.ReadBool();
				break;
			case 48u:
				ServerId = input.ReadInt32();
				break;
			case 56u:
				Id = input.ReadInt64();
				break;
			case 69u:
				Duration = input.ReadFloat();
				break;
			case 80u:
				Level = input.ReadInt32();
				break;
			case 96u:
				SourceStackKey = input.ReadInt64();
				break;
			case 104u:
				Handle = input.ReadInt32();
				break;
			case 112u:
				InstigatorId = input.ReadInt64();
				break;
			}
		}
	}
}
