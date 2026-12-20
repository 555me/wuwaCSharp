using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.FriendAllResponse)]
public sealed class FriendAllResponse : IMessage<FriendAllResponse>, IMessage, IEquatable<FriendAllResponse>, IDeepCloneable<FriendAllResponse>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int FriendInfoListFieldNumber = 6;

	private static readonly FieldCodec<FriendInfo> _repeated_friendInfoList_codec = FieldCodec.ForMessage<FriendInfo>(50u, FriendInfo.Parser);

	private readonly RepeatedField<FriendInfo> friendInfoList_ = new RepeatedField<FriendInfo>();

	public const int FriendApplyListFieldNumber = 10;

	private static readonly FieldCodec<FriendApply> _repeated_friendApplyList_codec = FieldCodec.ForMessage<FriendApply>(82u, FriendApply.Parser);

	private readonly RepeatedField<FriendApply> friendApplyList_ = new RepeatedField<FriendApply>();

	public const int ErrorCodeFieldNumber = 9;

	private ErrorCode errorCode_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<FriendInfo> FriendInfoList => friendInfoList_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<FriendApply> FriendApplyList => friendApplyList_;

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

	public static FriendAllResponse Create()
	{
		return new FriendAllResponse();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FriendAllResponse()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FriendAllResponse(FriendAllResponse other)
		: this()
	{
		friendInfoList_ = other.friendInfoList_.Clone();
		friendApplyList_ = other.friendApplyList_.Clone();
		errorCode_ = other.errorCode_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FriendAllResponse Clone()
	{
		return new FriendAllResponse(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as FriendAllResponse);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(FriendAllResponse other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!friendInfoList_.Equals(other.friendInfoList_))
		{
			return false;
		}
		if (!friendApplyList_.Equals(other.friendApplyList_))
		{
			return false;
		}
		if (ErrorCode != other.ErrorCode)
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
		num ^= ((object)friendInfoList_).GetHashCode();
		num ^= ((object)friendApplyList_).GetHashCode();
		if (ErrorCode != ErrorCode.Success)
		{
			num ^= ErrorCode.GetHashCode();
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
		friendInfoList_.WriteTo(ref output, _repeated_friendInfoList_codec);
		if (ErrorCode != ErrorCode.Success)
		{
			output.WriteRawTag((byte)72);
			output.WriteEnum((int)ErrorCode);
		}
		friendApplyList_.WriteTo(ref output, _repeated_friendApplyList_codec);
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
		num += friendInfoList_.CalculateSize(_repeated_friendInfoList_codec);
		num += friendApplyList_.CalculateSize(_repeated_friendApplyList_codec);
		if (ErrorCode != ErrorCode.Success)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)ErrorCode);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(FriendAllResponse other)
	{
		if (other != null)
		{
			friendInfoList_.Add((IEnumerable<FriendInfo>)other.friendInfoList_);
			friendApplyList_.Add((IEnumerable<FriendApply>)other.friendApplyList_);
			if (other.ErrorCode != ErrorCode.Success)
			{
				ErrorCode = other.ErrorCode;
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
			case 50u:
				friendInfoList_.AddEntriesFrom(ref input, _repeated_friendInfoList_codec);
				break;
			case 72u:
				ErrorCode = (ErrorCode)input.ReadEnum();
				break;
			case 82u:
				friendApplyList_.AddEntriesFrom(ref input, _repeated_friendApplyList_codec);
				break;
			}
		}
	}
}
