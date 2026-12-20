using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Aki.Protocol.BattleDefine;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.OrderApplyBuffRequest)]
public sealed class OrderApplyBuffRequest : IMessage<OrderApplyBuffRequest>, IMessage, IEquatable<OrderApplyBuffRequest>, IDeepCloneable<OrderApplyBuffRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int IdFieldNumber = 11;

	private long id_;

	public const int LevelFieldNumber = 3;

	private int level_;

	public const int InstigatorIdFieldNumber = 7;

	private long instigatorId_;

	public const int ApplyTypeFieldNumber = 15;

	private ApplyGEType applyType_;

	public const int DurationFieldNumber = 5;

	private static readonly float DurationDefaultValue;

	private float duration_;

	public const int ServerIdFieldNumber = 2;

	private int serverId_;

	public const int StackCountFieldNumber = 9;

	private int stackCount_;

	public const int IsIterableFieldNumber = 13;

	private bool isIterable_;

	public const int TransferContextIdFieldNumber = 14;

	private TransferContextId transferContextId_;

	public const int ReasonFieldNumber = 12;

	private string reason_ = "";

	public const int SourceStackKeyFieldNumber = 1;

	private long sourceStackKey_;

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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TransferContextId TransferContextId
	{
		get
		{
			return transferContextId_;
		}
		set
		{
			transferContextId_ = value;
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

	public static OrderApplyBuffRequest Create()
	{
		return new OrderApplyBuffRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OrderApplyBuffRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OrderApplyBuffRequest(OrderApplyBuffRequest other)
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
		transferContextId_ = ((other.transferContextId_ != null) ? other.transferContextId_.Clone() : null);
		reason_ = other.reason_;
		sourceStackKey_ = other.sourceStackKey_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OrderApplyBuffRequest Clone()
	{
		return new OrderApplyBuffRequest(this);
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
		return Equals(other as OrderApplyBuffRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(OrderApplyBuffRequest other)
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
		if (!object.Equals(TransferContextId, other.TransferContextId))
		{
			return false;
		}
		if (Reason != other.Reason)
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
		if (transferContextId_ != null)
		{
			num ^= TransferContextId.GetHashCode();
		}
		if (Reason.Length != 0)
		{
			num ^= Reason.GetHashCode();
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
		if (SourceStackKey != 0L)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt64(SourceStackKey);
		}
		if (ServerId != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(ServerId);
		}
		if (Level != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(Level);
		}
		if (HasDuration)
		{
			output.WriteRawTag((byte)45);
			output.WriteFloat(Duration);
		}
		if (InstigatorId != 0L)
		{
			output.WriteRawTag((byte)56);
			output.WriteInt64(InstigatorId);
		}
		if (StackCount != 0)
		{
			output.WriteRawTag((byte)72);
			output.WriteInt32(StackCount);
		}
		if (Id != 0L)
		{
			output.WriteRawTag((byte)88);
			output.WriteInt64(Id);
		}
		if (Reason.Length != 0)
		{
			output.WriteRawTag((byte)98);
			output.WriteString(Reason);
		}
		if (IsIterable)
		{
			output.WriteRawTag((byte)104);
			output.WriteBool(IsIterable);
		}
		if (transferContextId_ != null)
		{
			output.WriteRawTag((byte)114);
			output.WriteMessage((IMessage)(object)TransferContextId);
		}
		if (ApplyType != ApplyGEType.Common)
		{
			output.WriteRawTag((byte)120);
			output.WriteEnum((int)ApplyType);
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
		if (transferContextId_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)TransferContextId);
		}
		if (Reason.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Reason);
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
	public void MergeFrom(OrderApplyBuffRequest other)
	{
		if (other == null)
		{
			return;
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
		if (other.IsIterable)
		{
			IsIterable = other.IsIterable;
		}
		if (other.transferContextId_ != null)
		{
			if (transferContextId_ == null)
			{
				TransferContextId = new TransferContextId();
			}
			TransferContextId.MergeFrom(other.TransferContextId);
		}
		if (other.Reason.Length != 0)
		{
			Reason = other.Reason;
		}
		if (other.SourceStackKey != 0L)
		{
			SourceStackKey = other.SourceStackKey;
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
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
				SourceStackKey = input.ReadInt64();
				break;
			case 16u:
				ServerId = input.ReadInt32();
				break;
			case 24u:
				Level = input.ReadInt32();
				break;
			case 45u:
				Duration = input.ReadFloat();
				break;
			case 56u:
				InstigatorId = input.ReadInt64();
				break;
			case 72u:
				StackCount = input.ReadInt32();
				break;
			case 88u:
				Id = input.ReadInt64();
				break;
			case 98u:
				Reason = input.ReadString();
				break;
			case 104u:
				IsIterable = input.ReadBool();
				break;
			case 114u:
				if (transferContextId_ == null)
				{
					TransferContextId = new TransferContextId();
				}
				input.ReadMessage((IMessage)(object)TransferContextId);
				break;
			case 120u:
				ApplyType = (ApplyGEType)input.ReadEnum();
				break;
			}
		}
	}
}
