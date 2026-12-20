using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.RogueResInstOptionsUpdateNotify)]
public sealed class RogueResInstOptionsUpdateNotify : IMessage<RogueResInstOptionsUpdateNotify>, IMessage, IEquatable<RogueResInstOptionsUpdateNotify>, IDeepCloneable<RogueResInstOptionsUpdateNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int AddsFieldNumber = 12;

	private static readonly Codec<int, RogueResOption> _map_adds_codec = new Codec<int, RogueResOption>(FieldCodec.ForInt32(8u, 0), FieldCodec.ForMessage<RogueResOption>(18u, RogueResOption.Parser), 98u);

	private readonly MapField<int, RogueResOption> adds_ = new MapField<int, RogueResOption>();

	public const int UpdatesFieldNumber = 2;

	private static readonly Codec<int, RogueResOption> _map_updates_codec = new Codec<int, RogueResOption>(FieldCodec.ForInt32(8u, 0), FieldCodec.ForMessage<RogueResOption>(18u, RogueResOption.Parser), 18u);

	private readonly MapField<int, RogueResOption> updates_ = new MapField<int, RogueResOption>();

	public const int RemovesFieldNumber = 6;

	private static readonly FieldCodec<int> _repeated_removes_codec = FieldCodec.ForInt32(50u);

	private readonly RepeatedField<int> removes_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<int, RogueResOption> Adds => adds_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<int, RogueResOption> Updates => updates_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> Removes => removes_;

	public static RogueResInstOptionsUpdateNotify Create()
	{
		return new RogueResInstOptionsUpdateNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueResInstOptionsUpdateNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueResInstOptionsUpdateNotify(RogueResInstOptionsUpdateNotify other)
		: this()
	{
		adds_ = other.adds_.Clone();
		updates_ = other.updates_.Clone();
		removes_ = other.removes_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueResInstOptionsUpdateNotify Clone()
	{
		return new RogueResInstOptionsUpdateNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RogueResInstOptionsUpdateNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RogueResInstOptionsUpdateNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!Adds.Equals(other.Adds))
		{
			return false;
		}
		if (!Updates.Equals(other.Updates))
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
		num ^= ((object)Adds).GetHashCode();
		num ^= ((object)Updates).GetHashCode();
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
		updates_.WriteTo(ref output, _map_updates_codec);
		removes_.WriteTo(ref output, _repeated_removes_codec);
		adds_.WriteTo(ref output, _map_adds_codec);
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
		num += adds_.CalculateSize(_map_adds_codec);
		num += updates_.CalculateSize(_map_updates_codec);
		num += removes_.CalculateSize(_repeated_removes_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RogueResInstOptionsUpdateNotify other)
	{
		if (other != null)
		{
			adds_.MergeFrom((IDictionary<int, RogueResOption>)other.adds_);
			updates_.MergeFrom((IDictionary<int, RogueResOption>)other.updates_);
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
			case 18u:
				updates_.AddEntriesFrom(ref input, _map_updates_codec);
				break;
			case 48u:
			case 50u:
				removes_.AddEntriesFrom(ref input, _repeated_removes_codec);
				break;
			case 98u:
				adds_.AddEntriesFrom(ref input, _map_adds_codec);
				break;
			}
		}
	}
}
