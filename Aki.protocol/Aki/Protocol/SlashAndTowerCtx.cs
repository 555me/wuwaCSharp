using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class SlashAndTowerCtx : IMessage<SlashAndTowerCtx>, IMessage, IEquatable<SlashAndTowerCtx>, IDeepCloneable<SlashAndTowerCtx>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int LevelsIdFieldNumber = 1;

	private int levelsId_;

	public const int SelectBuffFieldNumber = 2;

	private static readonly FieldCodec<int> _repeated_selectBuff_codec = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> selectBuff_ = new RepeatedField<int>();

	public const int SecondRolesFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_secondRoles_codec = FieldCodec.ForInt32(26u);

	private readonly RepeatedField<int> secondRoles_ = new RepeatedField<int>();

	public const int SkillBranchIdsFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_skillBranchIds_codec = FieldCodec.ForInt32(34u);

	private readonly RepeatedField<int> skillBranchIds_ = new RepeatedField<int>();

	public const int ReChallengeFieldNumber = 5;

	private bool reChallenge_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int LevelsId
	{
		get
		{
			return levelsId_;
		}
		set
		{
			levelsId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> SelectBuff => selectBuff_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> SecondRoles => secondRoles_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> SkillBranchIds => skillBranchIds_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool ReChallenge
	{
		get
		{
			return reChallenge_;
		}
		set
		{
			reChallenge_ = value;
		}
	}

	public static SlashAndTowerCtx Create()
	{
		return new SlashAndTowerCtx();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SlashAndTowerCtx()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SlashAndTowerCtx(SlashAndTowerCtx other)
		: this()
	{
		levelsId_ = other.levelsId_;
		selectBuff_ = other.selectBuff_.Clone();
		secondRoles_ = other.secondRoles_.Clone();
		skillBranchIds_ = other.skillBranchIds_.Clone();
		reChallenge_ = other.reChallenge_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SlashAndTowerCtx Clone()
	{
		return new SlashAndTowerCtx(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as SlashAndTowerCtx);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(SlashAndTowerCtx other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (LevelsId != other.LevelsId)
		{
			return false;
		}
		if (!selectBuff_.Equals(other.selectBuff_))
		{
			return false;
		}
		if (!secondRoles_.Equals(other.secondRoles_))
		{
			return false;
		}
		if (!skillBranchIds_.Equals(other.skillBranchIds_))
		{
			return false;
		}
		if (ReChallenge != other.ReChallenge)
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
		if (LevelsId != 0)
		{
			num ^= LevelsId.GetHashCode();
		}
		num ^= ((object)selectBuff_).GetHashCode();
		num ^= ((object)secondRoles_).GetHashCode();
		num ^= ((object)skillBranchIds_).GetHashCode();
		if (ReChallenge)
		{
			num ^= ReChallenge.GetHashCode();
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
		if (LevelsId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(LevelsId);
		}
		selectBuff_.WriteTo(ref output, _repeated_selectBuff_codec);
		secondRoles_.WriteTo(ref output, _repeated_secondRoles_codec);
		skillBranchIds_.WriteTo(ref output, _repeated_skillBranchIds_codec);
		if (ReChallenge)
		{
			output.WriteRawTag((byte)40);
			output.WriteBool(ReChallenge);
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
		if (LevelsId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LevelsId);
		}
		num += selectBuff_.CalculateSize(_repeated_selectBuff_codec);
		num += secondRoles_.CalculateSize(_repeated_secondRoles_codec);
		num += skillBranchIds_.CalculateSize(_repeated_skillBranchIds_codec);
		if (ReChallenge)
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
	public void MergeFrom(SlashAndTowerCtx other)
	{
		if (other != null)
		{
			if (other.LevelsId != 0)
			{
				LevelsId = other.LevelsId;
			}
			selectBuff_.Add((IEnumerable<int>)other.selectBuff_);
			secondRoles_.Add((IEnumerable<int>)other.secondRoles_);
			skillBranchIds_.Add((IEnumerable<int>)other.skillBranchIds_);
			if (other.ReChallenge)
			{
				ReChallenge = other.ReChallenge;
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
				LevelsId = input.ReadInt32();
				break;
			case 16u:
			case 18u:
				selectBuff_.AddEntriesFrom(ref input, _repeated_selectBuff_codec);
				break;
			case 24u:
			case 26u:
				secondRoles_.AddEntriesFrom(ref input, _repeated_secondRoles_codec);
				break;
			case 32u:
			case 34u:
				skillBranchIds_.AddEntriesFrom(ref input, _repeated_skillBranchIds_codec);
				break;
			case 40u:
				ReChallenge = input.ReadBool();
				break;
			}
		}
	}
}
