using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.SlashAndTowerInfoResponse)]
public sealed class SlashAndTowerInfoResponse : IMessage<SlashAndTowerInfoResponse>, IMessage, IEquatable<SlashAndTowerInfoResponse>, IDeepCloneable<SlashAndTowerInfoResponse>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ErrorCodeFieldNumber = 3;

	private ErrorCode errorCode_;

	public const int SlashLevelPlayInfosFieldNumber = 8;

	private static readonly FieldCodec<SlashLevelPlayInfo> _repeated_slashLevelPlayInfos_codec = FieldCodec.ForMessage<SlashLevelPlayInfo>(66u, SlashLevelPlayInfo.Parser);

	private readonly RepeatedField<SlashLevelPlayInfo> slashLevelPlayInfos_ = new RepeatedField<SlashLevelPlayInfo>();

	public const int ReceivedAwardFieldNumber = 14;

	private static readonly FieldCodec<int> _repeated_receivedAward_codec = FieldCodec.ForInt32(114u);

	private readonly RepeatedField<int> receivedAward_ = new RepeatedField<int>();

	public const int SeasonEndTimeFieldNumber = 12;

	private long seasonEndTime_;

	public const int UpdateSeasonFieldNumber = 11;

	private bool updateSeason_;

	public const int ExistEndlessRecordFieldNumber = 1;

	private bool existEndlessRecord_;

	public const int BuffCacheFieldNumber = 10;

	private static readonly FieldCodec<int> _repeated_buffCache_codec = FieldCodec.ForInt32(82u);

	private readonly RepeatedField<int> buffCache_ = new RepeatedField<int>();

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
	public RepeatedField<SlashLevelPlayInfo> SlashLevelPlayInfos => slashLevelPlayInfos_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> ReceivedAward => receivedAward_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long SeasonEndTime
	{
		get
		{
			return seasonEndTime_;
		}
		set
		{
			seasonEndTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool UpdateSeason
	{
		get
		{
			return updateSeason_;
		}
		set
		{
			updateSeason_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool ExistEndlessRecord
	{
		get
		{
			return existEndlessRecord_;
		}
		set
		{
			existEndlessRecord_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> BuffCache => buffCache_;

	public static SlashAndTowerInfoResponse Create()
	{
		return new SlashAndTowerInfoResponse();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SlashAndTowerInfoResponse()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SlashAndTowerInfoResponse(SlashAndTowerInfoResponse other)
		: this()
	{
		errorCode_ = other.errorCode_;
		slashLevelPlayInfos_ = other.slashLevelPlayInfos_.Clone();
		receivedAward_ = other.receivedAward_.Clone();
		seasonEndTime_ = other.seasonEndTime_;
		updateSeason_ = other.updateSeason_;
		existEndlessRecord_ = other.existEndlessRecord_;
		buffCache_ = other.buffCache_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SlashAndTowerInfoResponse Clone()
	{
		return new SlashAndTowerInfoResponse(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as SlashAndTowerInfoResponse);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(SlashAndTowerInfoResponse other)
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
		if (!slashLevelPlayInfos_.Equals(other.slashLevelPlayInfos_))
		{
			return false;
		}
		if (!receivedAward_.Equals(other.receivedAward_))
		{
			return false;
		}
		if (SeasonEndTime != other.SeasonEndTime)
		{
			return false;
		}
		if (UpdateSeason != other.UpdateSeason)
		{
			return false;
		}
		if (ExistEndlessRecord != other.ExistEndlessRecord)
		{
			return false;
		}
		if (!buffCache_.Equals(other.buffCache_))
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
		num ^= ((object)slashLevelPlayInfos_).GetHashCode();
		num ^= ((object)receivedAward_).GetHashCode();
		if (SeasonEndTime != 0L)
		{
			num ^= SeasonEndTime.GetHashCode();
		}
		if (UpdateSeason)
		{
			num ^= UpdateSeason.GetHashCode();
		}
		if (ExistEndlessRecord)
		{
			num ^= ExistEndlessRecord.GetHashCode();
		}
		num ^= ((object)buffCache_).GetHashCode();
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
		if (ExistEndlessRecord)
		{
			output.WriteRawTag((byte)8);
			output.WriteBool(ExistEndlessRecord);
		}
		if (ErrorCode != ErrorCode.Success)
		{
			output.WriteRawTag((byte)24);
			output.WriteEnum((int)ErrorCode);
		}
		slashLevelPlayInfos_.WriteTo(ref output, _repeated_slashLevelPlayInfos_codec);
		buffCache_.WriteTo(ref output, _repeated_buffCache_codec);
		if (UpdateSeason)
		{
			output.WriteRawTag((byte)88);
			output.WriteBool(UpdateSeason);
		}
		if (SeasonEndTime != 0L)
		{
			output.WriteRawTag((byte)96);
			output.WriteInt64(SeasonEndTime);
		}
		receivedAward_.WriteTo(ref output, _repeated_receivedAward_codec);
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
		num += slashLevelPlayInfos_.CalculateSize(_repeated_slashLevelPlayInfos_codec);
		num += receivedAward_.CalculateSize(_repeated_receivedAward_codec);
		if (SeasonEndTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(SeasonEndTime);
		}
		if (UpdateSeason)
		{
			num += 2;
		}
		if (ExistEndlessRecord)
		{
			num += 2;
		}
		num += buffCache_.CalculateSize(_repeated_buffCache_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(SlashAndTowerInfoResponse other)
	{
		if (other != null)
		{
			if (other.ErrorCode != ErrorCode.Success)
			{
				ErrorCode = other.ErrorCode;
			}
			slashLevelPlayInfos_.Add((IEnumerable<SlashLevelPlayInfo>)other.slashLevelPlayInfos_);
			receivedAward_.Add((IEnumerable<int>)other.receivedAward_);
			if (other.SeasonEndTime != 0L)
			{
				SeasonEndTime = other.SeasonEndTime;
			}
			if (other.UpdateSeason)
			{
				UpdateSeason = other.UpdateSeason;
			}
			if (other.ExistEndlessRecord)
			{
				ExistEndlessRecord = other.ExistEndlessRecord;
			}
			buffCache_.Add((IEnumerable<int>)other.buffCache_);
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
				ExistEndlessRecord = input.ReadBool();
				break;
			case 24u:
				ErrorCode = (ErrorCode)input.ReadEnum();
				break;
			case 66u:
				slashLevelPlayInfos_.AddEntriesFrom(ref input, _repeated_slashLevelPlayInfos_codec);
				break;
			case 80u:
			case 82u:
				buffCache_.AddEntriesFrom(ref input, _repeated_buffCache_codec);
				break;
			case 88u:
				UpdateSeason = input.ReadBool();
				break;
			case 96u:
				SeasonEndTime = input.ReadInt64();
				break;
			case 112u:
			case 114u:
				receivedAward_.AddEntriesFrom(ref input, _repeated_receivedAward_codec);
				break;
			}
		}
	}
}
