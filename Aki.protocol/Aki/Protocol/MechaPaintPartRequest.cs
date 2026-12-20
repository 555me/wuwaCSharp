using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.MechaPaintPartRequest)]
public sealed class MechaPaintPartRequest : IMessage<MechaPaintPartRequest>, IMessage, IEquatable<MechaPaintPartRequest>, IDeepCloneable<MechaPaintPartRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ModelIdFieldNumber = 10;

	private int modelId_;

	public const int PartIdFieldNumber = 5;

	private int partId_;

	public const int PaintsFieldNumber = 1;

	private static readonly FieldCodec<MechaPartPaintPb> _repeated_paints_codec = FieldCodec.ForMessage<MechaPartPaintPb>(10u, MechaPartPaintPb.Parser);

	private readonly RepeatedField<MechaPartPaintPb> paints_ = new RepeatedField<MechaPartPaintPb>();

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
	public int PartId
	{
		get
		{
			return partId_;
		}
		set
		{
			partId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<MechaPartPaintPb> Paints => paints_;

	public static MechaPaintPartRequest Create()
	{
		return new MechaPaintPartRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MechaPaintPartRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MechaPaintPartRequest(MechaPaintPartRequest other)
		: this()
	{
		modelId_ = other.modelId_;
		partId_ = other.partId_;
		paints_ = other.paints_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MechaPaintPartRequest Clone()
	{
		return new MechaPaintPartRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as MechaPaintPartRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MechaPaintPartRequest other)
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
		if (PartId != other.PartId)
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
		if (PartId != 0)
		{
			num ^= PartId.GetHashCode();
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
		if (PartId != 0)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt32(PartId);
		}
		if (ModelId != 0)
		{
			output.WriteRawTag((byte)80);
			output.WriteInt32(ModelId);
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
		if (PartId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PartId);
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
	public void MergeFrom(MechaPaintPartRequest other)
	{
		if (other != null)
		{
			if (other.ModelId != 0)
			{
				ModelId = other.ModelId;
			}
			if (other.PartId != 0)
			{
				PartId = other.PartId;
			}
			paints_.Add((IEnumerable<MechaPartPaintPb>)other.paints_);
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
				paints_.AddEntriesFrom(ref input, _repeated_paints_codec);
				break;
			case 40u:
				PartId = input.ReadInt32();
				break;
			case 80u:
				ModelId = input.ReadInt32();
				break;
			}
		}
	}
}
