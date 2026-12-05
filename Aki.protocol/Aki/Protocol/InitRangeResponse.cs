using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.InitRangeResponse)]
public sealed class InitRangeResponse : IMessage<InitRangeResponse>, IMessage, IEquatable<InitRangeResponse>, IDeepCloneable<InitRangeResponse>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ErrorCodeFieldNumber = 13;

	private ErrorCode errorCode_;

	public const int RangeEntityIdFieldNumber = 14;

	private long rangeEntityId_;

	public const int EntitiesAccessRangeResultFieldNumber = 12;

	private static readonly FieldCodec<AccessRangeResultMessage> _repeated_entitiesAccessRangeResult_codec = FieldCodec.ForMessage<AccessRangeResultMessage>(98u, AccessRangeResultMessage.Parser);

	private readonly RepeatedField<AccessRangeResultMessage> entitiesAccessRangeResult_ = new RepeatedField<AccessRangeResultMessage>();

	public const int PlayerAccessRangeResultFieldNumber = 8;

	private AccessRangeResultMessage playerAccessRangeResult_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ErrorCode ErrorCode
	{
		get
		{
			return errorCode_;
		}
		set
		{
			errorCode_ = value;
		}
	}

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
	public RepeatedField<AccessRangeResultMessage> EntitiesAccessRangeResult => entitiesAccessRangeResult_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AccessRangeResultMessage PlayerAccessRangeResult
	{
		get
		{
			return playerAccessRangeResult_;
		}
		set
		{
			playerAccessRangeResult_ = value;
		}
	}

	public static InitRangeResponse Create()
	{
		return new InitRangeResponse();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public InitRangeResponse()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public InitRangeResponse(InitRangeResponse other)
		: this()
	{
		errorCode_ = other.errorCode_;
		rangeEntityId_ = other.rangeEntityId_;
		entitiesAccessRangeResult_ = other.entitiesAccessRangeResult_.Clone();
		playerAccessRangeResult_ = ((other.playerAccessRangeResult_ != null) ? other.playerAccessRangeResult_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public InitRangeResponse Clone()
	{
		return new InitRangeResponse(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as InitRangeResponse);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(InitRangeResponse other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ErrorCode != other.ErrorCode)
		{
			return false;
		}
		if (RangeEntityId != other.RangeEntityId)
		{
			return false;
		}
		if (!entitiesAccessRangeResult_.Equals(other.entitiesAccessRangeResult_))
		{
			return false;
		}
		if (!object.Equals(PlayerAccessRangeResult, other.PlayerAccessRangeResult))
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
		if (ErrorCode != ErrorCode.Success)
		{
			num ^= ErrorCode.GetHashCode();
		}
		if (RangeEntityId != 0L)
		{
			num ^= RangeEntityId.GetHashCode();
		}
		num ^= ((object)entitiesAccessRangeResult_).GetHashCode();
		if (playerAccessRangeResult_ != null)
		{
			num ^= PlayerAccessRangeResult.GetHashCode();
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
		if (playerAccessRangeResult_ != null)
		{
			output.WriteRawTag((byte)66);
			output.WriteMessage((IMessage)(object)PlayerAccessRangeResult);
		}
		entitiesAccessRangeResult_.WriteTo(ref output, _repeated_entitiesAccessRangeResult_codec);
		if (ErrorCode != ErrorCode.Success)
		{
			output.WriteRawTag((byte)104);
			output.WriteEnum((int)ErrorCode);
		}
		if (RangeEntityId != 0L)
		{
			output.WriteRawTag((byte)112);
			output.WriteInt64(RangeEntityId);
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
		if (ErrorCode != ErrorCode.Success)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)ErrorCode);
		}
		if (RangeEntityId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(RangeEntityId);
		}
		num += entitiesAccessRangeResult_.CalculateSize(_repeated_entitiesAccessRangeResult_codec);
		if (playerAccessRangeResult_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)PlayerAccessRangeResult);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(InitRangeResponse other)
	{
		if (other == null)
		{
			return;
		}
		if (other.ErrorCode != ErrorCode.Success)
		{
			ErrorCode = other.ErrorCode;
		}
		if (other.RangeEntityId != 0L)
		{
			RangeEntityId = other.RangeEntityId;
		}
		entitiesAccessRangeResult_.Add((IEnumerable<AccessRangeResultMessage>)other.entitiesAccessRangeResult_);
		if (other.playerAccessRangeResult_ != null)
		{
			if (playerAccessRangeResult_ == null)
			{
				PlayerAccessRangeResult = new AccessRangeResultMessage();
			}
			PlayerAccessRangeResult.MergeFrom(other.PlayerAccessRangeResult);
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
			case 66u:
				if (playerAccessRangeResult_ == null)
				{
					PlayerAccessRangeResult = new AccessRangeResultMessage();
				}
				input.ReadMessage((IMessage)(object)PlayerAccessRangeResult);
				break;
			case 98u:
				entitiesAccessRangeResult_.AddEntriesFrom(ref input, _repeated_entitiesAccessRangeResult_codec);
				break;
			case 104u:
				ErrorCode = (ErrorCode)input.ReadEnum();
				break;
			case 112u:
				RangeEntityId = input.ReadInt64();
				break;
			}
		}
	}
}
