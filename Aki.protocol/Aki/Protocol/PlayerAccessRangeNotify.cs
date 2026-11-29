using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.PlayerAccessRangeNotify)]
public sealed class PlayerAccessRangeNotify : IMessage<PlayerAccessRangeNotify>, IMessage, IEquatable<PlayerAccessRangeNotify>, IDeepCloneable<PlayerAccessRangeNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int RangeEntiyIdFieldNumber = 1;

	private long rangeEntiyId_;

	public const int AccessPlayerIdFieldNumber = 14;

	private int accessPlayerId_;

	public const int AccessRangeTypeFieldNumber = 11;

	private AccessRangeType accessRangeType_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long RangeEntiyId
	{
		get
		{
			return rangeEntiyId_;
		}
		set
		{
			rangeEntiyId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int AccessPlayerId
	{
		get
		{
			return accessPlayerId_;
		}
		set
		{
			accessPlayerId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AccessRangeType AccessRangeType
	{
		get
		{
			return accessRangeType_;
		}
		set
		{
			accessRangeType_ = value;
		}
	}

	public static PlayerAccessRangeNotify Create()
	{
		return new PlayerAccessRangeNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PlayerAccessRangeNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PlayerAccessRangeNotify(PlayerAccessRangeNotify other)
		: this()
	{
		rangeEntiyId_ = other.rangeEntiyId_;
		accessPlayerId_ = other.accessPlayerId_;
		accessRangeType_ = other.accessRangeType_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PlayerAccessRangeNotify Clone()
	{
		return new PlayerAccessRangeNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PlayerAccessRangeNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PlayerAccessRangeNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (RangeEntiyId != other.RangeEntiyId)
		{
			return false;
		}
		if (AccessPlayerId != other.AccessPlayerId)
		{
			return false;
		}
		if (AccessRangeType != other.AccessRangeType)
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
		if (RangeEntiyId != 0L)
		{
			num ^= RangeEntiyId.GetHashCode();
		}
		if (AccessPlayerId != 0)
		{
			num ^= AccessPlayerId.GetHashCode();
		}
		if (AccessRangeType != AccessRangeType.RangeEnter)
		{
			num ^= AccessRangeType.GetHashCode();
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
		if (RangeEntiyId != 0L)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt64(RangeEntiyId);
		}
		if (AccessRangeType != AccessRangeType.RangeEnter)
		{
			output.WriteRawTag((byte)88);
			output.WriteEnum((int)AccessRangeType);
		}
		if (AccessPlayerId != 0)
		{
			output.WriteRawTag((byte)112);
			output.WriteInt32(AccessPlayerId);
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
		if (RangeEntiyId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(RangeEntiyId);
		}
		if (AccessPlayerId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AccessPlayerId);
		}
		if (AccessRangeType != AccessRangeType.RangeEnter)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)AccessRangeType);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PlayerAccessRangeNotify other)
	{
		if (other != null)
		{
			if (other.RangeEntiyId != 0L)
			{
				RangeEntiyId = other.RangeEntiyId;
			}
			if (other.AccessPlayerId != 0)
			{
				AccessPlayerId = other.AccessPlayerId;
			}
			if (other.AccessRangeType != AccessRangeType.RangeEnter)
			{
				AccessRangeType = other.AccessRangeType;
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
				RangeEntiyId = input.ReadInt64();
				break;
			case 88u:
				AccessRangeType = (AccessRangeType)input.ReadEnum();
				break;
			case 112u:
				AccessPlayerId = input.ReadInt32();
				break;
			}
		}
	}
}
