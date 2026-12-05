using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.MotorFightMonsterDropNotify)]
public sealed class MotorFightMonsterDropNotify : IMessage<MotorFightMonsterDropNotify>, IMessage, IEquatable<MotorFightMonsterDropNotify>, IDeepCloneable<MotorFightMonsterDropNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int SubLevelIndexFieldNumber = 11;

	private int subLevelIndex_;

	public const int WaveGroupIndexFieldNumber = 14;

	private int waveGroupIndex_;

	public const int MonsterIdFieldNumber = 4;

	private int monsterId_;

	public const int BuffGateIdFieldNumber = 15;

	private int buffGateId_;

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
	public int MonsterId
	{
		get
		{
			return monsterId_;
		}
		set
		{
			monsterId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int BuffGateId
	{
		get
		{
			return buffGateId_;
		}
		set
		{
			buffGateId_ = value;
		}
	}

	public static MotorFightMonsterDropNotify Create()
	{
		return new MotorFightMonsterDropNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotorFightMonsterDropNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotorFightMonsterDropNotify(MotorFightMonsterDropNotify other)
		: this()
	{
		subLevelIndex_ = other.subLevelIndex_;
		waveGroupIndex_ = other.waveGroupIndex_;
		monsterId_ = other.monsterId_;
		buffGateId_ = other.buffGateId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotorFightMonsterDropNotify Clone()
	{
		return new MotorFightMonsterDropNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as MotorFightMonsterDropNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MotorFightMonsterDropNotify other)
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
		if (MonsterId != other.MonsterId)
		{
			return false;
		}
		if (BuffGateId != other.BuffGateId)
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
		if (MonsterId != 0)
		{
			num ^= MonsterId.GetHashCode();
		}
		if (BuffGateId != 0)
		{
			num ^= BuffGateId.GetHashCode();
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
		if (MonsterId != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(MonsterId);
		}
		if (SubLevelIndex != 0)
		{
			output.WriteRawTag((byte)88);
			output.WriteInt32(SubLevelIndex);
		}
		if (WaveGroupIndex != 0)
		{
			output.WriteRawTag((byte)112);
			output.WriteInt32(WaveGroupIndex);
		}
		if (BuffGateId != 0)
		{
			output.WriteRawTag((byte)120);
			output.WriteInt32(BuffGateId);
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
		if (MonsterId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MonsterId);
		}
		if (BuffGateId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BuffGateId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(MotorFightMonsterDropNotify other)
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
			if (other.MonsterId != 0)
			{
				MonsterId = other.MonsterId;
			}
			if (other.BuffGateId != 0)
			{
				BuffGateId = other.BuffGateId;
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
			case 32u:
				MonsterId = input.ReadInt32();
				break;
			case 88u:
				SubLevelIndex = input.ReadInt32();
				break;
			case 112u:
				WaveGroupIndex = input.ReadInt32();
				break;
			case 120u:
				BuffGateId = input.ReadInt32();
				break;
			}
		}
	}
}
