using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.InstEntranceDetailResponse)]
public sealed class InstEntranceDetailResponse : IMessage<InstEntranceDetailResponse>, IMessage, IEquatable<InstEntranceDetailResponse>, IDeepCloneable<InstEntranceDetailResponse>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ErrorCodeFieldNumber = 11;

	private ErrorCode errorCode_;

	public const int EntranceIdFieldNumber = 15;

	private int entranceId_;

	public const int LimitEndTimeFieldNumber = 1;

	private long limitEndTime_;

	public const int InstDetailEntryListFieldNumber = 2;

	private static readonly FieldCodec<InstDetailEntry> _repeated_instDetailEntryList_codec = FieldCodec.ForMessage<InstDetailEntry>(18u, InstDetailEntry.Parser);

	private readonly RepeatedField<InstDetailEntry> instDetailEntryList_ = new RepeatedField<InstDetailEntry>();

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
	public int EntranceId
	{
		get
		{
			return entranceId_;
		}
		set
		{
			entranceId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long LimitEndTime
	{
		get
		{
			return limitEndTime_;
		}
		set
		{
			limitEndTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<InstDetailEntry> InstDetailEntryList => instDetailEntryList_;

	public static InstEntranceDetailResponse Create()
	{
		return new InstEntranceDetailResponse();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public InstEntranceDetailResponse()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public InstEntranceDetailResponse(InstEntranceDetailResponse other)
		: this()
	{
		errorCode_ = other.errorCode_;
		entranceId_ = other.entranceId_;
		limitEndTime_ = other.limitEndTime_;
		instDetailEntryList_ = other.instDetailEntryList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public InstEntranceDetailResponse Clone()
	{
		return new InstEntranceDetailResponse(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as InstEntranceDetailResponse);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(InstEntranceDetailResponse other)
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
		if (EntranceId != other.EntranceId)
		{
			return false;
		}
		if (LimitEndTime != other.LimitEndTime)
		{
			return false;
		}
		if (!instDetailEntryList_.Equals(other.instDetailEntryList_))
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
		if (EntranceId != 0)
		{
			num ^= EntranceId.GetHashCode();
		}
		if (LimitEndTime != 0L)
		{
			num ^= LimitEndTime.GetHashCode();
		}
		num ^= ((object)instDetailEntryList_).GetHashCode();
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
		if (LimitEndTime != 0L)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt64(LimitEndTime);
		}
		instDetailEntryList_.WriteTo(ref output, _repeated_instDetailEntryList_codec);
		if (ErrorCode != ErrorCode.Success)
		{
			output.WriteRawTag((byte)88);
			output.WriteEnum((int)ErrorCode);
		}
		if (EntranceId != 0)
		{
			output.WriteRawTag((byte)120);
			output.WriteInt32(EntranceId);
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
		if (EntranceId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EntranceId);
		}
		if (LimitEndTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(LimitEndTime);
		}
		num += instDetailEntryList_.CalculateSize(_repeated_instDetailEntryList_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(InstEntranceDetailResponse other)
	{
		if (other != null)
		{
			if (other.ErrorCode != ErrorCode.Success)
			{
				ErrorCode = other.ErrorCode;
			}
			if (other.EntranceId != 0)
			{
				EntranceId = other.EntranceId;
			}
			if (other.LimitEndTime != 0L)
			{
				LimitEndTime = other.LimitEndTime;
			}
			instDetailEntryList_.Add((IEnumerable<InstDetailEntry>)other.instDetailEntryList_);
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
				LimitEndTime = input.ReadInt64();
				break;
			case 18u:
				instDetailEntryList_.AddEntriesFrom(ref input, _repeated_instDetailEntryList_codec);
				break;
			case 88u:
				ErrorCode = (ErrorCode)input.ReadEnum();
				break;
			case 120u:
				EntranceId = input.ReadInt32();
				break;
			}
		}
	}
}
