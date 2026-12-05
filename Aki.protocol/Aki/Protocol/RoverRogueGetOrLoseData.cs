using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class RoverRogueGetOrLoseData : IMessage<RoverRogueGetOrLoseData>, IMessage, IEquatable<RoverRogueGetOrLoseData>, IDeepCloneable<RoverRogueGetOrLoseData>, IBufferMessage
{
	private static readonly MessageParser<RoverRogueGetOrLoseData> _parser = new MessageParser<RoverRogueGetOrLoseData>((Func<RoverRogueGetOrLoseData>)(() => new RoverRogueGetOrLoseData()));

	private UnknownFieldSet _unknownFields;

	public const int EffectIdFieldNumber = 1;

	private int effectId_;

	public const int RoverRogueGainEntryIncIdGetFieldNumber = 2;

	private static readonly FieldCodec<RoverRogueGainEntry> _repeated_roverRogueGainEntryIncIdGet_codec = FieldCodec.ForMessage<RoverRogueGainEntry>(18u, RoverRogueGainEntry.Parser);

	private readonly RepeatedField<RoverRogueGainEntry> roverRogueGainEntryIncIdGet_ = new RepeatedField<RoverRogueGainEntry>();

	public const int RoverRogueGainEntryIncIdLoseFieldNumber = 3;

	private static readonly FieldCodec<RoverRogueGainEntry> _repeated_roverRogueGainEntryIncIdLose_codec = FieldCodec.ForMessage<RoverRogueGainEntry>(26u, RoverRogueGainEntry.Parser);

	private readonly RepeatedField<RoverRogueGainEntry> roverRogueGainEntryIncIdLose_ = new RepeatedField<RoverRogueGainEntry>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<RoverRogueGetOrLoseData> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int EffectId
	{
		get
		{
			return effectId_;
		}
		set
		{
			effectId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<RoverRogueGainEntry> RoverRogueGainEntryIncIdGet => roverRogueGainEntryIncIdGet_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<RoverRogueGainEntry> RoverRogueGainEntryIncIdLose => roverRogueGainEntryIncIdLose_;

	public static RoverRogueGetOrLoseData Create()
	{
		return new RoverRogueGetOrLoseData();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoverRogueGetOrLoseData()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoverRogueGetOrLoseData(RoverRogueGetOrLoseData other)
		: this()
	{
		effectId_ = other.effectId_;
		roverRogueGainEntryIncIdGet_ = other.roverRogueGainEntryIncIdGet_.Clone();
		roverRogueGainEntryIncIdLose_ = other.roverRogueGainEntryIncIdLose_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoverRogueGetOrLoseData Clone()
	{
		return new RoverRogueGetOrLoseData(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RoverRogueGetOrLoseData);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RoverRogueGetOrLoseData other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (EffectId != other.EffectId)
		{
			return false;
		}
		if (!roverRogueGainEntryIncIdGet_.Equals(other.roverRogueGainEntryIncIdGet_))
		{
			return false;
		}
		if (!roverRogueGainEntryIncIdLose_.Equals(other.roverRogueGainEntryIncIdLose_))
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
		if (EffectId != 0)
		{
			num ^= EffectId.GetHashCode();
		}
		num ^= ((object)roverRogueGainEntryIncIdGet_).GetHashCode();
		num ^= ((object)roverRogueGainEntryIncIdLose_).GetHashCode();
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
		if (EffectId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(EffectId);
		}
		roverRogueGainEntryIncIdGet_.WriteTo(ref output, _repeated_roverRogueGainEntryIncIdGet_codec);
		roverRogueGainEntryIncIdLose_.WriteTo(ref output, _repeated_roverRogueGainEntryIncIdLose_codec);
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
		if (EffectId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EffectId);
		}
		num += roverRogueGainEntryIncIdGet_.CalculateSize(_repeated_roverRogueGainEntryIncIdGet_codec);
		num += roverRogueGainEntryIncIdLose_.CalculateSize(_repeated_roverRogueGainEntryIncIdLose_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RoverRogueGetOrLoseData other)
	{
		if (other != null)
		{
			if (other.EffectId != 0)
			{
				EffectId = other.EffectId;
			}
			roverRogueGainEntryIncIdGet_.Add((IEnumerable<RoverRogueGainEntry>)other.roverRogueGainEntryIncIdGet_);
			roverRogueGainEntryIncIdLose_.Add((IEnumerable<RoverRogueGainEntry>)other.roverRogueGainEntryIncIdLose_);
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
				EffectId = input.ReadInt32();
				break;
			case 18u:
				roverRogueGainEntryIncIdGet_.AddEntriesFrom(ref input, _repeated_roverRogueGainEntryIncIdGet_codec);
				break;
			case 26u:
				roverRogueGainEntryIncIdLose_.AddEntriesFrom(ref input, _repeated_roverRogueGainEntryIncIdLose_codec);
				break;
			}
		}
	}
}
