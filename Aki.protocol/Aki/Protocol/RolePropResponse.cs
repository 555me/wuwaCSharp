using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.RolePropResponse)]
public sealed class RolePropResponse : IMessage<RolePropResponse>, IMessage, IEquatable<RolePropResponse>, IDeepCloneable<RolePropResponse>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ErrorFieldNumber = 6;

	private ErrorCode error_;

	public const int RolePropsFieldNumber = 11;

	private static readonly FieldCodec<RolePropInfo> _repeated_roleProps_codec = FieldCodec.ForMessage<RolePropInfo>(90u, RolePropInfo.Parser);

	private readonly RepeatedField<RolePropInfo> roleProps_ = new RepeatedField<RolePropInfo>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ErrorCode Error
	{
		get
		{
			return error_;
		}
		set
		{
			error_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<RolePropInfo> RoleProps => roleProps_;

	public static RolePropResponse Create()
	{
		return new RolePropResponse();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RolePropResponse()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RolePropResponse(RolePropResponse other)
		: this()
	{
		error_ = other.error_;
		roleProps_ = other.roleProps_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RolePropResponse Clone()
	{
		return new RolePropResponse(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RolePropResponse);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RolePropResponse other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Error != other.Error)
		{
			return false;
		}
		if (!roleProps_.Equals(other.roleProps_))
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
		if (Error != ErrorCode.Success)
		{
			num ^= Error.GetHashCode();
		}
		num ^= ((object)roleProps_).GetHashCode();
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
		if (Error != ErrorCode.Success)
		{
			output.WriteRawTag((byte)48);
			output.WriteEnum((int)Error);
		}
		roleProps_.WriteTo(ref output, _repeated_roleProps_codec);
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
		if (Error != ErrorCode.Success)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Error);
		}
		num += roleProps_.CalculateSize(_repeated_roleProps_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RolePropResponse other)
	{
		if (other != null)
		{
			if (other.Error != ErrorCode.Success)
			{
				Error = other.Error;
			}
			roleProps_.Add((IEnumerable<RolePropInfo>)other.roleProps_);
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
			case 48u:
				Error = (ErrorCode)input.ReadEnum();
				break;
			case 90u:
				roleProps_.AddEntriesFrom(ref input, _repeated_roleProps_codec);
				break;
			}
		}
	}
}
