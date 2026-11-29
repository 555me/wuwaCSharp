using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.RoverRogueGainGetOrLoseNotify)]
public sealed class RoverRogueGainGetOrLoseNotify : IMessage<RoverRogueGainGetOrLoseNotify>, IMessage, IEquatable<RoverRogueGainGetOrLoseNotify>, IDeepCloneable<RoverRogueGainGetOrLoseNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int RoverRogueGainEntryIncIdGetFieldNumber = 10;

	private static readonly FieldCodec<RoverRogueGainEntry> _repeated_roverRogueGainEntryIncIdGet_codec = FieldCodec.ForMessage<RoverRogueGainEntry>(82u, RoverRogueGainEntry.Parser);

	private readonly RepeatedField<RoverRogueGainEntry> roverRogueGainEntryIncIdGet_ = new RepeatedField<RoverRogueGainEntry>();

	public const int RoverRogueGainEntryIncIdLoseFieldNumber = 6;

	private static readonly FieldCodec<RoverRogueGainEntry> _repeated_roverRogueGainEntryIncIdLose_codec = FieldCodec.ForMessage<RoverRogueGainEntry>(50u, RoverRogueGainEntry.Parser);

	private readonly RepeatedField<RoverRogueGainEntry> roverRogueGainEntryIncIdLose_ = new RepeatedField<RoverRogueGainEntry>();

	public const int DataFieldNumber = 9;

	private static readonly FieldCodec<RoverRogueGetOrLoseData> _repeated_data_codec = FieldCodec.ForMessage<RoverRogueGetOrLoseData>(74u, RoverRogueGetOrLoseData.Parser);

	private readonly RepeatedField<RoverRogueGetOrLoseData> data_ = new RepeatedField<RoverRogueGetOrLoseData>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<RoverRogueGainEntry> RoverRogueGainEntryIncIdGet => roverRogueGainEntryIncIdGet_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<RoverRogueGainEntry> RoverRogueGainEntryIncIdLose => roverRogueGainEntryIncIdLose_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<RoverRogueGetOrLoseData> Data => data_;

	public static RoverRogueGainGetOrLoseNotify Create()
	{
		return new RoverRogueGainGetOrLoseNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoverRogueGainGetOrLoseNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoverRogueGainGetOrLoseNotify(RoverRogueGainGetOrLoseNotify other)
		: this()
	{
		roverRogueGainEntryIncIdGet_ = other.roverRogueGainEntryIncIdGet_.Clone();
		roverRogueGainEntryIncIdLose_ = other.roverRogueGainEntryIncIdLose_.Clone();
		data_ = other.data_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoverRogueGainGetOrLoseNotify Clone()
	{
		return new RoverRogueGainGetOrLoseNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RoverRogueGainGetOrLoseNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RoverRogueGainGetOrLoseNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!roverRogueGainEntryIncIdGet_.Equals(other.roverRogueGainEntryIncIdGet_))
		{
			return false;
		}
		if (!roverRogueGainEntryIncIdLose_.Equals(other.roverRogueGainEntryIncIdLose_))
		{
			return false;
		}
		if (!data_.Equals(other.data_))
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
		num ^= ((object)roverRogueGainEntryIncIdGet_).GetHashCode();
		num ^= ((object)roverRogueGainEntryIncIdLose_).GetHashCode();
		num ^= ((object)data_).GetHashCode();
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
		roverRogueGainEntryIncIdLose_.WriteTo(ref output, _repeated_roverRogueGainEntryIncIdLose_codec);
		data_.WriteTo(ref output, _repeated_data_codec);
		roverRogueGainEntryIncIdGet_.WriteTo(ref output, _repeated_roverRogueGainEntryIncIdGet_codec);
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
		num += roverRogueGainEntryIncIdGet_.CalculateSize(_repeated_roverRogueGainEntryIncIdGet_codec);
		num += roverRogueGainEntryIncIdLose_.CalculateSize(_repeated_roverRogueGainEntryIncIdLose_codec);
		num += data_.CalculateSize(_repeated_data_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RoverRogueGainGetOrLoseNotify other)
	{
		if (other != null)
		{
			roverRogueGainEntryIncIdGet_.Add((IEnumerable<RoverRogueGainEntry>)other.roverRogueGainEntryIncIdGet_);
			roverRogueGainEntryIncIdLose_.Add((IEnumerable<RoverRogueGainEntry>)other.roverRogueGainEntryIncIdLose_);
			data_.Add((IEnumerable<RoverRogueGetOrLoseData>)other.data_);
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
			case 50u:
				roverRogueGainEntryIncIdLose_.AddEntriesFrom(ref input, _repeated_roverRogueGainEntryIncIdLose_codec);
				break;
			case 74u:
				data_.AddEntriesFrom(ref input, _repeated_data_codec);
				break;
			case 82u:
				roverRogueGainEntryIncIdGet_.AddEntriesFrom(ref input, _repeated_roverRogueGainEntryIncIdGet_codec);
				break;
			}
		}
	}
}
