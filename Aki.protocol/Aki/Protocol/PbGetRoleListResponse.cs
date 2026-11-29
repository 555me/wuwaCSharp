using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.PbGetRoleListResponse)]
public sealed class PbGetRoleListResponse : IMessage<PbGetRoleListResponse>, IMessage, IEquatable<PbGetRoleListResponse>, IDeepCloneable<PbGetRoleListResponse>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int CodeFieldNumber = 1;

	private ErrorCode code_;

	public const int RoleListFieldNumber = 14;

	private static readonly FieldCodec<roleInfo> _repeated_roleList_codec = FieldCodec.ForMessage<roleInfo>(114u, roleInfo.Parser);

	private readonly RepeatedField<roleInfo> roleList_ = new RepeatedField<roleInfo>();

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
	public RepeatedField<roleInfo> RoleList => roleList_;

	public static PbGetRoleListResponse Create()
	{
		return new PbGetRoleListResponse();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PbGetRoleListResponse()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PbGetRoleListResponse(PbGetRoleListResponse other)
		: this()
	{
		code_ = other.code_;
		roleList_ = other.roleList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PbGetRoleListResponse Clone()
	{
		return new PbGetRoleListResponse(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PbGetRoleListResponse);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PbGetRoleListResponse other)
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
		if (!roleList_.Equals(other.roleList_))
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
		num ^= ((object)roleList_).GetHashCode();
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
		roleList_.WriteTo(ref output, _repeated_roleList_codec);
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
		num += roleList_.CalculateSize(_repeated_roleList_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PbGetRoleListResponse other)
	{
		if (other != null)
		{
			if (other.Code != ErrorCode.Success)
			{
				Code = other.Code;
			}
			roleList_.Add((IEnumerable<roleInfo>)other.roleList_);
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
			case 114u:
				roleList_.AddEntriesFrom(ref input, _repeated_roleList_codec);
				break;
			}
		}
	}
}
