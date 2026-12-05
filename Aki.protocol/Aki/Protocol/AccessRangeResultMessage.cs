using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class AccessRangeResultMessage : IMessage<AccessRangeResultMessage>, IMessage, IEquatable<AccessRangeResultMessage>, IDeepCloneable<AccessRangeResultMessage>, IBufferMessage
{
	private static readonly MessageParser<AccessRangeResultMessage> _parser = new MessageParser<AccessRangeResultMessage>((Func<AccessRangeResultMessage>)(() => new AccessRangeResultMessage()));

	private UnknownFieldSet _unknownFields;

	public const int AccessEntityIdFieldNumber = 1;

	private long accessEntityId_;

	public const int AccessRangeTypeFieldNumber = 2;

	private AccessRangeType accessRangeType_;

	public const int AccessRangeResultsFieldNumber = 3;

	private static readonly Codec<int, ErrorCode> _map_accessRangeResults_codec = new Codec<int, ErrorCode>(FieldCodec.ForInt32(8u, 0), FieldCodec.ForEnum<ErrorCode>(16u, (Func<ErrorCode, int>)((ErrorCode x) => (int)x), (Func<int, ErrorCode>)((int x) => (ErrorCode)x), ErrorCode.Success), 26u);

	private readonly MapField<int, ErrorCode> accessRangeResults_ = new MapField<int, ErrorCode>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<AccessRangeResultMessage> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long AccessEntityId
	{
		get
		{
			return accessEntityId_;
		}
		set
		{
			accessEntityId_ = value;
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<int, ErrorCode> AccessRangeResults => accessRangeResults_;

	public static AccessRangeResultMessage Create()
	{
		return new AccessRangeResultMessage();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AccessRangeResultMessage()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AccessRangeResultMessage(AccessRangeResultMessage other)
		: this()
	{
		accessEntityId_ = other.accessEntityId_;
		accessRangeType_ = other.accessRangeType_;
		accessRangeResults_ = other.accessRangeResults_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AccessRangeResultMessage Clone()
	{
		return new AccessRangeResultMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as AccessRangeResultMessage);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(AccessRangeResultMessage other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (AccessEntityId != other.AccessEntityId)
		{
			return false;
		}
		if (AccessRangeType != other.AccessRangeType)
		{
			return false;
		}
		if (!AccessRangeResults.Equals(other.AccessRangeResults))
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
		if (AccessEntityId != 0L)
		{
			num ^= AccessEntityId.GetHashCode();
		}
		if (AccessRangeType != AccessRangeType.RangeEnter)
		{
			num ^= AccessRangeType.GetHashCode();
		}
		num ^= ((object)AccessRangeResults).GetHashCode();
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
		if (AccessEntityId != 0L)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt64(AccessEntityId);
		}
		if (AccessRangeType != AccessRangeType.RangeEnter)
		{
			output.WriteRawTag((byte)16);
			output.WriteEnum((int)AccessRangeType);
		}
		accessRangeResults_.WriteTo(ref output, _map_accessRangeResults_codec);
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
		if (AccessEntityId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(AccessEntityId);
		}
		if (AccessRangeType != AccessRangeType.RangeEnter)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)AccessRangeType);
		}
		num += accessRangeResults_.CalculateSize(_map_accessRangeResults_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(AccessRangeResultMessage other)
	{
		if (other != null)
		{
			if (other.AccessEntityId != 0L)
			{
				AccessEntityId = other.AccessEntityId;
			}
			if (other.AccessRangeType != AccessRangeType.RangeEnter)
			{
				AccessRangeType = other.AccessRangeType;
			}
			accessRangeResults_.MergeFrom((IDictionary<int, ErrorCode>)other.accessRangeResults_);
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
				AccessEntityId = input.ReadInt64();
				break;
			case 16u:
				AccessRangeType = (AccessRangeType)input.ReadEnum();
				break;
			case 26u:
				accessRangeResults_.AddEntriesFrom(ref input, _map_accessRangeResults_codec);
				break;
			}
		}
	}
}
