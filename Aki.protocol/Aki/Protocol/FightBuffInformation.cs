using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class FightBuffInformation : IMessage<FightBuffInformation>, IMessage, IEquatable<FightBuffInformation>, IDeepCloneable<FightBuffInformation>, IBufferMessage
{
	private static readonly MessageParser<FightBuffInformation> _parser = new MessageParser<FightBuffInformation>((Func<FightBuffInformation>)(() => new FightBuffInformation()));

	private UnknownFieldSet _unknownFields;

	public const int HandleIdFieldNumber = 1;

	private int handleId_;

	public const int BuffIdFieldNumber = 2;

	private long buffId_;

	public const int LevelFieldNumber = 3;

	private int level_;

	public const int StackCountFieldNumber = 4;

	private int stackCount_;

	public const int InstigatorIdFieldNumber = 5;

	private long instigatorId_;

	public const int EntityIdFieldNumber = 6;

	private long entityId_;

	public const int ApplyTypeFieldNumber = 7;

	private ApplyGEType applyType_;

	public const int DurationFieldNumber = 8;

	private float duration_;

	public const int LeftDurationFieldNumber = 9;

	private float leftDuration_;

	public const int ContextFieldNumber = 10;

	private static readonly FieldCodec<FightBuffEffectContext> _repeated_context_codec = FieldCodec.ForMessage<FightBuffEffectContext>(82u, FightBuffEffectContext.Parser);

	private readonly RepeatedField<FightBuffEffectContext> context_ = new RepeatedField<FightBuffEffectContext>();

	public const int IsActiveFieldNumber = 11;

	private bool isActive_;

	public const int ServerIdFieldNumber = 12;

	private int serverId_;

	public const int MessageIdFieldNumber = 13;

	private long messageId_;

	public const int ConfBuffIdFieldNumber = 14;

	private long confBuffId_;

	public const int SourceStackKeyFieldNumber = 15;

	private long sourceStackKey_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<FightBuffInformation> Parser => _parser;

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
			return duration_;
		}
		set
		{
			duration_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float LeftDuration
	{
		get
		{
			return leftDuration_;
		}
		set
		{
			leftDuration_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<FightBuffEffectContext> Context => context_;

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

	public static FightBuffInformation Create()
	{
		return new FightBuffInformation();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FightBuffInformation()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FightBuffInformation(FightBuffInformation other)
		: this()
	{
		handleId_ = other.handleId_;
		buffId_ = other.buffId_;
		level_ = other.level_;
		stackCount_ = other.stackCount_;
		instigatorId_ = other.instigatorId_;
		entityId_ = other.entityId_;
		applyType_ = other.applyType_;
		duration_ = other.duration_;
		leftDuration_ = other.leftDuration_;
		context_ = other.context_.Clone();
		isActive_ = other.isActive_;
		serverId_ = other.serverId_;
		messageId_ = other.messageId_;
		confBuffId_ = other.confBuffId_;
		sourceStackKey_ = other.sourceStackKey_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FightBuffInformation Clone()
	{
		return new FightBuffInformation(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as FightBuffInformation);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(FightBuffInformation other)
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
		if (BuffId != other.BuffId)
		{
			return false;
		}
		if (Level != other.Level)
		{
			return false;
		}
		if (StackCount != other.StackCount)
		{
			return false;
		}
		if (InstigatorId != other.InstigatorId)
		{
			return false;
		}
		if (EntityId != other.EntityId)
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
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(LeftDuration, other.LeftDuration))
		{
			return false;
		}
		if (!context_.Equals(other.context_))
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
		if (MessageId != other.MessageId)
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
		if (HandleId != 0)
		{
			num ^= HandleId.GetHashCode();
		}
		if (BuffId != 0L)
		{
			num ^= BuffId.GetHashCode();
		}
		if (Level != 0)
		{
			num ^= Level.GetHashCode();
		}
		if (StackCount != 0)
		{
			num ^= StackCount.GetHashCode();
		}
		if (InstigatorId != 0L)
		{
			num ^= InstigatorId.GetHashCode();
		}
		if (EntityId != 0L)
		{
			num ^= EntityId.GetHashCode();
		}
		if (ApplyType != ApplyGEType.Common)
		{
			num ^= ApplyType.GetHashCode();
		}
		if (Duration != 0f)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(Duration);
		}
		if (LeftDuration != 0f)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(LeftDuration);
		}
		num ^= ((object)context_).GetHashCode();
		if (IsActive)
		{
			num ^= IsActive.GetHashCode();
		}
		if (ServerId != 0)
		{
			num ^= ServerId.GetHashCode();
		}
		if (MessageId != 0L)
		{
			num ^= MessageId.GetHashCode();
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
		if (HandleId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(HandleId);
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
		if (StackCount != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(StackCount);
		}
		if (InstigatorId != 0L)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt64(InstigatorId);
		}
		if (EntityId != 0L)
		{
			output.WriteRawTag((byte)48);
			output.WriteInt64(EntityId);
		}
		if (ApplyType != ApplyGEType.Common)
		{
			output.WriteRawTag((byte)56);
			output.WriteEnum((int)ApplyType);
		}
		if (Duration != 0f)
		{
			output.WriteRawTag((byte)69);
			output.WriteFloat(Duration);
		}
		if (LeftDuration != 0f)
		{
			output.WriteRawTag((byte)77);
			output.WriteFloat(LeftDuration);
		}
		context_.WriteTo(ref output, _repeated_context_codec);
		if (IsActive)
		{
			output.WriteRawTag((byte)88);
			output.WriteBool(IsActive);
		}
		if (ServerId != 0)
		{
			output.WriteRawTag((byte)96);
			output.WriteInt32(ServerId);
		}
		if (MessageId != 0L)
		{
			output.WriteRawTag((byte)104);
			output.WriteInt64(MessageId);
		}
		if (ConfBuffId != 0L)
		{
			output.WriteRawTag((byte)112);
			output.WriteInt64(ConfBuffId);
		}
		if (SourceStackKey != 0L)
		{
			output.WriteRawTag((byte)120);
			output.WriteInt64(SourceStackKey);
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
		if (BuffId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(BuffId);
		}
		if (Level != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Level);
		}
		if (StackCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(StackCount);
		}
		if (InstigatorId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(InstigatorId);
		}
		if (EntityId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(EntityId);
		}
		if (ApplyType != ApplyGEType.Common)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)ApplyType);
		}
		if (Duration != 0f)
		{
			num += 5;
		}
		if (LeftDuration != 0f)
		{
			num += 5;
		}
		num += context_.CalculateSize(_repeated_context_codec);
		if (IsActive)
		{
			num += 2;
		}
		if (ServerId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ServerId);
		}
		if (MessageId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(MessageId);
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
	public void MergeFrom(FightBuffInformation other)
	{
		if (other != null)
		{
			if (other.HandleId != 0)
			{
				HandleId = other.HandleId;
			}
			if (other.BuffId != 0L)
			{
				BuffId = other.BuffId;
			}
			if (other.Level != 0)
			{
				Level = other.Level;
			}
			if (other.StackCount != 0)
			{
				StackCount = other.StackCount;
			}
			if (other.InstigatorId != 0L)
			{
				InstigatorId = other.InstigatorId;
			}
			if (other.EntityId != 0L)
			{
				EntityId = other.EntityId;
			}
			if (other.ApplyType != ApplyGEType.Common)
			{
				ApplyType = other.ApplyType;
			}
			if (other.Duration != 0f)
			{
				Duration = other.Duration;
			}
			if (other.LeftDuration != 0f)
			{
				LeftDuration = other.LeftDuration;
			}
			context_.Add((IEnumerable<FightBuffEffectContext>)other.context_);
			if (other.IsActive)
			{
				IsActive = other.IsActive;
			}
			if (other.ServerId != 0)
			{
				ServerId = other.ServerId;
			}
			if (other.MessageId != 0L)
			{
				MessageId = other.MessageId;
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
				HandleId = input.ReadInt32();
				break;
			case 16u:
				BuffId = input.ReadInt64();
				break;
			case 24u:
				Level = input.ReadInt32();
				break;
			case 32u:
				StackCount = input.ReadInt32();
				break;
			case 40u:
				InstigatorId = input.ReadInt64();
				break;
			case 48u:
				EntityId = input.ReadInt64();
				break;
			case 56u:
				ApplyType = (ApplyGEType)input.ReadEnum();
				break;
			case 69u:
				Duration = input.ReadFloat();
				break;
			case 77u:
				LeftDuration = input.ReadFloat();
				break;
			case 82u:
				context_.AddEntriesFrom(ref input, _repeated_context_codec);
				break;
			case 88u:
				IsActive = input.ReadBool();
				break;
			case 96u:
				ServerId = input.ReadInt32();
				break;
			case 104u:
				MessageId = input.ReadInt64();
				break;
			case 112u:
				ConfBuffId = input.ReadInt64();
				break;
			case 120u:
				SourceStackKey = input.ReadInt64();
				break;
			}
		}
	}
}
