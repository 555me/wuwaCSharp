using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class OneQuestBranchPageInfo : IMessage<OneQuestBranchPageInfo>, IMessage, IEquatable<OneQuestBranchPageInfo>, IDeepCloneable<OneQuestBranchPageInfo>, IBufferMessage
{
	private static readonly MessageParser<OneQuestBranchPageInfo> _parser = new MessageParser<OneQuestBranchPageInfo>((Func<OneQuestBranchPageInfo>)(() => new OneQuestBranchPageInfo()));

	private UnknownFieldSet _unknownFields;

	public const int IdFieldNumber = 1;

	private int id_;

	public const int CurBranchFieldNumber = 2;

	private int curBranch_;

	public const int CompleteBranchesFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_completeBranches_codec = FieldCodec.ForInt32(26u);

	private readonly RepeatedField<int> completeBranches_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<OneQuestBranchPageInfo> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Id
	{
		get
		{
			return id_;
		}
		set
		{
			id_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CurBranch
	{
		get
		{
			return curBranch_;
		}
		set
		{
			curBranch_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> CompleteBranches => completeBranches_;

	public static OneQuestBranchPageInfo Create()
	{
		return new OneQuestBranchPageInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OneQuestBranchPageInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OneQuestBranchPageInfo(OneQuestBranchPageInfo other)
		: this()
	{
		id_ = other.id_;
		curBranch_ = other.curBranch_;
		completeBranches_ = other.completeBranches_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OneQuestBranchPageInfo Clone()
	{
		return new OneQuestBranchPageInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as OneQuestBranchPageInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(OneQuestBranchPageInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Id != other.Id)
		{
			return false;
		}
		if (CurBranch != other.CurBranch)
		{
			return false;
		}
		if (!completeBranches_.Equals(other.completeBranches_))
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
		if (Id != 0)
		{
			num ^= Id.GetHashCode();
		}
		if (CurBranch != 0)
		{
			num ^= CurBranch.GetHashCode();
		}
		num ^= ((object)completeBranches_).GetHashCode();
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
		if (Id != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(Id);
		}
		if (CurBranch != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(CurBranch);
		}
		completeBranches_.WriteTo(ref output, _repeated_completeBranches_codec);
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
		if (Id != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Id);
		}
		if (CurBranch != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CurBranch);
		}
		num += completeBranches_.CalculateSize(_repeated_completeBranches_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(OneQuestBranchPageInfo other)
	{
		if (other != null)
		{
			if (other.Id != 0)
			{
				Id = other.Id;
			}
			if (other.CurBranch != 0)
			{
				CurBranch = other.CurBranch;
			}
			completeBranches_.Add((IEnumerable<int>)other.completeBranches_);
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
				Id = input.ReadInt32();
				break;
			case 16u:
				CurBranch = input.ReadInt32();
				break;
			case 24u:
			case 26u:
				completeBranches_.AddEntriesFrom(ref input, _repeated_completeBranches_codec);
				break;
			}
		}
	}
}
