using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class BabelTowerCtx : IMessage<BabelTowerCtx>, IMessage, IEquatable<BabelTowerCtx>, IDeepCloneable<BabelTowerCtx>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int LevelsIdFieldNumber = 1;

	private int levelsId_;

	public const int SelectBuffFieldNumber = 2;

	private static readonly FieldCodec<int> _repeated_selectBuff_codec = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> selectBuff_ = new RepeatedField<int>();

	public const int SkillBranchIdFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_skillBranchId_codec = FieldCodec.ForInt32(26u);

	private readonly RepeatedField<int> skillBranchId_ = new RepeatedField<int>();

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
	public RepeatedField<int> SkillBranchId => skillBranchId_;

	public static BabelTowerCtx Create()
	{
		return new BabelTowerCtx();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BabelTowerCtx()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BabelTowerCtx(BabelTowerCtx other)
		: this()
	{
		levelsId_ = other.levelsId_;
		selectBuff_ = other.selectBuff_.Clone();
		skillBranchId_ = other.skillBranchId_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BabelTowerCtx Clone()
	{
		return new BabelTowerCtx(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as BabelTowerCtx);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(BabelTowerCtx other)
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
		if (!skillBranchId_.Equals(other.skillBranchId_))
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
		num ^= ((object)skillBranchId_).GetHashCode();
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
		skillBranchId_.WriteTo(ref output, _repeated_skillBranchId_codec);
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
		num += skillBranchId_.CalculateSize(_repeated_skillBranchId_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(BabelTowerCtx other)
	{
		if (other != null)
		{
			if (other.LevelsId != 0)
			{
				LevelsId = other.LevelsId;
			}
			selectBuff_.Add((IEnumerable<int>)other.selectBuff_);
			skillBranchId_.Add((IEnumerable<int>)other.skillBranchId_);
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
				skillBranchId_.AddEntriesFrom(ref input, _repeated_skillBranchId_codec);
				break;
			}
		}
	}
}
