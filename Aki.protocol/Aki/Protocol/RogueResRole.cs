using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class RogueResRole : IMessage<RogueResRole>, IMessage, IEquatable<RogueResRole>, IDeepCloneable<RogueResRole>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int IsNewFieldNumber = 2;

	private bool isNew_;

	public const int LevelFieldNumber = 3;

	private int level_;

	public const int RoleAffixsFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_roleAffixs_codec = FieldCodec.ForInt32(34u);

	private readonly RepeatedField<int> roleAffixs_ = new RepeatedField<int>();

	public const int SourcePriceFieldNumber = 5;

	private int sourcePrice_;

	public const int CurPriceFieldNumber = 6;

	private int curPrice_;

	public const int ItemIdFieldNumber = 7;

	private int itemId_;

	public const int IsSellFieldNumber = 8;

	private bool isSell_;

	public const int IndexFieldNumber = 9;

	private int index_;

	public const int RoleIdOrTrialRoleIdFieldNumber = 10;

	private int roleIdOrTrialRoleId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsNew
	{
		get
		{
			return isNew_;
		}
		set
		{
			isNew_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Level
	{
		get
		{
			return level_;
		}
		set
		{
			level_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> RoleAffixs => roleAffixs_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int SourcePrice
	{
		get
		{
			return sourcePrice_;
		}
		set
		{
			sourcePrice_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CurPrice
	{
		get
		{
			return curPrice_;
		}
		set
		{
			curPrice_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ItemId
	{
		get
		{
			return itemId_;
		}
		set
		{
			itemId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsSell
	{
		get
		{
			return isSell_;
		}
		set
		{
			isSell_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Index
	{
		get
		{
			return index_;
		}
		set
		{
			index_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int RoleIdOrTrialRoleId
	{
		get
		{
			return roleIdOrTrialRoleId_;
		}
		set
		{
			roleIdOrTrialRoleId_ = value;
		}
	}

	public static RogueResRole Create()
	{
		return new RogueResRole();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueResRole()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueResRole(RogueResRole other)
		: this()
	{
		isNew_ = other.isNew_;
		level_ = other.level_;
		roleAffixs_ = other.roleAffixs_.Clone();
		sourcePrice_ = other.sourcePrice_;
		curPrice_ = other.curPrice_;
		itemId_ = other.itemId_;
		isSell_ = other.isSell_;
		index_ = other.index_;
		roleIdOrTrialRoleId_ = other.roleIdOrTrialRoleId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueResRole Clone()
	{
		return new RogueResRole(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RogueResRole);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RogueResRole other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (IsNew != other.IsNew)
		{
			return false;
		}
		if (Level != other.Level)
		{
			return false;
		}
		if (!roleAffixs_.Equals(other.roleAffixs_))
		{
			return false;
		}
		if (SourcePrice != other.SourcePrice)
		{
			return false;
		}
		if (CurPrice != other.CurPrice)
		{
			return false;
		}
		if (ItemId != other.ItemId)
		{
			return false;
		}
		if (IsSell != other.IsSell)
		{
			return false;
		}
		if (Index != other.Index)
		{
			return false;
		}
		if (RoleIdOrTrialRoleId != other.RoleIdOrTrialRoleId)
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
		if (IsNew)
		{
			num ^= IsNew.GetHashCode();
		}
		if (Level != 0)
		{
			num ^= Level.GetHashCode();
		}
		num ^= ((object)roleAffixs_).GetHashCode();
		if (SourcePrice != 0)
		{
			num ^= SourcePrice.GetHashCode();
		}
		if (CurPrice != 0)
		{
			num ^= CurPrice.GetHashCode();
		}
		if (ItemId != 0)
		{
			num ^= ItemId.GetHashCode();
		}
		if (IsSell)
		{
			num ^= IsSell.GetHashCode();
		}
		if (Index != 0)
		{
			num ^= Index.GetHashCode();
		}
		if (RoleIdOrTrialRoleId != 0)
		{
			num ^= RoleIdOrTrialRoleId.GetHashCode();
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
		if (IsNew)
		{
			output.WriteRawTag((byte)16);
			output.WriteBool(IsNew);
		}
		if (Level != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(Level);
		}
		roleAffixs_.WriteTo(ref output, _repeated_roleAffixs_codec);
		if (SourcePrice != 0)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt32(SourcePrice);
		}
		if (CurPrice != 0)
		{
			output.WriteRawTag((byte)48);
			output.WriteInt32(CurPrice);
		}
		if (ItemId != 0)
		{
			output.WriteRawTag((byte)56);
			output.WriteInt32(ItemId);
		}
		if (IsSell)
		{
			output.WriteRawTag((byte)64);
			output.WriteBool(IsSell);
		}
		if (Index != 0)
		{
			output.WriteRawTag((byte)72);
			output.WriteInt32(Index);
		}
		if (RoleIdOrTrialRoleId != 0)
		{
			output.WriteRawTag((byte)80);
			output.WriteInt32(RoleIdOrTrialRoleId);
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
		if (IsNew)
		{
			num += 2;
		}
		if (Level != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Level);
		}
		num += roleAffixs_.CalculateSize(_repeated_roleAffixs_codec);
		if (SourcePrice != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SourcePrice);
		}
		if (CurPrice != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CurPrice);
		}
		if (ItemId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ItemId);
		}
		if (IsSell)
		{
			num += 2;
		}
		if (Index != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Index);
		}
		if (RoleIdOrTrialRoleId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RoleIdOrTrialRoleId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RogueResRole other)
	{
		if (other != null)
		{
			if (other.IsNew)
			{
				IsNew = other.IsNew;
			}
			if (other.Level != 0)
			{
				Level = other.Level;
			}
			roleAffixs_.Add((IEnumerable<int>)other.roleAffixs_);
			if (other.SourcePrice != 0)
			{
				SourcePrice = other.SourcePrice;
			}
			if (other.CurPrice != 0)
			{
				CurPrice = other.CurPrice;
			}
			if (other.ItemId != 0)
			{
				ItemId = other.ItemId;
			}
			if (other.IsSell)
			{
				IsSell = other.IsSell;
			}
			if (other.Index != 0)
			{
				Index = other.Index;
			}
			if (other.RoleIdOrTrialRoleId != 0)
			{
				RoleIdOrTrialRoleId = other.RoleIdOrTrialRoleId;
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
			case 16u:
				IsNew = input.ReadBool();
				break;
			case 24u:
				Level = input.ReadInt32();
				break;
			case 32u:
			case 34u:
				roleAffixs_.AddEntriesFrom(ref input, _repeated_roleAffixs_codec);
				break;
			case 40u:
				SourcePrice = input.ReadInt32();
				break;
			case 48u:
				CurPrice = input.ReadInt32();
				break;
			case 56u:
				ItemId = input.ReadInt32();
				break;
			case 64u:
				IsSell = input.ReadBool();
				break;
			case 72u:
				Index = input.ReadInt32();
				break;
			case 80u:
				RoleIdOrTrialRoleId = input.ReadInt32();
				break;
			}
		}
	}
}
