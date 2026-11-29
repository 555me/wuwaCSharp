using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.SurvivorsGainDataUpdateNotify)]
public sealed class SurvivorsGainDataUpdateNotify : IMessage<SurvivorsGainDataUpdateNotify>, IMessage, IEquatable<SurvivorsGainDataUpdateNotify>, IDeepCloneable<SurvivorsGainDataUpdateNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int AddsFieldNumber = 1;

	private static readonly FieldCodec<SurvivorsGainData> _repeated_adds_codec = FieldCodec.ForMessage<SurvivorsGainData>(10u, SurvivorsGainData.Parser);

	private readonly RepeatedField<SurvivorsGainData> adds_ = new RepeatedField<SurvivorsGainData>();

	public const int UpdatesFieldNumber = 10;

	private static readonly FieldCodec<SurvivorsGainData> _repeated_updates_codec = FieldCodec.ForMessage<SurvivorsGainData>(82u, SurvivorsGainData.Parser);

	private readonly RepeatedField<SurvivorsGainData> updates_ = new RepeatedField<SurvivorsGainData>();

	public const int RemovesFieldNumber = 14;

	private static readonly FieldCodec<int> _repeated_removes_codec = FieldCodec.ForInt32(114u);

	private readonly RepeatedField<int> removes_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<SurvivorsGainData> Adds => adds_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<SurvivorsGainData> Updates => updates_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> Removes => removes_;

	public static SurvivorsGainDataUpdateNotify Create()
	{
		return new SurvivorsGainDataUpdateNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SurvivorsGainDataUpdateNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SurvivorsGainDataUpdateNotify(SurvivorsGainDataUpdateNotify other)
		: this()
	{
		adds_ = other.adds_.Clone();
		updates_ = other.updates_.Clone();
		removes_ = other.removes_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SurvivorsGainDataUpdateNotify Clone()
	{
		return new SurvivorsGainDataUpdateNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as SurvivorsGainDataUpdateNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(SurvivorsGainDataUpdateNotify other)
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
	public void MergeFrom(SurvivorsGainDataUpdateNotify other)
	{
		if (other != null)
		{
			adds_.Add((IEnumerable<SurvivorsGainData>)other.adds_);
			updates_.Add((IEnumerable<SurvivorsGainData>)other.updates_);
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
			case 10u:
				adds_.AddEntriesFrom(ref input, _repeated_adds_codec);
				break;
			case 82u:
				updates_.AddEntriesFrom(ref input, _repeated_updates_codec);
				break;
			case 112u:
			case 114u:
				removes_.AddEntriesFrom(ref input, _repeated_removes_codec);
				break;
			}
		}
	}
}
