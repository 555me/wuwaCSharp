using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.RoguelikeLastInfoResponse)]
public sealed class RoguelikeLastInfoResponse : IMessage<RoguelikeLastInfoResponse>, IMessage, IEquatable<RoguelikeLastInfoResponse>, IDeepCloneable<RoguelikeLastInfoResponse>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ErrorCodeFieldNumber = 7;

	private ErrorCode errorCode_;

	public const int HasDataFieldNumber = 15;

	private bool hasData_;

	public const int RoguelikeLastInfosFieldNumber = 14;

	private static readonly FieldCodec<RoguelikeLastInfo> _repeated_roguelikeLastInfos_codec = FieldCodec.ForMessage<RoguelikeLastInfo>(114u, RoguelikeLastInfo.Parser);

	private readonly RepeatedField<RoguelikeLastInfo> roguelikeLastInfos_ = new RepeatedField<RoguelikeLastInfo>();

	public const int TempRogueArchiveInfoFieldNumber = 5;

	private RogueArchiveInfo tempRogueArchiveInfo_;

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
	public bool HasData
	{
		get
		{
			return hasData_;
		}
		set
		{
			hasData_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<RoguelikeLastInfo> RoguelikeLastInfos => roguelikeLastInfos_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueArchiveInfo TempRogueArchiveInfo
	{
		get
		{
			return tempRogueArchiveInfo_;
		}
		set
		{
			tempRogueArchiveInfo_ = value;
		}
	}

	public static RoguelikeLastInfoResponse Create()
	{
		return new RoguelikeLastInfoResponse();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoguelikeLastInfoResponse()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoguelikeLastInfoResponse(RoguelikeLastInfoResponse other)
		: this()
	{
		errorCode_ = other.errorCode_;
		hasData_ = other.hasData_;
		roguelikeLastInfos_ = other.roguelikeLastInfos_.Clone();
		tempRogueArchiveInfo_ = ((other.tempRogueArchiveInfo_ != null) ? other.tempRogueArchiveInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoguelikeLastInfoResponse Clone()
	{
		return new RoguelikeLastInfoResponse(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RoguelikeLastInfoResponse);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RoguelikeLastInfoResponse other)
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
		if (HasData != other.HasData)
		{
			return false;
		}
		if (!roguelikeLastInfos_.Equals(other.roguelikeLastInfos_))
		{
			return false;
		}
		if (!object.Equals(TempRogueArchiveInfo, other.TempRogueArchiveInfo))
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
		if (HasData)
		{
			num ^= HasData.GetHashCode();
		}
		num ^= ((object)roguelikeLastInfos_).GetHashCode();
		if (tempRogueArchiveInfo_ != null)
		{
			num ^= TempRogueArchiveInfo.GetHashCode();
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
		if (tempRogueArchiveInfo_ != null)
		{
			output.WriteRawTag((byte)42);
			output.WriteMessage((IMessage)(object)TempRogueArchiveInfo);
		}
		if (ErrorCode != ErrorCode.Success)
		{
			output.WriteRawTag((byte)56);
			output.WriteEnum((int)ErrorCode);
		}
		roguelikeLastInfos_.WriteTo(ref output, _repeated_roguelikeLastInfos_codec);
		if (HasData)
		{
			output.WriteRawTag((byte)120);
			output.WriteBool(HasData);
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
		if (HasData)
		{
			num += 2;
		}
		num += roguelikeLastInfos_.CalculateSize(_repeated_roguelikeLastInfos_codec);
		if (tempRogueArchiveInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)TempRogueArchiveInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RoguelikeLastInfoResponse other)
	{
		if (other == null)
		{
			return;
		}
		if (other.ErrorCode != ErrorCode.Success)
		{
			ErrorCode = other.ErrorCode;
		}
		if (other.HasData)
		{
			HasData = other.HasData;
		}
		roguelikeLastInfos_.Add((IEnumerable<RoguelikeLastInfo>)other.roguelikeLastInfos_);
		if (other.tempRogueArchiveInfo_ != null)
		{
			if (tempRogueArchiveInfo_ == null)
			{
				TempRogueArchiveInfo = new RogueArchiveInfo();
			}
			TempRogueArchiveInfo.MergeFrom(other.TempRogueArchiveInfo);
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
			case 42u:
				if (tempRogueArchiveInfo_ == null)
				{
					TempRogueArchiveInfo = new RogueArchiveInfo();
				}
				input.ReadMessage((IMessage)(object)TempRogueArchiveInfo);
				break;
			case 56u:
				ErrorCode = (ErrorCode)input.ReadEnum();
				break;
			case 114u:
				roguelikeLastInfos_.AddEntriesFrom(ref input, _repeated_roguelikeLastInfos_codec);
				break;
			case 120u:
				HasData = input.ReadBool();
				break;
			}
		}
	}
}
