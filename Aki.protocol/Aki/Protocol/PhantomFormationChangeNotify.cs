using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.PhantomFormationChangeNotify)]
public sealed class PhantomFormationChangeNotify : IMessage<PhantomFormationChangeNotify>, IMessage, IEquatable<PhantomFormationChangeNotify>, IDeepCloneable<PhantomFormationChangeNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int CurrRoleFieldNumber = 8;

	private int currRole_;

	public const int RoleIdsFieldNumber = 13;

	private static readonly FieldCodec<int> _repeated_roleIds_codec = FieldCodec.ForInt32(106u);

	private readonly RepeatedField<int> roleIds_ = new RepeatedField<int>();

	public const int FormationIdFieldNumber = 14;

	private int formationId_;

	public const int IsExitFieldNumber = 5;

	private bool isExit_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CurrRole
	{
		get
		{
			return currRole_;
		}
		set
		{
			currRole_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> RoleIds => roleIds_;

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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsExit
	{
		get
		{
			return isExit_;
		}
		set
		{
			isExit_ = value;
		}
	}

	public static PhantomFormationChangeNotify Create()
	{
		return new PhantomFormationChangeNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomFormationChangeNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomFormationChangeNotify(PhantomFormationChangeNotify other)
		: this()
	{
		currRole_ = other.currRole_;
		roleIds_ = other.roleIds_.Clone();
		formationId_ = other.formationId_;
		isExit_ = other.isExit_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomFormationChangeNotify Clone()
	{
		return new PhantomFormationChangeNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PhantomFormationChangeNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PhantomFormationChangeNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (CurrRole != other.CurrRole)
		{
			return false;
		}
		if (!roleIds_.Equals(other.roleIds_))
		{
			return false;
		}
		if (FormationId != other.FormationId)
		{
			return false;
		}
		if (IsExit != other.IsExit)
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
		if (CurrRole != 0)
		{
			num ^= CurrRole.GetHashCode();
		}
		num ^= ((object)roleIds_).GetHashCode();
		if (FormationId != 0)
		{
			num ^= FormationId.GetHashCode();
		}
		if (IsExit)
		{
			num ^= IsExit.GetHashCode();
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
		if (IsExit)
		{
			output.WriteRawTag((byte)40);
			output.WriteBool(IsExit);
		}
		if (CurrRole != 0)
		{
			output.WriteRawTag((byte)64);
			output.WriteInt32(CurrRole);
		}
		roleIds_.WriteTo(ref output, _repeated_roleIds_codec);
		if (FormationId != 0)
		{
			output.WriteRawTag((byte)112);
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
		if (CurrRole != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CurrRole);
		}
		num += roleIds_.CalculateSize(_repeated_roleIds_codec);
		if (FormationId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FormationId);
		}
		if (IsExit)
		{
			num += 2;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PhantomFormationChangeNotify other)
	{
		if (other != null)
		{
			if (other.CurrRole != 0)
			{
				CurrRole = other.CurrRole;
			}
			roleIds_.Add((IEnumerable<int>)other.roleIds_);
			if (other.FormationId != 0)
			{
				FormationId = other.FormationId;
			}
			if (other.IsExit)
			{
				IsExit = other.IsExit;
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
			case 40u:
				IsExit = input.ReadBool();
				break;
			case 64u:
				CurrRole = input.ReadInt32();
				break;
			case 104u:
			case 106u:
				roleIds_.AddEntriesFrom(ref input, _repeated_roleIds_codec);
				break;
			case 112u:
				FormationId = input.ReadInt32();
				break;
			}
		}
	}
}
