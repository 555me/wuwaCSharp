using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class HoldHandComponentPb : IMessage<HoldHandComponentPb>, IMessage, IEquatable<HoldHandComponentPb>, IDeepCloneable<HoldHandComponentPb>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int TargetEntityIdFieldNumber = 1;

	private long targetEntityId_;

	public const int HandTypeFieldNumber = 2;

	private int handType_;

	public const int IsFollowFieldNumber = 3;

	private bool isFollow_;

	public const int ActionTypeFieldNumber = 4;

	private int actionType_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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
	public bool IsFollow
	{
		get
		{
			return isFollow_;
		}
		set
		{
			isFollow_ = value;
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

	public static HoldHandComponentPb Create()
	{
		return new HoldHandComponentPb();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HoldHandComponentPb()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HoldHandComponentPb(HoldHandComponentPb other)
		: this()
	{
		targetEntityId_ = other.targetEntityId_;
		handType_ = other.handType_;
		isFollow_ = other.isFollow_;
		actionType_ = other.actionType_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HoldHandComponentPb Clone()
	{
		return new HoldHandComponentPb(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as HoldHandComponentPb);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(HoldHandComponentPb other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (TargetEntityId != other.TargetEntityId)
		{
			return false;
		}
		if (HandType != other.HandType)
		{
			return false;
		}
		if (IsFollow != other.IsFollow)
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
		if (TargetEntityId != 0L)
		{
			num ^= TargetEntityId.GetHashCode();
		}
		if (HandType != 0)
		{
			num ^= HandType.GetHashCode();
		}
		if (IsFollow)
		{
			num ^= IsFollow.GetHashCode();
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
		if (TargetEntityId != 0L)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt64(TargetEntityId);
		}
		if (HandType != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(HandType);
		}
		if (IsFollow)
		{
			output.WriteRawTag((byte)24);
			output.WriteBool(IsFollow);
		}
		if (ActionType != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(ActionType);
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
		if (TargetEntityId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(TargetEntityId);
		}
		if (HandType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(HandType);
		}
		if (IsFollow)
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
	public void MergeFrom(HoldHandComponentPb other)
	{
		if (other != null)
		{
			if (other.TargetEntityId != 0L)
			{
				TargetEntityId = other.TargetEntityId;
			}
			if (other.HandType != 0)
			{
				HandType = other.HandType;
			}
			if (other.IsFollow)
			{
				IsFollow = other.IsFollow;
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
			case 8u:
				TargetEntityId = input.ReadInt64();
				break;
			case 16u:
				HandType = input.ReadInt32();
				break;
			case 24u:
				IsFollow = input.ReadBool();
				break;
			case 32u:
				ActionType = input.ReadInt32();
				break;
			}
		}
	}
}
