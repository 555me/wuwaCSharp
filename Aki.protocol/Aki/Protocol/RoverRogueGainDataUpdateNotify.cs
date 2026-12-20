using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.RoverRogueGainDataUpdateNotify)]
public sealed class RoverRogueGainDataUpdateNotify : IMessage<RoverRogueGainDataUpdateNotify>, IMessage, IEquatable<RoverRogueGainDataUpdateNotify>, IDeepCloneable<RoverRogueGainDataUpdateNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int TypeFieldNumber = 13;

	private RoverRogueGainDataType type_;

	public const int AddsFieldNumber = 6;

	private static readonly FieldCodec<RoverRogueGainEntry> _repeated_adds_codec = FieldCodec.ForMessage<RoverRogueGainEntry>(50u, RoverRogueGainEntry.Parser);

	private readonly RepeatedField<RoverRogueGainEntry> adds_ = new RepeatedField<RoverRogueGainEntry>();

	public const int RemoveIncIdsFieldNumber = 2;

	private static readonly FieldCodec<int> _repeated_removeIncIds_codec = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> removeIncIds_ = new RepeatedField<int>();

	public const int UpdatesFieldNumber = 4;

	private static readonly FieldCodec<RoverRogueGainEntry> _repeated_updates_codec = FieldCodec.ForMessage<RoverRogueGainEntry>(34u, RoverRogueGainEntry.Parser);

	private readonly RepeatedField<RoverRogueGainEntry> updates_ = new RepeatedField<RoverRogueGainEntry>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoverRogueGainDataType Type
	{
		get
		{
			return type_;
		}
		set
		{
			type_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<RoverRogueGainEntry> Adds => adds_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> RemoveIncIds => removeIncIds_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<RoverRogueGainEntry> Updates => updates_;

	public static RoverRogueGainDataUpdateNotify Create()
	{
		return new RoverRogueGainDataUpdateNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoverRogueGainDataUpdateNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoverRogueGainDataUpdateNotify(RoverRogueGainDataUpdateNotify other)
		: this()
	{
		type_ = other.type_;
		adds_ = other.adds_.Clone();
		removeIncIds_ = other.removeIncIds_.Clone();
		updates_ = other.updates_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoverRogueGainDataUpdateNotify Clone()
	{
		return new RoverRogueGainDataUpdateNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RoverRogueGainDataUpdateNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RoverRogueGainDataUpdateNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Type != other.Type)
		{
			return false;
		}
		if (!adds_.Equals(other.adds_))
		{
			return false;
		}
		if (!removeIncIds_.Equals(other.removeIncIds_))
		{
			return false;
		}
		if (!updates_.Equals(other.updates_))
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
		if (Type != RoverRogueGainDataType.RoverRogueGainUnknown)
		{
			num ^= Type.GetHashCode();
		}
		num ^= ((object)adds_).GetHashCode();
		num ^= ((object)removeIncIds_).GetHashCode();
		num ^= ((object)updates_).GetHashCode();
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
		removeIncIds_.WriteTo(ref output, _repeated_removeIncIds_codec);
		updates_.WriteTo(ref output, _repeated_updates_codec);
		adds_.WriteTo(ref output, _repeated_adds_codec);
		if (Type != RoverRogueGainDataType.RoverRogueGainUnknown)
		{
			output.WriteRawTag((byte)104);
			output.WriteEnum((int)Type);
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
		if (Type != RoverRogueGainDataType.RoverRogueGainUnknown)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Type);
		}
		num += adds_.CalculateSize(_repeated_adds_codec);
		num += removeIncIds_.CalculateSize(_repeated_removeIncIds_codec);
		num += updates_.CalculateSize(_repeated_updates_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RoverRogueGainDataUpdateNotify other)
	{
		if (other != null)
		{
			if (other.Type != RoverRogueGainDataType.RoverRogueGainUnknown)
			{
				Type = other.Type;
			}
			adds_.Add((IEnumerable<RoverRogueGainEntry>)other.adds_);
			removeIncIds_.Add((IEnumerable<int>)other.removeIncIds_);
			updates_.Add((IEnumerable<RoverRogueGainEntry>)other.updates_);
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
			case 18u:
				removeIncIds_.AddEntriesFrom(ref input, _repeated_removeIncIds_codec);
				break;
			case 34u:
				updates_.AddEntriesFrom(ref input, _repeated_updates_codec);
				break;
			case 50u:
				adds_.AddEntriesFrom(ref input, _repeated_adds_codec);
				break;
			case 104u:
				Type = (RoverRogueGainDataType)input.ReadEnum();
				break;
			}
		}
	}
}
