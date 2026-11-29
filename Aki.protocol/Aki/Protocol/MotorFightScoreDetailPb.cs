using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class MotorFightScoreDetailPb : IMessage<MotorFightScoreDetailPb>, IMessage, IEquatable<MotorFightScoreDetailPb>, IDeepCloneable<MotorFightScoreDetailPb>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int CollectionScoreFieldNumber = 1;

	private int collectionScore_;

	public const int WaveScoreFieldNumber = 2;

	private int waveScore_;

	public const int MonsterScoreFieldNumber = 3;

	private int monsterScore_;

	public const int BuffGateScoreFieldNumber = 4;

	private int buffGateScore_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CollectionScore
	{
		get
		{
			return collectionScore_;
		}
		set
		{
			collectionScore_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int WaveScore
	{
		get
		{
			return waveScore_;
		}
		set
		{
			waveScore_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int MonsterScore
	{
		get
		{
			return monsterScore_;
		}
		set
		{
			monsterScore_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int BuffGateScore
	{
		get
		{
			return buffGateScore_;
		}
		set
		{
			buffGateScore_ = value;
		}
	}

	public static MotorFightScoreDetailPb Create()
	{
		return new MotorFightScoreDetailPb();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotorFightScoreDetailPb()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotorFightScoreDetailPb(MotorFightScoreDetailPb other)
		: this()
	{
		collectionScore_ = other.collectionScore_;
		waveScore_ = other.waveScore_;
		monsterScore_ = other.monsterScore_;
		buffGateScore_ = other.buffGateScore_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotorFightScoreDetailPb Clone()
	{
		return new MotorFightScoreDetailPb(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as MotorFightScoreDetailPb);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MotorFightScoreDetailPb other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (CollectionScore != other.CollectionScore)
		{
			return false;
		}
		if (WaveScore != other.WaveScore)
		{
			return false;
		}
		if (MonsterScore != other.MonsterScore)
		{
			return false;
		}
		if (BuffGateScore != other.BuffGateScore)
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
		if (CollectionScore != 0)
		{
			num ^= CollectionScore.GetHashCode();
		}
		if (WaveScore != 0)
		{
			num ^= WaveScore.GetHashCode();
		}
		if (MonsterScore != 0)
		{
			num ^= MonsterScore.GetHashCode();
		}
		if (BuffGateScore != 0)
		{
			num ^= BuffGateScore.GetHashCode();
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
		if (CollectionScore != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(CollectionScore);
		}
		if (WaveScore != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(WaveScore);
		}
		if (MonsterScore != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(MonsterScore);
		}
		if (BuffGateScore != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(BuffGateScore);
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
		if (CollectionScore != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CollectionScore);
		}
		if (WaveScore != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(WaveScore);
		}
		if (MonsterScore != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MonsterScore);
		}
		if (BuffGateScore != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BuffGateScore);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(MotorFightScoreDetailPb other)
	{
		if (other != null)
		{
			if (other.CollectionScore != 0)
			{
				CollectionScore = other.CollectionScore;
			}
			if (other.WaveScore != 0)
			{
				WaveScore = other.WaveScore;
			}
			if (other.MonsterScore != 0)
			{
				MonsterScore = other.MonsterScore;
			}
			if (other.BuffGateScore != 0)
			{
				BuffGateScore = other.BuffGateScore;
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
				CollectionScore = input.ReadInt32();
				break;
			case 16u:
				WaveScore = input.ReadInt32();
				break;
			case 24u:
				MonsterScore = input.ReadInt32();
				break;
			case 32u:
				BuffGateScore = input.ReadInt32();
				break;
			}
		}
	}
}
