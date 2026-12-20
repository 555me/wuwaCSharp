using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.FoundationCoreOperateResponse)]
public sealed class FoundationCoreOperateResponse : IMessage<FoundationCoreOperateResponse>, IMessage, IEquatable<FoundationCoreOperateResponse>, IDeepCloneable<FoundationCoreOperateResponse>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ErrorCodeFieldNumber = 5;

	private ErrorCode errorCode_;

	public const int FromFoundationEntityIdFieldNumber = 1;

	private int fromFoundationEntityId_;

	public const int FoundationCoreInfoFieldNumber = 6;

	private FoundationCoreInfo foundationCoreInfo_;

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
	public int FromFoundationEntityId
	{
		get
		{
			return fromFoundationEntityId_;
		}
		set
		{
			fromFoundationEntityId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FoundationCoreInfo FoundationCoreInfo
	{
		get
		{
			return foundationCoreInfo_;
		}
		set
		{
			foundationCoreInfo_ = value;
		}
	}

	public static FoundationCoreOperateResponse Create()
	{
		return new FoundationCoreOperateResponse();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FoundationCoreOperateResponse()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FoundationCoreOperateResponse(FoundationCoreOperateResponse other)
		: this()
	{
		errorCode_ = other.errorCode_;
		fromFoundationEntityId_ = other.fromFoundationEntityId_;
		foundationCoreInfo_ = ((other.foundationCoreInfo_ != null) ? other.foundationCoreInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FoundationCoreOperateResponse Clone()
	{
		return new FoundationCoreOperateResponse(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as FoundationCoreOperateResponse);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(FoundationCoreOperateResponse other)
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
		if (FromFoundationEntityId != other.FromFoundationEntityId)
		{
			return false;
		}
		if (!object.Equals(FoundationCoreInfo, other.FoundationCoreInfo))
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
		if (FromFoundationEntityId != 0)
		{
			num ^= FromFoundationEntityId.GetHashCode();
		}
		if (foundationCoreInfo_ != null)
		{
			num ^= FoundationCoreInfo.GetHashCode();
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
		if (FromFoundationEntityId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(FromFoundationEntityId);
		}
		if (ErrorCode != ErrorCode.Success)
		{
			output.WriteRawTag((byte)40);
			output.WriteEnum((int)ErrorCode);
		}
		if (foundationCoreInfo_ != null)
		{
			output.WriteRawTag((byte)50);
			output.WriteMessage((IMessage)(object)FoundationCoreInfo);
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
		if (FromFoundationEntityId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FromFoundationEntityId);
		}
		if (foundationCoreInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)FoundationCoreInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(FoundationCoreOperateResponse other)
	{
		if (other == null)
		{
			return;
		}
		if (other.ErrorCode != ErrorCode.Success)
		{
			ErrorCode = other.ErrorCode;
		}
		if (other.FromFoundationEntityId != 0)
		{
			FromFoundationEntityId = other.FromFoundationEntityId;
		}
		if (other.foundationCoreInfo_ != null)
		{
			if (foundationCoreInfo_ == null)
			{
				FoundationCoreInfo = new FoundationCoreInfo();
			}
			FoundationCoreInfo.MergeFrom(other.FoundationCoreInfo);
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
				FromFoundationEntityId = input.ReadInt32();
				break;
			case 40u:
				ErrorCode = (ErrorCode)input.ReadEnum();
				break;
			case 50u:
				if (foundationCoreInfo_ == null)
				{
					FoundationCoreInfo = new FoundationCoreInfo();
				}
				input.ReadMessage((IMessage)(object)FoundationCoreInfo);
				break;
			}
		}
	}
}
