using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.PlayerAccessRangeResponse)]
public sealed class PlayerAccessRangeResponse : IMessage<PlayerAccessRangeResponse>, IMessage, IEquatable<PlayerAccessRangeResponse>, IDeepCloneable<PlayerAccessRangeResponse>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ErrorCodeFieldNumber = 14;

	private ErrorCode errorCode_;

	public const int RangeEntityIdFieldNumber = 15;

	private long rangeEntityId_;

	public const int AccessRangeResultFieldNumber = 10;

	private AccessRangeResultMessage accessRangeResult_;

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
	public AccessRangeResultMessage AccessRangeResult
	{
		get
		{
			return accessRangeResult_;
		}
		set
		{
			accessRangeResult_ = value;
		}
	}

	public static PlayerAccessRangeResponse Create()
	{
		return new PlayerAccessRangeResponse();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PlayerAccessRangeResponse()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PlayerAccessRangeResponse(PlayerAccessRangeResponse other)
		: this()
	{
		errorCode_ = other.errorCode_;
		rangeEntityId_ = other.rangeEntityId_;
		accessRangeResult_ = ((other.accessRangeResult_ != null) ? other.accessRangeResult_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PlayerAccessRangeResponse Clone()
	{
		return new PlayerAccessRangeResponse(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PlayerAccessRangeResponse);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PlayerAccessRangeResponse other)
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
		if (!object.Equals(AccessRangeResult, other.AccessRangeResult))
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
		if (accessRangeResult_ != null)
		{
			num ^= AccessRangeResult.GetHashCode();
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
		if (accessRangeResult_ != null)
		{
			output.WriteRawTag((byte)82);
			output.WriteMessage((IMessage)(object)AccessRangeResult);
		}
		if (ErrorCode != ErrorCode.Success)
		{
			output.WriteRawTag((byte)112);
			output.WriteEnum((int)ErrorCode);
		}
		if (RangeEntityId != 0L)
		{
			output.WriteRawTag((byte)120);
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
		if (accessRangeResult_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)AccessRangeResult);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PlayerAccessRangeResponse other)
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
		if (other.accessRangeResult_ != null)
		{
			if (accessRangeResult_ == null)
			{
				AccessRangeResult = new AccessRangeResultMessage();
			}
			AccessRangeResult.MergeFrom(other.AccessRangeResult);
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
			case 82u:
				if (accessRangeResult_ == null)
				{
					AccessRangeResult = new AccessRangeResultMessage();
				}
				input.ReadMessage((IMessage)(object)AccessRangeResult);
				break;
			case 112u:
				ErrorCode = (ErrorCode)input.ReadEnum();
				break;
			case 120u:
				RangeEntityId = input.ReadInt64();
				break;
			}
		}
	}
}
