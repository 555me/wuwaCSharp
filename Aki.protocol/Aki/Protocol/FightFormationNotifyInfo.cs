using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class FightFormationNotifyInfo : IMessage<FightFormationNotifyInfo>, IMessage, IEquatable<FightFormationNotifyInfo>, IDeepCloneable<FightFormationNotifyInfo>, IBufferMessage
{
	private static readonly MessageParser<FightFormationNotifyInfo> _parser = new MessageParser<FightFormationNotifyInfo>((Func<FightFormationNotifyInfo>)(() => new FightFormationNotifyInfo()));

	private UnknownFieldSet _unknownFields;

	public const int FormationIdFieldNumber = 1;

	private int formationId_;

	public const int CurRoleFieldNumber = 2;

	private int curRole_;

	public const int RoleInfosFieldNumber = 3;

	private static readonly FieldCodec<FormationRoleInfo> _repeated_roleInfos_codec = FieldCodec.ForMessage<FormationRoleInfo>(26u, FormationRoleInfo.Parser);

	private readonly RepeatedField<FormationRoleInfo> roleInfos_ = new RepeatedField<FormationRoleInfo>();

	public const int IsCurrentFieldNumber = 4;

	private bool isCurrent_;

	public const int NameFieldNumber = 5;

	private string name_ = "";

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<FightFormationNotifyInfo> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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
	public int CurRole
	{
		get
		{
			return curRole_;
		}
		set
		{
			curRole_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<FormationRoleInfo> RoleInfos => roleInfos_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsCurrent
	{
		get
		{
			return isCurrent_;
		}
		set
		{
			isCurrent_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string Name
	{
		get
		{
			return name_;
		}
		set
		{
			name_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	public static FightFormationNotifyInfo Create()
	{
		return new FightFormationNotifyInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FightFormationNotifyInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FightFormationNotifyInfo(FightFormationNotifyInfo other)
		: this()
	{
		formationId_ = other.formationId_;
		curRole_ = other.curRole_;
		roleInfos_ = other.roleInfos_.Clone();
		isCurrent_ = other.isCurrent_;
		name_ = other.name_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FightFormationNotifyInfo Clone()
	{
		return new FightFormationNotifyInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as FightFormationNotifyInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(FightFormationNotifyInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (FormationId != other.FormationId)
		{
			return false;
		}
		if (CurRole != other.CurRole)
		{
			return false;
		}
		if (!roleInfos_.Equals(other.roleInfos_))
		{
			return false;
		}
		if (IsCurrent != other.IsCurrent)
		{
			return false;
		}
		if (Name != other.Name)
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
		if (FormationId != 0)
		{
			num ^= FormationId.GetHashCode();
		}
		if (CurRole != 0)
		{
			num ^= CurRole.GetHashCode();
		}
		num ^= ((object)roleInfos_).GetHashCode();
		if (IsCurrent)
		{
			num ^= IsCurrent.GetHashCode();
		}
		if (Name.Length != 0)
		{
			num ^= Name.GetHashCode();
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
		if (FormationId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(FormationId);
		}
		if (CurRole != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(CurRole);
		}
		roleInfos_.WriteTo(ref output, _repeated_roleInfos_codec);
		if (IsCurrent)
		{
			output.WriteRawTag((byte)32);
			output.WriteBool(IsCurrent);
		}
		if (Name.Length != 0)
		{
			output.WriteRawTag((byte)42);
			output.WriteString(Name);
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
		if (FormationId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FormationId);
		}
		if (CurRole != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CurRole);
		}
		num += roleInfos_.CalculateSize(_repeated_roleInfos_codec);
		if (IsCurrent)
		{
			num += 2;
		}
		if (Name.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Name);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(FightFormationNotifyInfo other)
	{
		if (other != null)
		{
			if (other.FormationId != 0)
			{
				FormationId = other.FormationId;
			}
			if (other.CurRole != 0)
			{
				CurRole = other.CurRole;
			}
			roleInfos_.Add((IEnumerable<FormationRoleInfo>)other.roleInfos_);
			if (other.IsCurrent)
			{
				IsCurrent = other.IsCurrent;
			}
			if (other.Name.Length != 0)
			{
				Name = other.Name;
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
			case 8u:
				FormationId = input.ReadInt32();
				break;
			case 16u:
				CurRole = input.ReadInt32();
				break;
			case 26u:
				roleInfos_.AddEntriesFrom(ref input, _repeated_roleInfos_codec);
				break;
			case 32u:
				IsCurrent = input.ReadBool();
				break;
			case 42u:
				Name = input.ReadString();
				break;
			}
		}
	}
}
