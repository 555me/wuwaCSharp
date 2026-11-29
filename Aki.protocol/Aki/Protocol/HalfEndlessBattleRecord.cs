using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class HalfEndlessBattleRecord : IMessage<HalfEndlessBattleRecord>, IMessage, IEquatable<HalfEndlessBattleRecord>, IDeepCloneable<HalfEndlessBattleRecord>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int BattleFormationFieldNumber = 1;

	private BattleFormation battleFormation_;

	public const int MaxScoreFieldNumber = 2;

	private int maxScore_;

	public const int MaxRoundFieldNumber = 3;

	private int maxRound_;

	public const int RoleLevelsFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_roleLevels_codec = FieldCodec.ForInt32(34u);

	private readonly RepeatedField<int> roleLevels_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BattleFormation BattleFormation
	{
		get
		{
			return battleFormation_;
		}
		set
		{
			battleFormation_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int MaxScore
	{
		get
		{
			return maxScore_;
		}
		set
		{
			maxScore_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int MaxRound
	{
		get
		{
			return maxRound_;
		}
		set
		{
			maxRound_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> RoleLevels => roleLevels_;

	public static HalfEndlessBattleRecord Create()
	{
		return new HalfEndlessBattleRecord();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HalfEndlessBattleRecord()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HalfEndlessBattleRecord(HalfEndlessBattleRecord other)
		: this()
	{
		battleFormation_ = ((other.battleFormation_ != null) ? other.battleFormation_.Clone() : null);
		maxScore_ = other.maxScore_;
		maxRound_ = other.maxRound_;
		roleLevels_ = other.roleLevels_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HalfEndlessBattleRecord Clone()
	{
		return new HalfEndlessBattleRecord(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as HalfEndlessBattleRecord);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(HalfEndlessBattleRecord other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(BattleFormation, other.BattleFormation))
		{
			return false;
		}
		if (MaxScore != other.MaxScore)
		{
			return false;
		}
		if (MaxRound != other.MaxRound)
		{
			return false;
		}
		if (!roleLevels_.Equals(other.roleLevels_))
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
		if (battleFormation_ != null)
		{
			num ^= BattleFormation.GetHashCode();
		}
		if (MaxScore != 0)
		{
			num ^= MaxScore.GetHashCode();
		}
		if (MaxRound != 0)
		{
			num ^= MaxRound.GetHashCode();
		}
		num ^= ((object)roleLevels_).GetHashCode();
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
		if (battleFormation_ != null)
		{
			output.WriteRawTag((byte)10);
			output.WriteMessage((IMessage)(object)BattleFormation);
		}
		if (MaxScore != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(MaxScore);
		}
		if (MaxRound != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(MaxRound);
		}
		roleLevels_.WriteTo(ref output, _repeated_roleLevels_codec);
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
		if (battleFormation_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)BattleFormation);
		}
		if (MaxScore != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MaxScore);
		}
		if (MaxRound != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MaxRound);
		}
		num += roleLevels_.CalculateSize(_repeated_roleLevels_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(HalfEndlessBattleRecord other)
	{
		if (other == null)
		{
			return;
		}
		if (other.battleFormation_ != null)
		{
			if (battleFormation_ == null)
			{
				BattleFormation = new BattleFormation();
			}
			BattleFormation.MergeFrom(other.BattleFormation);
		}
		if (other.MaxScore != 0)
		{
			MaxScore = other.MaxScore;
		}
		if (other.MaxRound != 0)
		{
			MaxRound = other.MaxRound;
		}
		roleLevels_.Add((IEnumerable<int>)other.roleLevels_);
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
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
				if (battleFormation_ == null)
				{
					BattleFormation = new BattleFormation();
				}
				input.ReadMessage((IMessage)(object)BattleFormation);
				break;
			case 16u:
				MaxScore = input.ReadInt32();
				break;
			case 24u:
				MaxRound = input.ReadInt32();
				break;
			case 32u:
			case 34u:
				roleLevels_.AddEntriesFrom(ref input, _repeated_roleLevels_codec);
				break;
			}
		}
	}
}
