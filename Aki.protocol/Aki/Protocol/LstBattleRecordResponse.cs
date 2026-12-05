using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.LstBattleRecordResponse)]
public sealed class LstBattleRecordResponse : IMessage<LstBattleRecordResponse>, IMessage, IEquatable<LstBattleRecordResponse>, IDeepCloneable<LstBattleRecordResponse>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ErrorCodeFieldNumber = 15;

	private ErrorCode errorCode_;

	public const int LstLevelInfosFieldNumber = 11;

	private static readonly FieldCodec<LstLevelInfo> _repeated_lstLevelInfos_codec = FieldCodec.ForMessage<LstLevelInfo>(90u, LstLevelInfo.Parser);

	private readonly RepeatedField<LstLevelInfo> lstLevelInfos_ = new RepeatedField<LstLevelInfo>();

	public const int LastTotalRewardCountFieldNumber = 13;

	private int lastTotalRewardCount_;

	public const int LastCanRewardCountFieldNumber = 5;

	private int lastCanRewardCount_;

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
	public RepeatedField<LstLevelInfo> LstLevelInfos => lstLevelInfos_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int LastTotalRewardCount
	{
		get
		{
			return lastTotalRewardCount_;
		}
		set
		{
			lastTotalRewardCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int LastCanRewardCount
	{
		get
		{
			return lastCanRewardCount_;
		}
		set
		{
			lastCanRewardCount_ = value;
		}
	}

	public static LstBattleRecordResponse Create()
	{
		return new LstBattleRecordResponse();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LstBattleRecordResponse()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LstBattleRecordResponse(LstBattleRecordResponse other)
		: this()
	{
		errorCode_ = other.errorCode_;
		lstLevelInfos_ = other.lstLevelInfos_.Clone();
		lastTotalRewardCount_ = other.lastTotalRewardCount_;
		lastCanRewardCount_ = other.lastCanRewardCount_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LstBattleRecordResponse Clone()
	{
		return new LstBattleRecordResponse(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as LstBattleRecordResponse);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(LstBattleRecordResponse other)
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
		if (!lstLevelInfos_.Equals(other.lstLevelInfos_))
		{
			return false;
		}
		if (LastTotalRewardCount != other.LastTotalRewardCount)
		{
			return false;
		}
		if (LastCanRewardCount != other.LastCanRewardCount)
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
		num ^= ((object)lstLevelInfos_).GetHashCode();
		if (LastTotalRewardCount != 0)
		{
			num ^= LastTotalRewardCount.GetHashCode();
		}
		if (LastCanRewardCount != 0)
		{
			num ^= LastCanRewardCount.GetHashCode();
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
		if (LastCanRewardCount != 0)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt32(LastCanRewardCount);
		}
		lstLevelInfos_.WriteTo(ref output, _repeated_lstLevelInfos_codec);
		if (LastTotalRewardCount != 0)
		{
			output.WriteRawTag((byte)104);
			output.WriteInt32(LastTotalRewardCount);
		}
		if (ErrorCode != ErrorCode.Success)
		{
			output.WriteRawTag((byte)120);
			output.WriteEnum((int)ErrorCode);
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
		num += lstLevelInfos_.CalculateSize(_repeated_lstLevelInfos_codec);
		if (LastTotalRewardCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LastTotalRewardCount);
		}
		if (LastCanRewardCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LastCanRewardCount);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(LstBattleRecordResponse other)
	{
		if (other != null)
		{
			if (other.ErrorCode != ErrorCode.Success)
			{
				ErrorCode = other.ErrorCode;
			}
			lstLevelInfos_.Add((IEnumerable<LstLevelInfo>)other.lstLevelInfos_);
			if (other.LastTotalRewardCount != 0)
			{
				LastTotalRewardCount = other.LastTotalRewardCount;
			}
			if (other.LastCanRewardCount != 0)
			{
				LastCanRewardCount = other.LastCanRewardCount;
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
			case 40u:
				LastCanRewardCount = input.ReadInt32();
				break;
			case 90u:
				lstLevelInfos_.AddEntriesFrom(ref input, _repeated_lstLevelInfos_codec);
				break;
			case 104u:
				LastTotalRewardCount = input.ReadInt32();
				break;
			case 120u:
				ErrorCode = (ErrorCode)input.ReadEnum();
				break;
			}
		}
	}
}
