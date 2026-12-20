using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.EndLessHistoryResponse)]
public sealed class EndLessHistoryResponse : IMessage<EndLessHistoryResponse>, IMessage, IEquatable<EndLessHistoryResponse>, IDeepCloneable<EndLessHistoryResponse>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ErrorCodeFieldNumber = 7;

	private ErrorCode errorCode_;

	public const int NowSeasonRecordFieldNumber = 6;

	private EndlessBattleRecord nowSeasonRecord_;

	public const int HistoryRecordFieldNumber = 14;

	private EndlessBattleRecord historyRecord_;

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
	public EndlessBattleRecord NowSeasonRecord
	{
		get
		{
			return nowSeasonRecord_;
		}
		set
		{
			nowSeasonRecord_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EndlessBattleRecord HistoryRecord
	{
		get
		{
			return historyRecord_;
		}
		set
		{
			historyRecord_ = value;
		}
	}

	public static EndLessHistoryResponse Create()
	{
		return new EndLessHistoryResponse();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EndLessHistoryResponse()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EndLessHistoryResponse(EndLessHistoryResponse other)
		: this()
	{
		errorCode_ = other.errorCode_;
		nowSeasonRecord_ = ((other.nowSeasonRecord_ != null) ? other.nowSeasonRecord_.Clone() : null);
		historyRecord_ = ((other.historyRecord_ != null) ? other.historyRecord_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EndLessHistoryResponse Clone()
	{
		return new EndLessHistoryResponse(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as EndLessHistoryResponse);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(EndLessHistoryResponse other)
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
		if (!object.Equals(NowSeasonRecord, other.NowSeasonRecord))
		{
			return false;
		}
		if (!object.Equals(HistoryRecord, other.HistoryRecord))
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
		if (nowSeasonRecord_ != null)
		{
			num ^= NowSeasonRecord.GetHashCode();
		}
		if (historyRecord_ != null)
		{
			num ^= HistoryRecord.GetHashCode();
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
		if (nowSeasonRecord_ != null)
		{
			output.WriteRawTag((byte)50);
			output.WriteMessage((IMessage)(object)NowSeasonRecord);
		}
		if (ErrorCode != ErrorCode.Success)
		{
			output.WriteRawTag((byte)56);
			output.WriteEnum((int)ErrorCode);
		}
		if (historyRecord_ != null)
		{
			output.WriteRawTag((byte)114);
			output.WriteMessage((IMessage)(object)HistoryRecord);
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
		if (nowSeasonRecord_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)NowSeasonRecord);
		}
		if (historyRecord_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)HistoryRecord);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(EndLessHistoryResponse other)
	{
		if (other == null)
		{
			return;
		}
		if (other.ErrorCode != ErrorCode.Success)
		{
			ErrorCode = other.ErrorCode;
		}
		if (other.nowSeasonRecord_ != null)
		{
			if (nowSeasonRecord_ == null)
			{
				NowSeasonRecord = new EndlessBattleRecord();
			}
			NowSeasonRecord.MergeFrom(other.NowSeasonRecord);
		}
		if (other.historyRecord_ != null)
		{
			if (historyRecord_ == null)
			{
				HistoryRecord = new EndlessBattleRecord();
			}
			HistoryRecord.MergeFrom(other.HistoryRecord);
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
			case 50u:
				if (nowSeasonRecord_ == null)
				{
					NowSeasonRecord = new EndlessBattleRecord();
				}
				input.ReadMessage((IMessage)(object)NowSeasonRecord);
				break;
			case 56u:
				ErrorCode = (ErrorCode)input.ReadEnum();
				break;
			case 114u:
				if (historyRecord_ == null)
				{
					HistoryRecord = new EndlessBattleRecord();
				}
				input.ReadMessage((IMessage)(object)HistoryRecord);
				break;
			}
		}
	}
}
