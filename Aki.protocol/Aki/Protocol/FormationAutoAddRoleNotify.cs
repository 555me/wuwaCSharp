using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.FormationAutoAddRoleNotify)]
public sealed class FormationAutoAddRoleNotify : IMessage<FormationAutoAddRoleNotify>, IMessage, IEquatable<FormationAutoAddRoleNotify>, IDeepCloneable<FormationAutoAddRoleNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int RolesFieldNumber = 11;

	private static readonly FieldCodec<int> _repeated_roles_codec = FieldCodec.ForInt32(90u);

	private readonly RepeatedField<int> roles_ = new RepeatedField<int>();

	public const int FormationIdFieldNumber = 12;

	private int formationId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> Roles => roles_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int FormationId
	{
		get
		{
			return formationId_;
		}
		set
		{
			formationId_ = value;
		}
	}

	public static FormationAutoAddRoleNotify Create()
	{
		return new FormationAutoAddRoleNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FormationAutoAddRoleNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FormationAutoAddRoleNotify(FormationAutoAddRoleNotify other)
		: this()
	{
		roles_ = other.roles_.Clone();
		formationId_ = other.formationId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FormationAutoAddRoleNotify Clone()
	{
		return new FormationAutoAddRoleNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as FormationAutoAddRoleNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(FormationAutoAddRoleNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!roles_.Equals(other.roles_))
		{
			return false;
		}
		if (FormationId != other.FormationId)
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
		num ^= ((object)roles_).GetHashCode();
		if (FormationId != 0)
		{
			num ^= FormationId.GetHashCode();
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
		roles_.WriteTo(ref output, _repeated_roles_codec);
		if (FormationId != 0)
		{
			output.WriteRawTag((byte)96);
			output.WriteInt32(FormationId);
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
		num += roles_.CalculateSize(_repeated_roles_codec);
		if (FormationId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FormationId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(FormationAutoAddRoleNotify other)
	{
		if (other != null)
		{
			roles_.Add((IEnumerable<int>)other.roles_);
			if (other.FormationId != 0)
			{
				FormationId = other.FormationId;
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
			case 88u:
			case 90u:
				roles_.AddEntriesFrom(ref input, _repeated_roles_codec);
				break;
			case 96u:
				FormationId = input.ReadInt32();
				break;
			}
		}
	}
}
