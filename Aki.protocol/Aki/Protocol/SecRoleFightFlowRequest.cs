using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.SecRoleFightFlowRequest)]
public sealed class SecRoleFightFlowRequest : IMessage<SecRoleFightFlowRequest>, IMessage, IEquatable<SecRoleFightFlowRequest>, IDeepCloneable<SecRoleFightFlowRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int LogIdFieldNumber = 7;

	private long logId_;

	public const int ClientTimeFieldNumber = 15;

	private string clientTime_ = "";

	public const int SecRoleFightFlowDataListFieldNumber = 13;

	private static readonly FieldCodec<SecRoleFightFlowData> _repeated_secRoleFightFlowDataList_codec = FieldCodec.ForMessage<SecRoleFightFlowData>(106u, SecRoleFightFlowData.Parser);

	private readonly RepeatedField<SecRoleFightFlowData> secRoleFightFlowDataList_ = new RepeatedField<SecRoleFightFlowData>();

	public const int LogTypeFieldNumber = 2;

	private AceBattleAntiCheatingLogType logType_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long LogId
	{
		get
		{
			return logId_;
		}
		set
		{
			logId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string ClientTime
	{
		get
		{
			return clientTime_;
		}
		set
		{
			clientTime_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<SecRoleFightFlowData> SecRoleFightFlowDataList => secRoleFightFlowDataList_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AceBattleAntiCheatingLogType LogType
	{
		get
		{
			return logType_;
		}
		set
		{
			logType_ = value;
		}
	}

	public static SecRoleFightFlowRequest Create()
	{
		return new SecRoleFightFlowRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SecRoleFightFlowRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SecRoleFightFlowRequest(SecRoleFightFlowRequest other)
		: this()
	{
		logId_ = other.logId_;
		clientTime_ = other.clientTime_;
		secRoleFightFlowDataList_ = other.secRoleFightFlowDataList_.Clone();
		logType_ = other.logType_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SecRoleFightFlowRequest Clone()
	{
		return new SecRoleFightFlowRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as SecRoleFightFlowRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(SecRoleFightFlowRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (LogId != other.LogId)
		{
			return false;
		}
		if (ClientTime != other.ClientTime)
		{
			return false;
		}
		if (!secRoleFightFlowDataList_.Equals(other.secRoleFightFlowDataList_))
		{
			return false;
		}
		if (LogType != other.LogType)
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
		if (LogId != 0L)
		{
			num ^= LogId.GetHashCode();
		}
		if (ClientTime.Length != 0)
		{
			num ^= ClientTime.GetHashCode();
		}
		num ^= ((object)secRoleFightFlowDataList_).GetHashCode();
		if (LogType != AceBattleAntiCheatingLogType.LogTypeSecGetReportData2Flow)
		{
			num ^= LogType.GetHashCode();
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
		if (LogType != AceBattleAntiCheatingLogType.LogTypeSecGetReportData2Flow)
		{
			output.WriteRawTag((byte)16);
			output.WriteEnum((int)LogType);
		}
		if (LogId != 0L)
		{
			output.WriteRawTag((byte)56);
			output.WriteInt64(LogId);
		}
		secRoleFightFlowDataList_.WriteTo(ref output, _repeated_secRoleFightFlowDataList_codec);
		if (ClientTime.Length != 0)
		{
			output.WriteRawTag((byte)122);
			output.WriteString(ClientTime);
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
		if (LogId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(LogId);
		}
		if (ClientTime.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ClientTime);
		}
		num += secRoleFightFlowDataList_.CalculateSize(_repeated_secRoleFightFlowDataList_codec);
		if (LogType != AceBattleAntiCheatingLogType.LogTypeSecGetReportData2Flow)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)LogType);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(SecRoleFightFlowRequest other)
	{
		if (other != null)
		{
			if (other.LogId != 0L)
			{
				LogId = other.LogId;
			}
			if (other.ClientTime.Length != 0)
			{
				ClientTime = other.ClientTime;
			}
			secRoleFightFlowDataList_.Add((IEnumerable<SecRoleFightFlowData>)other.secRoleFightFlowDataList_);
			if (other.LogType != AceBattleAntiCheatingLogType.LogTypeSecGetReportData2Flow)
			{
				LogType = other.LogType;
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
			case 16u:
				LogType = (AceBattleAntiCheatingLogType)input.ReadEnum();
				break;
			case 56u:
				LogId = input.ReadInt64();
				break;
			case 106u:
				secRoleFightFlowDataList_.AddEntriesFrom(ref input, _repeated_secRoleFightFlowDataList_codec);
				break;
			case 122u:
				ClientTime = input.ReadString();
				break;
			}
		}
	}
}
