using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.MotorFightRankListResponse)]
public sealed class MotorFightRankListResponse : IMessage<MotorFightRankListResponse>, IMessage, IEquatable<MotorFightRankListResponse>, IDeepCloneable<MotorFightRankListResponse>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ErrorCodeFieldNumber = 13;

	private ErrorCode errorCode_;

	public const int FriendDataFieldNumber = 2;

	private static readonly FieldCodec<MotorFightPlayerRankingInfo> _repeated_friendData_codec = FieldCodec.ForMessage<MotorFightPlayerRankingInfo>(18u, MotorFightPlayerRankingInfo.Parser);

	private readonly RepeatedField<MotorFightPlayerRankingInfo> friendData_ = new RepeatedField<MotorFightPlayerRankingInfo>();

	public const int SelfDataFieldNumber = 14;

	private MotorFightPlayerRankingInfo selfData_;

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
	public RepeatedField<MotorFightPlayerRankingInfo> FriendData => friendData_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotorFightPlayerRankingInfo SelfData
	{
		get
		{
			return selfData_;
		}
		set
		{
			selfData_ = value;
		}
	}

	public static MotorFightRankListResponse Create()
	{
		return new MotorFightRankListResponse();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotorFightRankListResponse()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotorFightRankListResponse(MotorFightRankListResponse other)
		: this()
	{
		errorCode_ = other.errorCode_;
		friendData_ = other.friendData_.Clone();
		selfData_ = ((other.selfData_ != null) ? other.selfData_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotorFightRankListResponse Clone()
	{
		return new MotorFightRankListResponse(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as MotorFightRankListResponse);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MotorFightRankListResponse other)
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
		if (!friendData_.Equals(other.friendData_))
		{
			return false;
		}
		if (!object.Equals(SelfData, other.SelfData))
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
		num ^= ((object)friendData_).GetHashCode();
		if (selfData_ != null)
		{
			num ^= SelfData.GetHashCode();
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
		friendData_.WriteTo(ref output, _repeated_friendData_codec);
		if (ErrorCode != ErrorCode.Success)
		{
			output.WriteRawTag((byte)104);
			output.WriteEnum((int)ErrorCode);
		}
		if (selfData_ != null)
		{
			output.WriteRawTag((byte)114);
			output.WriteMessage((IMessage)(object)SelfData);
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
		num += friendData_.CalculateSize(_repeated_friendData_codec);
		if (selfData_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)SelfData);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(MotorFightRankListResponse other)
	{
		if (other == null)
		{
			return;
		}
		if (other.ErrorCode != ErrorCode.Success)
		{
			ErrorCode = other.ErrorCode;
		}
		friendData_.Add((IEnumerable<MotorFightPlayerRankingInfo>)other.friendData_);
		if (other.selfData_ != null)
		{
			if (selfData_ == null)
			{
				SelfData = new MotorFightPlayerRankingInfo();
			}
			SelfData.MergeFrom(other.SelfData);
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
			case 18u:
				friendData_.AddEntriesFrom(ref input, _repeated_friendData_codec);
				break;
			case 104u:
				ErrorCode = (ErrorCode)input.ReadEnum();
				break;
			case 114u:
				if (selfData_ == null)
				{
					SelfData = new MotorFightPlayerRankingInfo();
				}
				input.ReadMessage((IMessage)(object)SelfData);
				break;
			}
		}
	}
}
