using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.RoleTowerAttributeQueryResponse)]
public sealed class RoleTowerAttributeQueryResponse : IMessage<RoleTowerAttributeQueryResponse>, IMessage, IEquatable<RoleTowerAttributeQueryResponse>, IDeepCloneable<RoleTowerAttributeQueryResponse>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ErrorCodeFieldNumber = 10;

	private ErrorCode errorCode_;

	public const int PhantomLevelFieldNumber = 13;

	private int phantomLevel_;

	public const int RoleInfosFieldNumber = 8;

	private static readonly FieldCodec<RoleTowerRoleAttributeInfo> _repeated_roleInfos_codec = FieldCodec.ForMessage<RoleTowerRoleAttributeInfo>(66u, RoleTowerRoleAttributeInfo.Parser);

	private readonly RepeatedField<RoleTowerRoleAttributeInfo> roleInfos_ = new RepeatedField<RoleTowerRoleAttributeInfo>();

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
	public int PhantomLevel
	{
		get
		{
			return phantomLevel_;
		}
		set
		{
			phantomLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<RoleTowerRoleAttributeInfo> RoleInfos => roleInfos_;

	public static RoleTowerAttributeQueryResponse Create()
	{
		return new RoleTowerAttributeQueryResponse();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleTowerAttributeQueryResponse()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleTowerAttributeQueryResponse(RoleTowerAttributeQueryResponse other)
		: this()
	{
		errorCode_ = other.errorCode_;
		phantomLevel_ = other.phantomLevel_;
		roleInfos_ = other.roleInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleTowerAttributeQueryResponse Clone()
	{
		return new RoleTowerAttributeQueryResponse(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RoleTowerAttributeQueryResponse);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RoleTowerAttributeQueryResponse other)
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
		if (PhantomLevel != other.PhantomLevel)
		{
			return false;
		}
		if (!roleInfos_.Equals(other.roleInfos_))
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
		if (PhantomLevel != 0)
		{
			num ^= PhantomLevel.GetHashCode();
		}
		num ^= ((object)roleInfos_).GetHashCode();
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
		roleInfos_.WriteTo(ref output, _repeated_roleInfos_codec);
		if (ErrorCode != ErrorCode.Success)
		{
			output.WriteRawTag((byte)80);
			output.WriteEnum((int)ErrorCode);
		}
		if (PhantomLevel != 0)
		{
			output.WriteRawTag((byte)104);
			output.WriteInt32(PhantomLevel);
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
		if (PhantomLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PhantomLevel);
		}
		num += roleInfos_.CalculateSize(_repeated_roleInfos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RoleTowerAttributeQueryResponse other)
	{
		if (other != null)
		{
			if (other.ErrorCode != ErrorCode.Success)
			{
				ErrorCode = other.ErrorCode;
			}
			if (other.PhantomLevel != 0)
			{
				PhantomLevel = other.PhantomLevel;
			}
			roleInfos_.Add((IEnumerable<RoleTowerRoleAttributeInfo>)other.roleInfos_);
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
			case 66u:
				roleInfos_.AddEntriesFrom(ref input, _repeated_roleInfos_codec);
				break;
			case 80u:
				ErrorCode = (ErrorCode)input.ReadEnum();
				break;
			case 104u:
				PhantomLevel = input.ReadInt32();
				break;
			}
		}
	}
}
