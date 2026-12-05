using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class MotorFightWaveGroupPb : IMessage<MotorFightWaveGroupPb>, IMessage, IEquatable<MotorFightWaveGroupPb>, IDeepCloneable<MotorFightWaveGroupPb>, IBufferMessage
{
	private static readonly MessageParser<MotorFightWaveGroupPb> _parser = new MessageParser<MotorFightWaveGroupPb>((Func<MotorFightWaveGroupPb>)(() => new MotorFightWaveGroupPb()));

	private UnknownFieldSet _unknownFields;

	public const int WaveGroupIdFieldNumber = 1;

	private int waveGroupId_;

	public const int MonstersFieldNumber = 2;

	private static readonly FieldCodec<MotorFightMonsterPb> _repeated_monsters_codec = FieldCodec.ForMessage<MotorFightMonsterPb>(18u, MotorFightMonsterPb.Parser);

	private readonly RepeatedField<MotorFightMonsterPb> monsters_ = new RepeatedField<MotorFightMonsterPb>();

	public const int BossesFieldNumber = 3;

	private static readonly FieldCodec<MotorFightBossPb> _repeated_bosses_codec = FieldCodec.ForMessage<MotorFightBossPb>(26u, MotorFightBossPb.Parser);

	private readonly RepeatedField<MotorFightBossPb> bosses_ = new RepeatedField<MotorFightBossPb>();

	public const int BuffGatesFieldNumber = 4;

	private static readonly FieldCodec<MotorFightBuffGatePb> _repeated_buffGates_codec = FieldCodec.ForMessage<MotorFightBuffGatePb>(34u, MotorFightBuffGatePb.Parser);

	private readonly RepeatedField<MotorFightBuffGatePb> buffGates_ = new RepeatedField<MotorFightBuffGatePb>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<MotorFightWaveGroupPb> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int WaveGroupId
	{
		get
		{
			return waveGroupId_;
		}
		set
		{
			waveGroupId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<MotorFightMonsterPb> Monsters => monsters_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<MotorFightBossPb> Bosses => bosses_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<MotorFightBuffGatePb> BuffGates => buffGates_;

	public static MotorFightWaveGroupPb Create()
	{
		return new MotorFightWaveGroupPb();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotorFightWaveGroupPb()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotorFightWaveGroupPb(MotorFightWaveGroupPb other)
		: this()
	{
		waveGroupId_ = other.waveGroupId_;
		monsters_ = other.monsters_.Clone();
		bosses_ = other.bosses_.Clone();
		buffGates_ = other.buffGates_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotorFightWaveGroupPb Clone()
	{
		return new MotorFightWaveGroupPb(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as MotorFightWaveGroupPb);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MotorFightWaveGroupPb other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (WaveGroupId != other.WaveGroupId)
		{
			return false;
		}
		if (!monsters_.Equals(other.monsters_))
		{
			return false;
		}
		if (!bosses_.Equals(other.bosses_))
		{
			return false;
		}
		if (!buffGates_.Equals(other.buffGates_))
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
		if (WaveGroupId != 0)
		{
			num ^= WaveGroupId.GetHashCode();
		}
		num ^= ((object)monsters_).GetHashCode();
		num ^= ((object)bosses_).GetHashCode();
		num ^= ((object)buffGates_).GetHashCode();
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
		if (WaveGroupId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(WaveGroupId);
		}
		monsters_.WriteTo(ref output, _repeated_monsters_codec);
		bosses_.WriteTo(ref output, _repeated_bosses_codec);
		buffGates_.WriteTo(ref output, _repeated_buffGates_codec);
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
		if (WaveGroupId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(WaveGroupId);
		}
		num += monsters_.CalculateSize(_repeated_monsters_codec);
		num += bosses_.CalculateSize(_repeated_bosses_codec);
		num += buffGates_.CalculateSize(_repeated_buffGates_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(MotorFightWaveGroupPb other)
	{
		if (other != null)
		{
			if (other.WaveGroupId != 0)
			{
				WaveGroupId = other.WaveGroupId;
			}
			monsters_.Add((IEnumerable<MotorFightMonsterPb>)other.monsters_);
			bosses_.Add((IEnumerable<MotorFightBossPb>)other.bosses_);
			buffGates_.Add((IEnumerable<MotorFightBuffGatePb>)other.buffGates_);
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
				WaveGroupId = input.ReadInt32();
				break;
			case 18u:
				monsters_.AddEntriesFrom(ref input, _repeated_monsters_codec);
				break;
			case 26u:
				bosses_.AddEntriesFrom(ref input, _repeated_bosses_codec);
				break;
			case 34u:
				buffGates_.AddEntriesFrom(ref input, _repeated_buffGates_codec);
				break;
			}
		}
	}
}
