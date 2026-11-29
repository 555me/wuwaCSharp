using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class RhythmShipPlanetPb : IMessage<RhythmShipPlanetPb>, IMessage, IEquatable<RhythmShipPlanetPb>, IDeepCloneable<RhythmShipPlanetPb>, IBufferMessage
{
	private static readonly MessageParser<RhythmShipPlanetPb> _parser = new MessageParser<RhythmShipPlanetPb>((Func<RhythmShipPlanetPb>)(() => new RhythmShipPlanetPb()));

	private UnknownFieldSet _unknownFields;

	public const int PlanetIdFieldNumber = 1;

	private int planetId_;

	public const int OpenTimeFieldNumber = 2;

	private long openTime_;

	public const int RhythmShipLevelPbFieldNumber = 3;

	private static readonly FieldCodec<RhythmShipLevelPb> _repeated_rhythmShipLevelPb_codec = FieldCodec.ForMessage<RhythmShipLevelPb>(26u, Aki.Protocol.RhythmShipLevelPb.Parser);

	private readonly RepeatedField<RhythmShipLevelPb> rhythmShipLevelPb_ = new RepeatedField<RhythmShipLevelPb>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<RhythmShipPlanetPb> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int PlanetId
	{
		get
		{
			return planetId_;
		}
		set
		{
			planetId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long OpenTime
	{
		get
		{
			return openTime_;
		}
		set
		{
			openTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<RhythmShipLevelPb> RhythmShipLevelPb => rhythmShipLevelPb_;

	public static RhythmShipPlanetPb Create()
	{
		return new RhythmShipPlanetPb();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RhythmShipPlanetPb()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RhythmShipPlanetPb(RhythmShipPlanetPb other)
		: this()
	{
		planetId_ = other.planetId_;
		openTime_ = other.openTime_;
		rhythmShipLevelPb_ = other.rhythmShipLevelPb_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RhythmShipPlanetPb Clone()
	{
		return new RhythmShipPlanetPb(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RhythmShipPlanetPb);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RhythmShipPlanetPb other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (PlanetId != other.PlanetId)
		{
			return false;
		}
		if (OpenTime != other.OpenTime)
		{
			return false;
		}
		if (!rhythmShipLevelPb_.Equals(other.rhythmShipLevelPb_))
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
		if (PlanetId != 0)
		{
			num ^= PlanetId.GetHashCode();
		}
		if (OpenTime != 0L)
		{
			num ^= OpenTime.GetHashCode();
		}
		num ^= ((object)rhythmShipLevelPb_).GetHashCode();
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
		if (PlanetId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(PlanetId);
		}
		if (OpenTime != 0L)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt64(OpenTime);
		}
		rhythmShipLevelPb_.WriteTo(ref output, _repeated_rhythmShipLevelPb_codec);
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
		if (PlanetId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PlanetId);
		}
		if (OpenTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(OpenTime);
		}
		num += rhythmShipLevelPb_.CalculateSize(_repeated_rhythmShipLevelPb_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RhythmShipPlanetPb other)
	{
		if (other != null)
		{
			if (other.PlanetId != 0)
			{
				PlanetId = other.PlanetId;
			}
			if (other.OpenTime != 0L)
			{
				OpenTime = other.OpenTime;
			}
			rhythmShipLevelPb_.Add((IEnumerable<RhythmShipLevelPb>)other.rhythmShipLevelPb_);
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
				PlanetId = input.ReadInt32();
				break;
			case 16u:
				OpenTime = input.ReadInt64();
				break;
			case 26u:
				rhythmShipLevelPb_.AddEntriesFrom(ref input, _repeated_rhythmShipLevelPb_codec);
				break;
			}
		}
	}
}
