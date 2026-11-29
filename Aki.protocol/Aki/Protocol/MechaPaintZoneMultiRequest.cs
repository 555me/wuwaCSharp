using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.MechaPaintZoneMultiRequest)]
public sealed class MechaPaintZoneMultiRequest : IMessage<MechaPaintZoneMultiRequest>, IMessage, IEquatable<MechaPaintZoneMultiRequest>, IDeepCloneable<MechaPaintZoneMultiRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ModelIdFieldNumber = 4;

	private int modelId_;

	public const int ZoneIdFieldNumber = 5;

	private int zoneId_;

	public const int PaintsFieldNumber = 2;

	private static readonly FieldCodec<MechaZonePaintPb> _repeated_paints_codec = FieldCodec.ForMessage<MechaZonePaintPb>(18u, MechaZonePaintPb.Parser);

	private readonly RepeatedField<MechaZonePaintPb> paints_ = new RepeatedField<MechaZonePaintPb>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ModelId
	{
		get
		{
			return modelId_;
		}
		set
		{
			modelId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ZoneId
	{
		get
		{
			return zoneId_;
		}
		set
		{
			zoneId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<MechaZonePaintPb> Paints => paints_;

	public static MechaPaintZoneMultiRequest Create()
	{
		return new MechaPaintZoneMultiRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MechaPaintZoneMultiRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MechaPaintZoneMultiRequest(MechaPaintZoneMultiRequest other)
		: this()
	{
		modelId_ = other.modelId_;
		zoneId_ = other.zoneId_;
		paints_ = other.paints_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MechaPaintZoneMultiRequest Clone()
	{
		return new MechaPaintZoneMultiRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as MechaPaintZoneMultiRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MechaPaintZoneMultiRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ModelId != other.ModelId)
		{
			return false;
		}
		if (ZoneId != other.ZoneId)
		{
			return false;
		}
		if (!paints_.Equals(other.paints_))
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
		if (ModelId != 0)
		{
			num ^= ModelId.GetHashCode();
		}
		if (ZoneId != 0)
		{
			num ^= ZoneId.GetHashCode();
		}
		num ^= ((object)paints_).GetHashCode();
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
		paints_.WriteTo(ref output, _repeated_paints_codec);
		if (ModelId != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(ModelId);
		}
		if (ZoneId != 0)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt32(ZoneId);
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
		if (ModelId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ModelId);
		}
		if (ZoneId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ZoneId);
		}
		num += paints_.CalculateSize(_repeated_paints_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(MechaPaintZoneMultiRequest other)
	{
		if (other != null)
		{
			if (other.ModelId != 0)
			{
				ModelId = other.ModelId;
			}
			if (other.ZoneId != 0)
			{
				ZoneId = other.ZoneId;
			}
			paints_.Add((IEnumerable<MechaZonePaintPb>)other.paints_);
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
				paints_.AddEntriesFrom(ref input, _repeated_paints_codec);
				break;
			case 32u:
				ModelId = input.ReadInt32();
				break;
			case 40u:
				ZoneId = input.ReadInt32();
				break;
			}
		}
	}
}
