using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class RoleTowerFloorBranchInfo : IMessage<RoleTowerFloorBranchInfo>, IMessage, IEquatable<RoleTowerFloorBranchInfo>, IDeepCloneable<RoleTowerFloorBranchInfo>, IBufferMessage
{
	private static readonly MessageParser<RoleTowerFloorBranchInfo> _parser = new MessageParser<RoleTowerFloorBranchInfo>((Func<RoleTowerFloorBranchInfo>)(() => new RoleTowerFloorBranchInfo()));

	private UnknownFieldSet _unknownFields;

	public const int BranchIndexFieldNumber = 1;

	private int branchIndex_;

	public const int MonsterPreviewIdsFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_monsterPreviewIds_codec = FieldCodec.ForInt32(26u);

	private readonly RepeatedField<int> monsterPreviewIds_ = new RepeatedField<int>();

	public const int TokenRewardsFieldNumber = 4;

	private static readonly FieldCodec<RoleTowerTokenCount> _repeated_tokenRewards_codec = FieldCodec.ForMessage<RoleTowerTokenCount>(34u, RoleTowerTokenCount.Parser);

	private readonly RepeatedField<RoleTowerTokenCount> tokenRewards_ = new RepeatedField<RoleTowerTokenCount>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<RoleTowerFloorBranchInfo> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> MonsterPreviewIds => monsterPreviewIds_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<RoleTowerTokenCount> TokenRewards => tokenRewards_;

	public static RoleTowerFloorBranchInfo Create()
	{
		return new RoleTowerFloorBranchInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleTowerFloorBranchInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleTowerFloorBranchInfo(RoleTowerFloorBranchInfo other)
		: this()
	{
		branchIndex_ = other.branchIndex_;
		monsterPreviewIds_ = other.monsterPreviewIds_.Clone();
		tokenRewards_ = other.tokenRewards_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleTowerFloorBranchInfo Clone()
	{
		return new RoleTowerFloorBranchInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RoleTowerFloorBranchInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RoleTowerFloorBranchInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (BranchIndex != other.BranchIndex)
		{
			return false;
		}
		if (!monsterPreviewIds_.Equals(other.monsterPreviewIds_))
		{
			return false;
		}
		if (!tokenRewards_.Equals(other.tokenRewards_))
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
		if (BranchIndex != 0)
		{
			num ^= BranchIndex.GetHashCode();
		}
		num ^= ((object)monsterPreviewIds_).GetHashCode();
		num ^= ((object)tokenRewards_).GetHashCode();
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
		if (BranchIndex != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(BranchIndex);
		}
		monsterPreviewIds_.WriteTo(ref output, _repeated_monsterPreviewIds_codec);
		tokenRewards_.WriteTo(ref output, _repeated_tokenRewards_codec);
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
		if (BranchIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BranchIndex);
		}
		num += monsterPreviewIds_.CalculateSize(_repeated_monsterPreviewIds_codec);
		num += tokenRewards_.CalculateSize(_repeated_tokenRewards_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RoleTowerFloorBranchInfo other)
	{
		if (other != null)
		{
			if (other.BranchIndex != 0)
			{
				BranchIndex = other.BranchIndex;
			}
			monsterPreviewIds_.Add((IEnumerable<int>)other.monsterPreviewIds_);
			tokenRewards_.Add((IEnumerable<RoleTowerTokenCount>)other.tokenRewards_);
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
				BranchIndex = input.ReadInt32();
				break;
			case 24u:
			case 26u:
				monsterPreviewIds_.AddEntriesFrom(ref input, _repeated_monsterPreviewIds_codec);
				break;
			case 34u:
				tokenRewards_.AddEntriesFrom(ref input, _repeated_tokenRewards_codec);
				break;
			}
		}
	}
}
