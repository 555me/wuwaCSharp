using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class RoleTowerPrepareSelection : IMessage<RoleTowerPrepareSelection>, IMessage, IEquatable<RoleTowerPrepareSelection>, IDeepCloneable<RoleTowerPrepareSelection>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int RolesFieldNumber = 1;

	private static readonly FieldCodec<RoleTowerRoleBrief> _repeated_roles_codec = FieldCodec.ForMessage<RoleTowerRoleBrief>(10u, RoleTowerRoleBrief.Parser);

	private readonly RepeatedField<RoleTowerRoleBrief> roles_ = new RepeatedField<RoleTowerRoleBrief>();

	public const int EquipTokenIdFieldNumber = 2;

	private int equipTokenId_;

	public const int BranchIndexFieldNumber = 3;

	private int branchIndex_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<RoleTowerRoleBrief> Roles => roles_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int EquipTokenId
	{
		get
		{
			return equipTokenId_;
		}
		set
		{
			equipTokenId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int BranchIndex
	{
		get
		{
			return branchIndex_;
		}
		set
		{
			branchIndex_ = value;
		}
	}

	public static RoleTowerPrepareSelection Create()
	{
		return new RoleTowerPrepareSelection();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleTowerPrepareSelection()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleTowerPrepareSelection(RoleTowerPrepareSelection other)
		: this()
	{
		roles_ = other.roles_.Clone();
		equipTokenId_ = other.equipTokenId_;
		branchIndex_ = other.branchIndex_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleTowerPrepareSelection Clone()
	{
		return new RoleTowerPrepareSelection(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RoleTowerPrepareSelection);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RoleTowerPrepareSelection other)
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
		if (EquipTokenId != other.EquipTokenId)
		{
			return false;
		}
		if (BranchIndex != other.BranchIndex)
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
		if (EquipTokenId != 0)
		{
			num ^= EquipTokenId.GetHashCode();
		}
		if (BranchIndex != 0)
		{
			num ^= BranchIndex.GetHashCode();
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
		if (EquipTokenId != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(EquipTokenId);
		}
		if (BranchIndex != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(BranchIndex);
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
		if (EquipTokenId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EquipTokenId);
		}
		if (BranchIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BranchIndex);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RoleTowerPrepareSelection other)
	{
		if (other != null)
		{
			roles_.Add((IEnumerable<RoleTowerRoleBrief>)other.roles_);
			if (other.EquipTokenId != 0)
			{
				EquipTokenId = other.EquipTokenId;
			}
			if (other.BranchIndex != 0)
			{
				BranchIndex = other.BranchIndex;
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
			case 10u:
				roles_.AddEntriesFrom(ref input, _repeated_roles_codec);
				break;
			case 16u:
				EquipTokenId = input.ReadInt32();
				break;
			case 24u:
				BranchIndex = input.ReadInt32();
				break;
			}
		}
	}
}
