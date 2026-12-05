using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class RoleTowerInstParam : IMessage<RoleTowerInstParam>, IMessage, IEquatable<RoleTowerInstParam>, IDeepCloneable<RoleTowerInstParam>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int LevelIdFieldNumber = 1;

	private int levelId_;

	public const int IsContinueFieldNumber = 2;

	private bool isContinue_;

	public const int TokenIdFieldNumber = 3;

	private int tokenId_;

	public const int BranchIdFieldNumber = 4;

	private int branchId_;

	public const int RoleSkillBranchIdsFieldNumber = 5;

	private static readonly Codec<int, int> _map_roleSkillBranchIds_codec = new Codec<int, int>(FieldCodec.ForInt32(8u, 0), FieldCodec.ForInt32(16u, 0), 42u);

	private readonly MapField<int, int> roleSkillBranchIds_ = new MapField<int, int>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int LevelId
	{
		get
		{
			return levelId_;
		}
		set
		{
			levelId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsContinue
	{
		get
		{
			return isContinue_;
		}
		set
		{
			isContinue_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int TokenId
	{
		get
		{
			return tokenId_;
		}
		set
		{
			tokenId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int BranchId
	{
		get
		{
			return branchId_;
		}
		set
		{
			branchId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<int, int> RoleSkillBranchIds => roleSkillBranchIds_;

	public static RoleTowerInstParam Create()
	{
		return new RoleTowerInstParam();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleTowerInstParam()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleTowerInstParam(RoleTowerInstParam other)
		: this()
	{
		levelId_ = other.levelId_;
		isContinue_ = other.isContinue_;
		tokenId_ = other.tokenId_;
		branchId_ = other.branchId_;
		roleSkillBranchIds_ = other.roleSkillBranchIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleTowerInstParam Clone()
	{
		return new RoleTowerInstParam(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RoleTowerInstParam);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RoleTowerInstParam other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (LevelId != other.LevelId)
		{
			return false;
		}
		if (IsContinue != other.IsContinue)
		{
			return false;
		}
		if (TokenId != other.TokenId)
		{
			return false;
		}
		if (BranchId != other.BranchId)
		{
			return false;
		}
		if (!RoleSkillBranchIds.Equals(other.RoleSkillBranchIds))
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
		if (LevelId != 0)
		{
			num ^= LevelId.GetHashCode();
		}
		if (IsContinue)
		{
			num ^= IsContinue.GetHashCode();
		}
		if (TokenId != 0)
		{
			num ^= TokenId.GetHashCode();
		}
		if (BranchId != 0)
		{
			num ^= BranchId.GetHashCode();
		}
		num ^= ((object)RoleSkillBranchIds).GetHashCode();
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
		if (LevelId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(LevelId);
		}
		if (IsContinue)
		{
			output.WriteRawTag((byte)16);
			output.WriteBool(IsContinue);
		}
		if (TokenId != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(TokenId);
		}
		if (BranchId != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(BranchId);
		}
		roleSkillBranchIds_.WriteTo(ref output, _map_roleSkillBranchIds_codec);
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
		if (LevelId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LevelId);
		}
		if (IsContinue)
		{
			num += 2;
		}
		if (TokenId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TokenId);
		}
		if (BranchId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BranchId);
		}
		num += roleSkillBranchIds_.CalculateSize(_map_roleSkillBranchIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RoleTowerInstParam other)
	{
		if (other != null)
		{
			if (other.LevelId != 0)
			{
				LevelId = other.LevelId;
			}
			if (other.IsContinue)
			{
				IsContinue = other.IsContinue;
			}
			if (other.TokenId != 0)
			{
				TokenId = other.TokenId;
			}
			if (other.BranchId != 0)
			{
				BranchId = other.BranchId;
			}
			roleSkillBranchIds_.MergeFrom((IDictionary<int, int>)other.roleSkillBranchIds_);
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
				LevelId = input.ReadInt32();
				break;
			case 16u:
				IsContinue = input.ReadBool();
				break;
			case 24u:
				TokenId = input.ReadInt32();
				break;
			case 32u:
				BranchId = input.ReadInt32();
				break;
			case 42u:
				roleSkillBranchIds_.AddEntriesFrom(ref input, _map_roleSkillBranchIds_codec);
				break;
			}
		}
	}
}
