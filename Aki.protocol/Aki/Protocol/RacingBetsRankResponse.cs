using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.RacingBetsRankResponse)]
public sealed class RacingBetsRankResponse : IMessage<RacingBetsRankResponse>, IMessage, IEquatable<RacingBetsRankResponse>, IDeepCloneable<RacingBetsRankResponse>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ErrorCodeFieldNumber = 3;

	private ErrorCode errorCode_;

	public const int PlayerInfoFieldNumber = 12;

	private static readonly FieldCodec<RacingBetRankPlayerInfo> _repeated_playerInfo_codec = FieldCodec.ForMessage<RacingBetRankPlayerInfo>(98u, RacingBetRankPlayerInfo.Parser);

	private readonly RepeatedField<RacingBetRankPlayerInfo> playerInfo_ = new RepeatedField<RacingBetRankPlayerInfo>();

	public const int StatusFieldNumber = 7;

	private RacingBetsRankStatus status_;

	public const int PercentScoreFieldNumber = 8;

	private int percentScore_;

	public const int SelfDataFieldNumber = 14;

	private RacingBetRankSelfData selfData_;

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
	public RepeatedField<RacingBetRankPlayerInfo> PlayerInfo => playerInfo_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RacingBetsRankStatus Status
	{
		get
		{
			return status_;
		}
		set
		{
			status_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int PercentScore
	{
		get
		{
			return percentScore_;
		}
		set
		{
			percentScore_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RacingBetRankSelfData SelfData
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

	public static RacingBetsRankResponse Create()
	{
		return new RacingBetsRankResponse();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RacingBetsRankResponse()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RacingBetsRankResponse(RacingBetsRankResponse other)
		: this()
	{
		errorCode_ = other.errorCode_;
		playerInfo_ = other.playerInfo_.Clone();
		status_ = other.status_;
		percentScore_ = other.percentScore_;
		selfData_ = ((other.selfData_ != null) ? other.selfData_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RacingBetsRankResponse Clone()
	{
		return new RacingBetsRankResponse(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RacingBetsRankResponse);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RacingBetsRankResponse other)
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
		if (!playerInfo_.Equals(other.playerInfo_))
		{
			return false;
		}
		if (Status != other.Status)
		{
			return false;
		}
		if (PercentScore != other.PercentScore)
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
		num ^= ((object)playerInfo_).GetHashCode();
		if (Status != RacingBetsRankStatus.Rank)
		{
			num ^= Status.GetHashCode();
		}
		if (PercentScore != 0)
		{
			num ^= PercentScore.GetHashCode();
		}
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
			output.WriteRawTag((byte)24);
			output.WriteEnum((int)ErrorCode);
		}
		if (Status != RacingBetsRankStatus.Rank)
		{
			output.WriteRawTag((byte)56);
			output.WriteEnum((int)Status);
		}
		if (PercentScore != 0)
		{
			output.WriteRawTag((byte)64);
			output.WriteInt32(PercentScore);
		}
		playerInfo_.WriteTo(ref output, _repeated_playerInfo_codec);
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
		num += playerInfo_.CalculateSize(_repeated_playerInfo_codec);
		if (Status != RacingBetsRankStatus.Rank)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Status);
		}
		if (PercentScore != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PercentScore);
		}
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
	public void MergeFrom(RacingBetsRankResponse other)
	{
		if (other == null)
		{
			return;
		}
		if (other.ErrorCode != ErrorCode.Success)
		{
			ErrorCode = other.ErrorCode;
		}
		playerInfo_.Add((IEnumerable<RacingBetRankPlayerInfo>)other.playerInfo_);
		if (other.Status != RacingBetsRankStatus.Rank)
		{
			Status = other.Status;
		}
		if (other.PercentScore != 0)
		{
			PercentScore = other.PercentScore;
		}
		if (other.selfData_ != null)
		{
			if (selfData_ == null)
			{
				SelfData = new RacingBetRankSelfData();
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
			case 24u:
				ErrorCode = (ErrorCode)input.ReadEnum();
				break;
			case 56u:
				Status = (RacingBetsRankStatus)input.ReadEnum();
				break;
			case 64u:
				PercentScore = input.ReadInt32();
				break;
			case 98u:
				playerInfo_.AddEntriesFrom(ref input, _repeated_playerInfo_codec);
				break;
			case 114u:
				if (selfData_ == null)
				{
					SelfData = new RacingBetRankSelfData();
				}
				input.ReadMessage((IMessage)(object)SelfData);
				break;
			}
		}
	}
}
