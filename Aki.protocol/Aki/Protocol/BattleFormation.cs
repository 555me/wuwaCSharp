using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class BattleFormation : IMessage<BattleFormation>, IMessage, IEquatable<BattleFormation>, IDeepCloneable<BattleFormation>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int SelectRolesFieldNumber = 1;

	private static readonly FieldCodec<int> _repeated_selectRoles_codec = FieldCodec.ForInt32(10u);

	private readonly RepeatedField<int> selectRoles_ = new RepeatedField<int>();

	public const int BuffSelectFieldNumber = 2;

	private int buffSelect_;

	public const int SkillBranchIdsFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_skillBranchIds_codec = FieldCodec.ForInt32(26u);

	private readonly RepeatedField<int> skillBranchIds_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> SelectRoles => selectRoles_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int BuffSelect
	{
		get
		{
			return buffSelect_;
		}
		set
		{
			buffSelect_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> SkillBranchIds => skillBranchIds_;

	public static BattleFormation Create()
	{
		return new BattleFormation();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BattleFormation()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BattleFormation(BattleFormation other)
		: this()
	{
		selectRoles_ = other.selectRoles_.Clone();
		buffSelect_ = other.buffSelect_;
		skillBranchIds_ = other.skillBranchIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BattleFormation Clone()
	{
		return new BattleFormation(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as BattleFormation);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(BattleFormation other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!selectRoles_.Equals(other.selectRoles_))
		{
			return false;
		}
		if (BuffSelect != other.BuffSelect)
		{
			return false;
		}
		if (!skillBranchIds_.Equals(other.skillBranchIds_))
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
		num ^= ((object)selectRoles_).GetHashCode();
		if (BuffSelect != 0)
		{
			num ^= BuffSelect.GetHashCode();
		}
		num ^= ((object)skillBranchIds_).GetHashCode();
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
		selectRoles_.WriteTo(ref output, _repeated_selectRoles_codec);
		if (BuffSelect != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(BuffSelect);
		}
		skillBranchIds_.WriteTo(ref output, _repeated_skillBranchIds_codec);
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
		num += selectRoles_.CalculateSize(_repeated_selectRoles_codec);
		if (BuffSelect != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BuffSelect);
		}
		num += skillBranchIds_.CalculateSize(_repeated_skillBranchIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(BattleFormation other)
	{
		if (other != null)
		{
			selectRoles_.Add((IEnumerable<int>)other.selectRoles_);
			if (other.BuffSelect != 0)
			{
				BuffSelect = other.BuffSelect;
			}
			skillBranchIds_.Add((IEnumerable<int>)other.skillBranchIds_);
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
			case 10u:
				selectRoles_.AddEntriesFrom(ref input, _repeated_selectRoles_codec);
				break;
			case 16u:
				BuffSelect = input.ReadInt32();
				break;
			case 24u:
			case 26u:
				skillBranchIds_.AddEntriesFrom(ref input, _repeated_skillBranchIds_codec);
				break;
			}
		}
	}
}
