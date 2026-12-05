using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.MotorFightSelectCollectionRequest)]
public sealed class MotorFightSelectCollectionRequest : IMessage<MotorFightSelectCollectionRequest>, IMessage, IEquatable<MotorFightSelectCollectionRequest>, IDeepCloneable<MotorFightSelectCollectionRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int SubLevelIndexFieldNumber = 10;

	private int subLevelIndex_;

	public const int WaveGroupIndexFieldNumber = 9;

	private int waveGroupIndex_;

	public const int BossIdFieldNumber = 13;

	private int bossId_;

	public const int PosFieldNumber = 3;

	private MotorFightCollectionPos pos_;

	public const int PlayerHpFieldNumber = 2;

	private int playerHp_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int SubLevelIndex
	{
		get
		{
			return subLevelIndex_;
		}
		set
		{
			subLevelIndex_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int WaveGroupIndex
	{
		get
		{
			return waveGroupIndex_;
		}
		set
		{
			waveGroupIndex_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int BossId
	{
		get
		{
			return bossId_;
		}
		set
		{
			bossId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotorFightCollectionPos Pos
	{
		get
		{
			return pos_;
		}
		set
		{
			pos_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int PlayerHp
	{
		get
		{
			return playerHp_;
		}
		set
		{
			playerHp_ = value;
		}
	}

	public static MotorFightSelectCollectionRequest Create()
	{
		return new MotorFightSelectCollectionRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotorFightSelectCollectionRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotorFightSelectCollectionRequest(MotorFightSelectCollectionRequest other)
		: this()
	{
		subLevelIndex_ = other.subLevelIndex_;
		waveGroupIndex_ = other.waveGroupIndex_;
		bossId_ = other.bossId_;
		pos_ = other.pos_;
		playerHp_ = other.playerHp_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotorFightSelectCollectionRequest Clone()
	{
		return new MotorFightSelectCollectionRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as MotorFightSelectCollectionRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MotorFightSelectCollectionRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (SubLevelIndex != other.SubLevelIndex)
		{
			return false;
		}
		if (WaveGroupIndex != other.WaveGroupIndex)
		{
			return false;
		}
		if (BossId != other.BossId)
		{
			return false;
		}
		if (Pos != other.Pos)
		{
			return false;
		}
		if (PlayerHp != other.PlayerHp)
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
		if (SubLevelIndex != 0)
		{
			num ^= SubLevelIndex.GetHashCode();
		}
		if (WaveGroupIndex != 0)
		{
			num ^= WaveGroupIndex.GetHashCode();
		}
		if (BossId != 0)
		{
			num ^= BossId.GetHashCode();
		}
		if (Pos != MotorFightCollectionPos.First)
		{
			num ^= Pos.GetHashCode();
		}
		if (PlayerHp != 0)
		{
			num ^= PlayerHp.GetHashCode();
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
		if (PlayerHp != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(PlayerHp);
		}
		if (Pos != MotorFightCollectionPos.First)
		{
			output.WriteRawTag((byte)24);
			output.WriteEnum((int)Pos);
		}
		if (WaveGroupIndex != 0)
		{
			output.WriteRawTag((byte)72);
			output.WriteInt32(WaveGroupIndex);
		}
		if (SubLevelIndex != 0)
		{
			output.WriteRawTag((byte)80);
			output.WriteInt32(SubLevelIndex);
		}
		if (BossId != 0)
		{
			output.WriteRawTag((byte)104);
			output.WriteInt32(BossId);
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
		if (SubLevelIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SubLevelIndex);
		}
		if (WaveGroupIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(WaveGroupIndex);
		}
		if (BossId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BossId);
		}
		if (Pos != MotorFightCollectionPos.First)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Pos);
		}
		if (PlayerHp != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PlayerHp);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(MotorFightSelectCollectionRequest other)
	{
		if (other != null)
		{
			if (other.SubLevelIndex != 0)
			{
				SubLevelIndex = other.SubLevelIndex;
			}
			if (other.WaveGroupIndex != 0)
			{
				WaveGroupIndex = other.WaveGroupIndex;
			}
			if (other.BossId != 0)
			{
				BossId = other.BossId;
			}
			if (other.Pos != MotorFightCollectionPos.First)
			{
				Pos = other.Pos;
			}
			if (other.PlayerHp != 0)
			{
				PlayerHp = other.PlayerHp;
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
				PlayerHp = input.ReadInt32();
				break;
			case 24u:
				Pos = (MotorFightCollectionPos)input.ReadEnum();
				break;
			case 72u:
				WaveGroupIndex = input.ReadInt32();
				break;
			case 80u:
				SubLevelIndex = input.ReadInt32();
				break;
			case 104u:
				BossId = input.ReadInt32();
				break;
			}
		}
	}
}
