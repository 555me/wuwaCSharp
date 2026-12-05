using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.MotorFightBossDropNotify)]
public sealed class MotorFightBossDropNotify : IMessage<MotorFightBossDropNotify>, IMessage, IEquatable<MotorFightBossDropNotify>, IDeepCloneable<MotorFightBossDropNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int SubLevelIndexFieldNumber = 2;

	private int subLevelIndex_;

	public const int WaveGroupIndexFieldNumber = 4;

	private int waveGroupIndex_;

	public const int BossIdFieldNumber = 9;

	private int bossId_;

	public const int DropsFieldNumber = 8;

	private static readonly FieldCodec<MotorFightCollectionDrop> _repeated_drops_codec = FieldCodec.ForMessage<MotorFightCollectionDrop>(66u, MotorFightCollectionDrop.Parser);

	private readonly RepeatedField<MotorFightCollectionDrop> drops_ = new RepeatedField<MotorFightCollectionDrop>();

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
	public RepeatedField<MotorFightCollectionDrop> Drops => drops_;

	public static MotorFightBossDropNotify Create()
	{
		return new MotorFightBossDropNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotorFightBossDropNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotorFightBossDropNotify(MotorFightBossDropNotify other)
		: this()
	{
		subLevelIndex_ = other.subLevelIndex_;
		waveGroupIndex_ = other.waveGroupIndex_;
		bossId_ = other.bossId_;
		drops_ = other.drops_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotorFightBossDropNotify Clone()
	{
		return new MotorFightBossDropNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as MotorFightBossDropNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MotorFightBossDropNotify other)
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
		if (!drops_.Equals(other.drops_))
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
		num ^= ((object)drops_).GetHashCode();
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
		if (SubLevelIndex != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(SubLevelIndex);
		}
		if (WaveGroupIndex != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(WaveGroupIndex);
		}
		drops_.WriteTo(ref output, _repeated_drops_codec);
		if (BossId != 0)
		{
			output.WriteRawTag((byte)72);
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
		num += drops_.CalculateSize(_repeated_drops_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(MotorFightBossDropNotify other)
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
			drops_.Add((IEnumerable<MotorFightCollectionDrop>)other.drops_);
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
				SubLevelIndex = input.ReadInt32();
				break;
			case 32u:
				WaveGroupIndex = input.ReadInt32();
				break;
			case 66u:
				drops_.AddEntriesFrom(ref input, _repeated_drops_codec);
				break;
			case 72u:
				BossId = input.ReadInt32();
				break;
			}
		}
	}
}
