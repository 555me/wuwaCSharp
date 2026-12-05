using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.PlayerAccessRangeRequest)]
public sealed class PlayerAccessRangeRequest : IMessage<PlayerAccessRangeRequest>, IMessage, IEquatable<PlayerAccessRangeRequest>, IDeepCloneable<PlayerAccessRangeRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int RangeEntityIdFieldNumber = 2;

	private long rangeEntityId_;

	public const int AccessRangeTypeFieldNumber = 9;

	private AccessRangeType accessRangeType_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long RangeEntityId
	{
		get
		{
			return rangeEntityId_;
		}
		set
		{
			rangeEntityId_ = value;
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

	public static PlayerAccessRangeRequest Create()
	{
		return new PlayerAccessRangeRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PlayerAccessRangeRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PlayerAccessRangeRequest(PlayerAccessRangeRequest other)
		: this()
	{
		rangeEntityId_ = other.rangeEntityId_;
		accessRangeType_ = other.accessRangeType_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PlayerAccessRangeRequest Clone()
	{
		return new PlayerAccessRangeRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PlayerAccessRangeRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PlayerAccessRangeRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (RangeEntityId != other.RangeEntityId)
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
		if (RangeEntityId != 0L)
		{
			num ^= RangeEntityId.GetHashCode();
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
		if (RangeEntityId != 0L)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt64(RangeEntityId);
		}
		if (AccessRangeType != AccessRangeType.RangeEnter)
		{
			output.WriteRawTag((byte)72);
			output.WriteEnum((int)AccessRangeType);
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
		if (RangeEntityId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(RangeEntityId);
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
	public void MergeFrom(PlayerAccessRangeRequest other)
	{
		if (other != null)
		{
			if (other.RangeEntityId != 0L)
			{
				RangeEntityId = other.RangeEntityId;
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
			case 16u:
				RangeEntityId = input.ReadInt64();
				break;
			case 72u:
				AccessRangeType = (AccessRangeType)input.ReadEnum();
				break;
			}
		}
	}
}
