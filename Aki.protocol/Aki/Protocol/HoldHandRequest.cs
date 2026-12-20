using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.HoldHandRequest)]
public sealed class HoldHandRequest : IMessage<HoldHandRequest>, IMessage, IEquatable<HoldHandRequest>, IDeepCloneable<HoldHandRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int EntityIdFieldNumber = 13;

	private long entityId_;

	public const int TargetEntityIdFieldNumber = 5;

	private long targetEntityId_;

	public const int HostPlayerIdFieldNumber = 8;

	private int hostPlayerId_;

	public const int HandTypeFieldNumber = 3;

	private int handType_;

	public const int IsHoldFieldNumber = 11;

	private bool isHold_;

	public const int ActionTypeFieldNumber = 2;

	private int actionType_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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
	public long TargetEntityId
	{
		get
		{
			return targetEntityId_;
		}
		set
		{
			targetEntityId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int HostPlayerId
	{
		get
		{
			return hostPlayerId_;
		}
		set
		{
			hostPlayerId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int HandType
	{
		get
		{
			return handType_;
		}
		set
		{
			handType_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsHold
	{
		get
		{
			return isHold_;
		}
		set
		{
			isHold_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ActionType
	{
		get
		{
			return actionType_;
		}
		set
		{
			actionType_ = value;
		}
	}

	public static HoldHandRequest Create()
	{
		return new HoldHandRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HoldHandRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HoldHandRequest(HoldHandRequest other)
		: this()
	{
		entityId_ = other.entityId_;
		targetEntityId_ = other.targetEntityId_;
		hostPlayerId_ = other.hostPlayerId_;
		handType_ = other.handType_;
		isHold_ = other.isHold_;
		actionType_ = other.actionType_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HoldHandRequest Clone()
	{
		return new HoldHandRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as HoldHandRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(HoldHandRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (EntityId != other.EntityId)
		{
			return false;
		}
		if (TargetEntityId != other.TargetEntityId)
		{
			return false;
		}
		if (HostPlayerId != other.HostPlayerId)
		{
			return false;
		}
		if (HandType != other.HandType)
		{
			return false;
		}
		if (IsHold != other.IsHold)
		{
			return false;
		}
		if (ActionType != other.ActionType)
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
		if (EntityId != 0L)
		{
			num ^= EntityId.GetHashCode();
		}
		if (TargetEntityId != 0L)
		{
			num ^= TargetEntityId.GetHashCode();
		}
		if (HostPlayerId != 0)
		{
			num ^= HostPlayerId.GetHashCode();
		}
		if (HandType != 0)
		{
			num ^= HandType.GetHashCode();
		}
		if (IsHold)
		{
			num ^= IsHold.GetHashCode();
		}
		if (ActionType != 0)
		{
			num ^= ActionType.GetHashCode();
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
		if (ActionType != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(ActionType);
		}
		if (HandType != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(HandType);
		}
		if (TargetEntityId != 0L)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt64(TargetEntityId);
		}
		if (HostPlayerId != 0)
		{
			output.WriteRawTag((byte)64);
			output.WriteInt32(HostPlayerId);
		}
		if (IsHold)
		{
			output.WriteRawTag((byte)88);
			output.WriteBool(IsHold);
		}
		if (EntityId != 0L)
		{
			output.WriteRawTag((byte)104);
			output.WriteInt64(EntityId);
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
		if (EntityId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(EntityId);
		}
		if (TargetEntityId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(TargetEntityId);
		}
		if (HostPlayerId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(HostPlayerId);
		}
		if (HandType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(HandType);
		}
		if (IsHold)
		{
			num += 2;
		}
		if (ActionType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ActionType);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(HoldHandRequest other)
	{
		if (other != null)
		{
			if (other.EntityId != 0L)
			{
				EntityId = other.EntityId;
			}
			if (other.TargetEntityId != 0L)
			{
				TargetEntityId = other.TargetEntityId;
			}
			if (other.HostPlayerId != 0)
			{
				HostPlayerId = other.HostPlayerId;
			}
			if (other.HandType != 0)
			{
				HandType = other.HandType;
			}
			if (other.IsHold)
			{
				IsHold = other.IsHold;
			}
			if (other.ActionType != 0)
			{
				ActionType = other.ActionType;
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
				ActionType = input.ReadInt32();
				break;
			case 24u:
				HandType = input.ReadInt32();
				break;
			case 40u:
				TargetEntityId = input.ReadInt64();
				break;
			case 64u:
				HostPlayerId = input.ReadInt32();
				break;
			case 88u:
				IsHold = input.ReadBool();
				break;
			case 104u:
				EntityId = input.ReadInt64();
				break;
			}
		}
	}
}
