using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.MutiplayerTeamRefreshNearListResponse)]
public sealed class MutiplayerTeamRefreshNearListResponse : IMessage<MutiplayerTeamRefreshNearListResponse>, IMessage, IEquatable<MutiplayerTeamRefreshNearListResponse>, IDeepCloneable<MutiplayerTeamRefreshNearListResponse>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ErrorCodeFieldNumber = 10;

	private ErrorCode errorCode_;

	public const int NextRefreshTimeFieldNumber = 13;

	private int nextRefreshTime_;

	public const int InfoListFieldNumber = 2;

	private static readonly FieldCodec<MutiplayerInfo> _repeated_infoList_codec = FieldCodec.ForMessage<MutiplayerInfo>(18u, MutiplayerInfo.Parser);

	private readonly RepeatedField<MutiplayerInfo> infoList_ = new RepeatedField<MutiplayerInfo>();

	public const int ErrorParamsFieldNumber = 12;

	private static readonly FieldCodec<string> _repeated_errorParams_codec = FieldCodec.ForString(98u);

	private readonly RepeatedField<string> errorParams_ = new RepeatedField<string>();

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
	public int NextRefreshTime
	{
		get
		{
			return nextRefreshTime_;
		}
		set
		{
			nextRefreshTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<MutiplayerInfo> InfoList => infoList_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<string> ErrorParams => errorParams_;

	public static MutiplayerTeamRefreshNearListResponse Create()
	{
		return new MutiplayerTeamRefreshNearListResponse();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MutiplayerTeamRefreshNearListResponse()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MutiplayerTeamRefreshNearListResponse(MutiplayerTeamRefreshNearListResponse other)
		: this()
	{
		errorCode_ = other.errorCode_;
		nextRefreshTime_ = other.nextRefreshTime_;
		infoList_ = other.infoList_.Clone();
		errorParams_ = other.errorParams_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MutiplayerTeamRefreshNearListResponse Clone()
	{
		return new MutiplayerTeamRefreshNearListResponse(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as MutiplayerTeamRefreshNearListResponse);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MutiplayerTeamRefreshNearListResponse other)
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
		if (NextRefreshTime != other.NextRefreshTime)
		{
			return false;
		}
		if (!infoList_.Equals(other.infoList_))
		{
			return false;
		}
		if (!errorParams_.Equals(other.errorParams_))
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
		if (NextRefreshTime != 0)
		{
			num ^= NextRefreshTime.GetHashCode();
		}
		num ^= ((object)infoList_).GetHashCode();
		num ^= ((object)errorParams_).GetHashCode();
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
		infoList_.WriteTo(ref output, _repeated_infoList_codec);
		if (ErrorCode != ErrorCode.Success)
		{
			output.WriteRawTag((byte)80);
			output.WriteEnum((int)ErrorCode);
		}
		errorParams_.WriteTo(ref output, _repeated_errorParams_codec);
		if (NextRefreshTime != 0)
		{
			output.WriteRawTag((byte)104);
			output.WriteInt32(NextRefreshTime);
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
		if (NextRefreshTime != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NextRefreshTime);
		}
		num += infoList_.CalculateSize(_repeated_infoList_codec);
		num += errorParams_.CalculateSize(_repeated_errorParams_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(MutiplayerTeamRefreshNearListResponse other)
	{
		if (other != null)
		{
			if (other.ErrorCode != ErrorCode.Success)
			{
				ErrorCode = other.ErrorCode;
			}
			if (other.NextRefreshTime != 0)
			{
				NextRefreshTime = other.NextRefreshTime;
			}
			infoList_.Add((IEnumerable<MutiplayerInfo>)other.infoList_);
			errorParams_.Add((IEnumerable<string>)other.errorParams_);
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
			case 18u:
				infoList_.AddEntriesFrom(ref input, _repeated_infoList_codec);
				break;
			case 80u:
				ErrorCode = (ErrorCode)input.ReadEnum();
				break;
			case 98u:
				errorParams_.AddEntriesFrom(ref input, _repeated_errorParams_codec);
				break;
			case 104u:
				NextRefreshTime = input.ReadInt32();
				break;
			}
		}
	}
}
