using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.GachaInfoResponse)]
public sealed class GachaInfoResponse : IMessage<GachaInfoResponse>, IMessage, IEquatable<GachaInfoResponse>, IDeepCloneable<GachaInfoResponse>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ErrorCodeFieldNumber = 2;

	private ErrorCode errorCode_;

	public const int GachaInfosFieldNumber = 5;

	private static readonly FieldCodec<GachaInfo> _repeated_gachaInfos_codec = FieldCodec.ForMessage<GachaInfo>(42u, GachaInfo.Parser);

	private readonly RepeatedField<GachaInfo> gachaInfos_ = new RepeatedField<GachaInfo>();

	public const int DailyTotalLeftTimesFieldNumber = 10;

	private int dailyTotalLeftTimes_;

	public const int RecordIdFieldNumber = 9;

	private string recordId_ = "";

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
	public RepeatedField<GachaInfo> GachaInfos => gachaInfos_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int DailyTotalLeftTimes
	{
		get
		{
			return dailyTotalLeftTimes_;
		}
		set
		{
			dailyTotalLeftTimes_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string RecordId
	{
		get
		{
			return recordId_;
		}
		set
		{
			recordId_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	public static GachaInfoResponse Create()
	{
		return new GachaInfoResponse();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GachaInfoResponse()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GachaInfoResponse(GachaInfoResponse other)
		: this()
	{
		errorCode_ = other.errorCode_;
		gachaInfos_ = other.gachaInfos_.Clone();
		dailyTotalLeftTimes_ = other.dailyTotalLeftTimes_;
		recordId_ = other.recordId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GachaInfoResponse Clone()
	{
		return new GachaInfoResponse(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as GachaInfoResponse);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(GachaInfoResponse other)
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
		if (!gachaInfos_.Equals(other.gachaInfos_))
		{
			return false;
		}
		if (DailyTotalLeftTimes != other.DailyTotalLeftTimes)
		{
			return false;
		}
		if (RecordId != other.RecordId)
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
		num ^= ((object)gachaInfos_).GetHashCode();
		if (DailyTotalLeftTimes != 0)
		{
			num ^= DailyTotalLeftTimes.GetHashCode();
		}
		if (RecordId.Length != 0)
		{
			num ^= RecordId.GetHashCode();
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
			output.WriteRawTag((byte)16);
			output.WriteEnum((int)ErrorCode);
		}
		gachaInfos_.WriteTo(ref output, _repeated_gachaInfos_codec);
		if (RecordId.Length != 0)
		{
			output.WriteRawTag((byte)74);
			output.WriteString(RecordId);
		}
		if (DailyTotalLeftTimes != 0)
		{
			output.WriteRawTag((byte)80);
			output.WriteInt32(DailyTotalLeftTimes);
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
		num += gachaInfos_.CalculateSize(_repeated_gachaInfos_codec);
		if (DailyTotalLeftTimes != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DailyTotalLeftTimes);
		}
		if (RecordId.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(RecordId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(GachaInfoResponse other)
	{
		if (other != null)
		{
			if (other.ErrorCode != ErrorCode.Success)
			{
				ErrorCode = other.ErrorCode;
			}
			gachaInfos_.Add((IEnumerable<GachaInfo>)other.gachaInfos_);
			if (other.DailyTotalLeftTimes != 0)
			{
				DailyTotalLeftTimes = other.DailyTotalLeftTimes;
			}
			if (other.RecordId.Length != 0)
			{
				RecordId = other.RecordId;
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
				ErrorCode = (ErrorCode)input.ReadEnum();
				break;
			case 42u:
				gachaInfos_.AddEntriesFrom(ref input, _repeated_gachaInfos_codec);
				break;
			case 74u:
				RecordId = input.ReadString();
				break;
			case 80u:
				DailyTotalLeftTimes = input.ReadInt32();
				break;
			}
		}
	}
}
