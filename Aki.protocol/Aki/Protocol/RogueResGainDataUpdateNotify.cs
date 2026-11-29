using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.RogueResGainDataUpdateNotify)]
public sealed class RogueResGainDataUpdateNotify : IMessage<RogueResGainDataUpdateNotify>, IMessage, IEquatable<RogueResGainDataUpdateNotify>, IDeepCloneable<RogueResGainDataUpdateNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int AddsFieldNumber = 6;

	private static readonly FieldCodec<RogueResGainData> _repeated_adds_codec = FieldCodec.ForMessage<RogueResGainData>(50u, RogueResGainData.Parser);

	private readonly RepeatedField<RogueResGainData> adds_ = new RepeatedField<RogueResGainData>();

	public const int UpdatesFieldNumber = 10;

	private static readonly FieldCodec<RogueResGainData> _repeated_updates_codec = FieldCodec.ForMessage<RogueResGainData>(82u, RogueResGainData.Parser);

	private readonly RepeatedField<RogueResGainData> updates_ = new RepeatedField<RogueResGainData>();

	public const int RemovesFieldNumber = 13;

	private static readonly FieldCodec<int> _repeated_removes_codec = FieldCodec.ForInt32(106u);

	private readonly RepeatedField<int> removes_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<RogueResGainData> Adds => adds_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<RogueResGainData> Updates => updates_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> Removes => removes_;

	public static RogueResGainDataUpdateNotify Create()
	{
		return new RogueResGainDataUpdateNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueResGainDataUpdateNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueResGainDataUpdateNotify(RogueResGainDataUpdateNotify other)
		: this()
	{
		adds_ = other.adds_.Clone();
		updates_ = other.updates_.Clone();
		removes_ = other.removes_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueResGainDataUpdateNotify Clone()
	{
		return new RogueResGainDataUpdateNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RogueResGainDataUpdateNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RogueResGainDataUpdateNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!adds_.Equals(other.adds_))
		{
			return false;
		}
		if (!updates_.Equals(other.updates_))
		{
			return false;
		}
		if (!removes_.Equals(other.removes_))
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
		num ^= ((object)adds_).GetHashCode();
		num ^= ((object)updates_).GetHashCode();
		num ^= ((object)removes_).GetHashCode();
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
		adds_.WriteTo(ref output, _repeated_adds_codec);
		updates_.WriteTo(ref output, _repeated_updates_codec);
		removes_.WriteTo(ref output, _repeated_removes_codec);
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
		num += adds_.CalculateSize(_repeated_adds_codec);
		num += updates_.CalculateSize(_repeated_updates_codec);
		num += removes_.CalculateSize(_repeated_removes_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RogueResGainDataUpdateNotify other)
	{
		if (other != null)
		{
			adds_.Add((IEnumerable<RogueResGainData>)other.adds_);
			updates_.Add((IEnumerable<RogueResGainData>)other.updates_);
			removes_.Add((IEnumerable<int>)other.removes_);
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
				adds_.AddEntriesFrom(ref input, _repeated_adds_codec);
				break;
			case 82u:
				updates_.AddEntriesFrom(ref input, _repeated_updates_codec);
				break;
			case 104u:
			case 106u:
				removes_.AddEntriesFrom(ref input, _repeated_removes_codec);
				break;
			}
		}
	}
}
