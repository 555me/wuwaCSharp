using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.UpdateFightRoleRequest)]
public sealed class UpdateFightRoleRequest : IMessage<UpdateFightRoleRequest>, IMessage, IEquatable<UpdateFightRoleRequest>, IDeepCloneable<UpdateFightRoleRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int CurRoleIdFieldNumber = 6;

	private int curRoleId_;

	public const int RoleIdsFieldNumber = 15;

	private static readonly FieldCodec<int> _repeated_roleIds_codec = FieldCodec.ForInt32(122u);

	private readonly RepeatedField<int> roleIds_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CurRoleId
	{
		get
		{
			return curRoleId_;
		}
		set
		{
			curRoleId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> RoleIds => roleIds_;

	public static UpdateFightRoleRequest Create()
	{
		return new UpdateFightRoleRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public UpdateFightRoleRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public UpdateFightRoleRequest(UpdateFightRoleRequest other)
		: this()
	{
		curRoleId_ = other.curRoleId_;
		roleIds_ = other.roleIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public UpdateFightRoleRequest Clone()
	{
		return new UpdateFightRoleRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as UpdateFightRoleRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(UpdateFightRoleRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (CurRoleId != other.CurRoleId)
		{
			return false;
		}
		if (!roleIds_.Equals(other.roleIds_))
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
		if (CurRoleId != 0)
		{
			num ^= CurRoleId.GetHashCode();
		}
		num ^= ((object)roleIds_).GetHashCode();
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
		if (CurRoleId != 0)
		{
			output.WriteRawTag((byte)48);
			output.WriteInt32(CurRoleId);
		}
		roleIds_.WriteTo(ref output, _repeated_roleIds_codec);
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
		if (CurRoleId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CurRoleId);
		}
		num += roleIds_.CalculateSize(_repeated_roleIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(UpdateFightRoleRequest other)
	{
		if (other != null)
		{
			if (other.CurRoleId != 0)
			{
				CurRoleId = other.CurRoleId;
			}
			roleIds_.Add((IEnumerable<int>)other.roleIds_);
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
				CurRoleId = input.ReadInt32();
				break;
			case 120u:
			case 122u:
				roleIds_.AddEntriesFrom(ref input, _repeated_roleIds_codec);
				break;
			}
		}
	}
}
