using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.NewPlayerSupportRewardTaskResponse)]
public sealed class NewPlayerSupportRewardTaskResponse : IMessage<NewPlayerSupportRewardTaskResponse>, IMessage, IEquatable<NewPlayerSupportRewardTaskResponse>, IDeepCloneable<NewPlayerSupportRewardTaskResponse>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int CodeFieldNumber = 15;

	private ErrorCode code_;

	public const int RoleIdFieldNumber = 8;

	private static readonly FieldCodec<int> _repeated_roleId_codec = FieldCodec.ForInt32(66u);

	private readonly RepeatedField<int> roleId_ = new RepeatedField<int>();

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
	public RepeatedField<int> RoleId => roleId_;

	public static NewPlayerSupportRewardTaskResponse Create()
	{
		return new NewPlayerSupportRewardTaskResponse();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NewPlayerSupportRewardTaskResponse()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NewPlayerSupportRewardTaskResponse(NewPlayerSupportRewardTaskResponse other)
		: this()
	{
		code_ = other.code_;
		roleId_ = other.roleId_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NewPlayerSupportRewardTaskResponse Clone()
	{
		return new NewPlayerSupportRewardTaskResponse(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as NewPlayerSupportRewardTaskResponse);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(NewPlayerSupportRewardTaskResponse other)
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
		if (!roleId_.Equals(other.roleId_))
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
		num ^= ((object)roleId_).GetHashCode();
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
		roleId_.WriteTo(ref output, _repeated_roleId_codec);
		if (Code != ErrorCode.Success)
		{
			output.WriteRawTag((byte)120);
			output.WriteEnum((int)Code);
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
		if (Code != ErrorCode.Success)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Code);
		}
		num += roleId_.CalculateSize(_repeated_roleId_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(NewPlayerSupportRewardTaskResponse other)
	{
		if (other != null)
		{
			if (other.Code != ErrorCode.Success)
			{
				Code = other.Code;
			}
			roleId_.Add((IEnumerable<int>)other.roleId_);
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
			case 64u:
			case 66u:
				roleId_.AddEntriesFrom(ref input, _repeated_roleId_codec);
				break;
			case 120u:
				Code = (ErrorCode)input.ReadEnum();
				break;
			}
		}
	}
}
