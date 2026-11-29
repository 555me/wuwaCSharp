using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class BossPilingCtx : IMessage<BossPilingCtx>, IMessage, IEquatable<BossPilingCtx>, IDeepCloneable<BossPilingCtx>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int BossPilingLevelIdFieldNumber = 1;

	private int bossPilingLevelId_;

	public const int SkillBranchIdFieldNumber = 2;

	private static readonly FieldCodec<int> _repeated_skillBranchId_codec = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> skillBranchId_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int BossPilingLevelId
	{
		get
		{
			return bossPilingLevelId_;
		}
		set
		{
			bossPilingLevelId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> SkillBranchId => skillBranchId_;

	public static BossPilingCtx Create()
	{
		return new BossPilingCtx();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BossPilingCtx()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BossPilingCtx(BossPilingCtx other)
		: this()
	{
		bossPilingLevelId_ = other.bossPilingLevelId_;
		skillBranchId_ = other.skillBranchId_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BossPilingCtx Clone()
	{
		return new BossPilingCtx(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as BossPilingCtx);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(BossPilingCtx other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (BossPilingLevelId != other.BossPilingLevelId)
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
		if (BossPilingLevelId != 0)
		{
			num ^= BossPilingLevelId.GetHashCode();
		}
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
		if (BossPilingLevelId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(BossPilingLevelId);
		}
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
		if (BossPilingLevelId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BossPilingLevelId);
		}
		num += skillBranchId_.CalculateSize(_repeated_skillBranchId_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(BossPilingCtx other)
	{
		if (other != null)
		{
			if (other.BossPilingLevelId != 0)
			{
				BossPilingLevelId = other.BossPilingLevelId;
			}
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
				BossPilingLevelId = input.ReadInt32();
				break;
			case 16u:
			case 18u:
				skillBranchId_.AddEntriesFrom(ref input, _repeated_skillBranchId_codec);
				break;
			}
		}
	}
}
