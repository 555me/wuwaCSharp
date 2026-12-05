using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.SurvivorsOpDataUpdateNotify)]
public sealed class SurvivorsOpDataUpdateNotify : IMessage<SurvivorsOpDataUpdateNotify>, IMessage, IEquatable<SurvivorsOpDataUpdateNotify>, IDeepCloneable<SurvivorsOpDataUpdateNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int AddsFieldNumber = 10;

	private static readonly FieldCodec<SurvivorsOpData> _repeated_adds_codec = FieldCodec.ForMessage<SurvivorsOpData>(82u, SurvivorsOpData.Parser);

	private readonly RepeatedField<SurvivorsOpData> adds_ = new RepeatedField<SurvivorsOpData>();

	public const int UpdatesFieldNumber = 6;

	private static readonly FieldCodec<SurvivorsOpData> _repeated_updates_codec = FieldCodec.ForMessage<SurvivorsOpData>(50u, SurvivorsOpData.Parser);

	private readonly RepeatedField<SurvivorsOpData> updates_ = new RepeatedField<SurvivorsOpData>();

	public const int RemovesFieldNumber = 11;

	private static readonly FieldCodec<int> _repeated_removes_codec = FieldCodec.ForInt32(90u);

	private readonly RepeatedField<int> removes_ = new RepeatedField<int>();

	public const int ForceIncIdFieldNumber = 1;

	private int forceIncId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<SurvivorsOpData> Adds => adds_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<SurvivorsOpData> Updates => updates_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> Removes => removes_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ForceIncId
	{
		get
		{
			return forceIncId_;
		}
		set
		{
			forceIncId_ = value;
		}
	}

	public static SurvivorsOpDataUpdateNotify Create()
	{
		return new SurvivorsOpDataUpdateNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SurvivorsOpDataUpdateNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SurvivorsOpDataUpdateNotify(SurvivorsOpDataUpdateNotify other)
		: this()
	{
		adds_ = other.adds_.Clone();
		updates_ = other.updates_.Clone();
		removes_ = other.removes_.Clone();
		forceIncId_ = other.forceIncId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SurvivorsOpDataUpdateNotify Clone()
	{
		return new SurvivorsOpDataUpdateNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as SurvivorsOpDataUpdateNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(SurvivorsOpDataUpdateNotify other)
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
		if (ForceIncId != other.ForceIncId)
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
		if (ForceIncId != 0)
		{
			num ^= ForceIncId.GetHashCode();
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
		if (ForceIncId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(ForceIncId);
		}
		updates_.WriteTo(ref output, _repeated_updates_codec);
		adds_.WriteTo(ref output, _repeated_adds_codec);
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
		if (ForceIncId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ForceIncId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(SurvivorsOpDataUpdateNotify other)
	{
		if (other != null)
		{
			adds_.Add((IEnumerable<SurvivorsOpData>)other.adds_);
			updates_.Add((IEnumerable<SurvivorsOpData>)other.updates_);
			removes_.Add((IEnumerable<int>)other.removes_);
			if (other.ForceIncId != 0)
			{
				ForceIncId = other.ForceIncId;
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
			case 8u:
				ForceIncId = input.ReadInt32();
				break;
			case 50u:
				updates_.AddEntriesFrom(ref input, _repeated_updates_codec);
				break;
			case 82u:
				adds_.AddEntriesFrom(ref input, _repeated_adds_codec);
				break;
			case 88u:
			case 90u:
				removes_.AddEntriesFrom(ref input, _repeated_removes_codec);
				break;
			}
		}
	}
}
