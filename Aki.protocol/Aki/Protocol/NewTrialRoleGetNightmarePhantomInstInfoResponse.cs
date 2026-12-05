using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.NewTrialRoleGetNightmarePhantomInstInfoResponse)]
public sealed class NewTrialRoleGetNightmarePhantomInstInfoResponse : IMessage<NewTrialRoleGetNightmarePhantomInstInfoResponse>, IMessage, IEquatable<NewTrialRoleGetNightmarePhantomInstInfoResponse>, IDeepCloneable<NewTrialRoleGetNightmarePhantomInstInfoResponse>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int CodeFieldNumber = 1;

	private ErrorCode code_;

	public const int InsInfoListFieldNumber = 4;

	private static readonly FieldCodec<NightmarePhantomInstInfo> _repeated_insInfoList_codec = FieldCodec.ForMessage<NightmarePhantomInstInfo>(34u, NightmarePhantomInstInfo.Parser);

	private readonly RepeatedField<NightmarePhantomInstInfo> insInfoList_ = new RepeatedField<NightmarePhantomInstInfo>();

	public const int SaveInsIdListFieldNumber = 7;

	private static readonly FieldCodec<int> _repeated_saveInsIdList_codec = FieldCodec.ForInt32(58u);

	private readonly RepeatedField<int> saveInsIdList_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ErrorCode Code
	{
		get
		{
			return code_;
		}
		set
		{
			code_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<NightmarePhantomInstInfo> InsInfoList => insInfoList_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> SaveInsIdList => saveInsIdList_;

	public static NewTrialRoleGetNightmarePhantomInstInfoResponse Create()
	{
		return new NewTrialRoleGetNightmarePhantomInstInfoResponse();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NewTrialRoleGetNightmarePhantomInstInfoResponse()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NewTrialRoleGetNightmarePhantomInstInfoResponse(NewTrialRoleGetNightmarePhantomInstInfoResponse other)
		: this()
	{
		code_ = other.code_;
		insInfoList_ = other.insInfoList_.Clone();
		saveInsIdList_ = other.saveInsIdList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NewTrialRoleGetNightmarePhantomInstInfoResponse Clone()
	{
		return new NewTrialRoleGetNightmarePhantomInstInfoResponse(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as NewTrialRoleGetNightmarePhantomInstInfoResponse);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(NewTrialRoleGetNightmarePhantomInstInfoResponse other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Code != other.Code)
		{
			return false;
		}
		if (!insInfoList_.Equals(other.insInfoList_))
		{
			return false;
		}
		if (!saveInsIdList_.Equals(other.saveInsIdList_))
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
		if (Code != ErrorCode.Success)
		{
			num ^= Code.GetHashCode();
		}
		num ^= ((object)insInfoList_).GetHashCode();
		num ^= ((object)saveInsIdList_).GetHashCode();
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
		if (Code != ErrorCode.Success)
		{
			output.WriteRawTag((byte)8);
			output.WriteEnum((int)Code);
		}
		insInfoList_.WriteTo(ref output, _repeated_insInfoList_codec);
		saveInsIdList_.WriteTo(ref output, _repeated_saveInsIdList_codec);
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
		if (Code != ErrorCode.Success)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Code);
		}
		num += insInfoList_.CalculateSize(_repeated_insInfoList_codec);
		num += saveInsIdList_.CalculateSize(_repeated_saveInsIdList_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(NewTrialRoleGetNightmarePhantomInstInfoResponse other)
	{
		if (other != null)
		{
			if (other.Code != ErrorCode.Success)
			{
				Code = other.Code;
			}
			insInfoList_.Add((IEnumerable<NightmarePhantomInstInfo>)other.insInfoList_);
			saveInsIdList_.Add((IEnumerable<int>)other.saveInsIdList_);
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
				Code = (ErrorCode)input.ReadEnum();
				break;
			case 34u:
				insInfoList_.AddEntriesFrom(ref input, _repeated_insInfoList_codec);
				break;
			case 56u:
			case 58u:
				saveInsIdList_.AddEntriesFrom(ref input, _repeated_saveInsIdList_codec);
				break;
			}
		}
	}
}
