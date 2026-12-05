using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class TowerDifficultyPb : IMessage<TowerDifficultyPb>, IMessage, IEquatable<TowerDifficultyPb>, IDeepCloneable<TowerDifficultyPb>, IBufferMessage
{
	private static readonly MessageParser<TowerDifficultyPb> _parser = new MessageParser<TowerDifficultyPb>((Func<TowerDifficultyPb>)(() => new TowerDifficultyPb()));

	private UnknownFieldSet _unknownFields;

	public const int DifficultyFieldNumber = 1;

	private int difficulty_;

	public const int RewardIndexFieldNumber = 2;

	private static readonly FieldCodec<int> _repeated_rewardIndex_codec = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> rewardIndex_ = new RepeatedField<int>();

	public const int TowerAreasFieldNumber = 3;

	private static readonly FieldCodec<TowerAreaPb> _repeated_towerAreas_codec = FieldCodec.ForMessage<TowerAreaPb>(26u, TowerAreaPb.Parser);

	private readonly RepeatedField<TowerAreaPb> towerAreas_ = new RepeatedField<TowerAreaPb>();

	public const int MaxStarFieldNumber = 4;

	private int maxStar_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<TowerDifficultyPb> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Difficulty
	{
		get
		{
			return difficulty_;
		}
		set
		{
			difficulty_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> RewardIndex => rewardIndex_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<TowerAreaPb> TowerAreas => towerAreas_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int MaxStar
	{
		get
		{
			return maxStar_;
		}
		set
		{
			maxStar_ = value;
		}
	}

	public static TowerDifficultyPb Create()
	{
		return new TowerDifficultyPb();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TowerDifficultyPb()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TowerDifficultyPb(TowerDifficultyPb other)
		: this()
	{
		difficulty_ = other.difficulty_;
		rewardIndex_ = other.rewardIndex_.Clone();
		towerAreas_ = other.towerAreas_.Clone();
		maxStar_ = other.maxStar_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TowerDifficultyPb Clone()
	{
		return new TowerDifficultyPb(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as TowerDifficultyPb);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(TowerDifficultyPb other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Difficulty != other.Difficulty)
		{
			return false;
		}
		if (!rewardIndex_.Equals(other.rewardIndex_))
		{
			return false;
		}
		if (!towerAreas_.Equals(other.towerAreas_))
		{
			return false;
		}
		if (MaxStar != other.MaxStar)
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
		if (Difficulty != 0)
		{
			num ^= Difficulty.GetHashCode();
		}
		num ^= ((object)rewardIndex_).GetHashCode();
		num ^= ((object)towerAreas_).GetHashCode();
		if (MaxStar != 0)
		{
			num ^= MaxStar.GetHashCode();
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
		if (Difficulty != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(Difficulty);
		}
		rewardIndex_.WriteTo(ref output, _repeated_rewardIndex_codec);
		towerAreas_.WriteTo(ref output, _repeated_towerAreas_codec);
		if (MaxStar != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(MaxStar);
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
		if (Difficulty != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Difficulty);
		}
		num += rewardIndex_.CalculateSize(_repeated_rewardIndex_codec);
		num += towerAreas_.CalculateSize(_repeated_towerAreas_codec);
		if (MaxStar != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MaxStar);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(TowerDifficultyPb other)
	{
		if (other != null)
		{
			if (other.Difficulty != 0)
			{
				Difficulty = other.Difficulty;
			}
			rewardIndex_.Add((IEnumerable<int>)other.rewardIndex_);
			towerAreas_.Add((IEnumerable<TowerAreaPb>)other.towerAreas_);
			if (other.MaxStar != 0)
			{
				MaxStar = other.MaxStar;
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
				Difficulty = input.ReadInt32();
				break;
			case 16u:
			case 18u:
				rewardIndex_.AddEntriesFrom(ref input, _repeated_rewardIndex_codec);
				break;
			case 26u:
				towerAreas_.AddEntriesFrom(ref input, _repeated_towerAreas_codec);
				break;
			case 32u:
				MaxStar = input.ReadInt32();
				break;
			}
		}
	}
}
