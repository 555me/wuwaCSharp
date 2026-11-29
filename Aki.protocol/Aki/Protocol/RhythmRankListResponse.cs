using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.RhythmRankListResponse)]
public sealed class RhythmRankListResponse : IMessage<RhythmRankListResponse>, IMessage, IEquatable<RhythmRankListResponse>, IDeepCloneable<RhythmRankListResponse>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ErrorCodeFieldNumber = 1;

	private ErrorCode errorCode_;

	public const int FriendDataFieldNumber = 13;

	private static readonly FieldCodec<RhythmPlayerRankingInfo> _repeated_friendData_codec = FieldCodec.ForMessage<RhythmPlayerRankingInfo>(106u, RhythmPlayerRankingInfo.Parser);

	private readonly RepeatedField<RhythmPlayerRankingInfo> friendData_ = new RepeatedField<RhythmPlayerRankingInfo>();

	public const int SelfDataFieldNumber = 14;

	private RhythmPlayerRankingInfo selfData_;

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
	public RepeatedField<RhythmPlayerRankingInfo> FriendData => friendData_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RhythmPlayerRankingInfo SelfData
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

	public static RhythmRankListResponse Create()
	{
		return new RhythmRankListResponse();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RhythmRankListResponse()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RhythmRankListResponse(RhythmRankListResponse other)
		: this()
	{
		errorCode_ = other.errorCode_;
		friendData_ = other.friendData_.Clone();
		selfData_ = ((other.selfData_ != null) ? other.selfData_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RhythmRankListResponse Clone()
	{
		return new RhythmRankListResponse(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RhythmRankListResponse);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RhythmRankListResponse other)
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
		if (ErrorCode != ErrorCode.Success)
		{
			output.WriteRawTag((byte)8);
			output.WriteEnum((int)ErrorCode);
		}
		friendData_.WriteTo(ref output, _repeated_friendData_codec);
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
	public void MergeFrom(RhythmRankListResponse other)
	{
		if (other == null)
		{
			return;
		}
		if (other.ErrorCode != ErrorCode.Success)
		{
			ErrorCode = other.ErrorCode;
		}
		friendData_.Add((IEnumerable<RhythmPlayerRankingInfo>)other.friendData_);
		if (other.selfData_ != null)
		{
			if (selfData_ == null)
			{
				SelfData = new RhythmPlayerRankingInfo();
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
			case 8u:
				ErrorCode = (ErrorCode)input.ReadEnum();
				break;
			case 106u:
				friendData_.AddEntriesFrom(ref input, _repeated_friendData_codec);
				break;
			case 114u:
				if (selfData_ == null)
				{
					SelfData = new RhythmPlayerRankingInfo();
				}
				input.ReadMessage((IMessage)(object)SelfData);
				break;
			}
		}
	}
}
