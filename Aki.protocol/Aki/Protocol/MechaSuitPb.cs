using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class MechaSuitPb : IMessage<MechaSuitPb>, IMessage, IEquatable<MechaSuitPb>, IDeepCloneable<MechaSuitPb>, IBufferMessage
{
	private static readonly MessageParser<MechaSuitPb> _parser = new MessageParser<MechaSuitPb>((Func<MechaSuitPb>)(() => new MechaSuitPb()));

	private UnknownFieldSet _unknownFields;

	public const int ModelIdFieldNumber = 1;

	private int modelId_;

	public const int PartsFieldNumber = 2;

	private static readonly FieldCodec<int> _repeated_parts_codec = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> parts_ = new RepeatedField<int>();

	public const int PartPaintsFieldNumber = 3;

	private static readonly FieldCodec<MechaPartPaintPb> _repeated_partPaints_codec = FieldCodec.ForMessage<MechaPartPaintPb>(26u, MechaPartPaintPb.Parser);

	private readonly RepeatedField<MechaPartPaintPb> partPaints_ = new RepeatedField<MechaPartPaintPb>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<MechaSuitPb> Parser => _parser;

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
	public RepeatedField<int> Parts => parts_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<MechaPartPaintPb> PartPaints => partPaints_;

	public static MechaSuitPb Create()
	{
		return new MechaSuitPb();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MechaSuitPb()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MechaSuitPb(MechaSuitPb other)
		: this()
	{
		modelId_ = other.modelId_;
		parts_ = other.parts_.Clone();
		partPaints_ = other.partPaints_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MechaSuitPb Clone()
	{
		return new MechaSuitPb(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as MechaSuitPb);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MechaSuitPb other)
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
		if (!parts_.Equals(other.parts_))
		{
			return false;
		}
		if (!partPaints_.Equals(other.partPaints_))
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
		num ^= ((object)parts_).GetHashCode();
		num ^= ((object)partPaints_).GetHashCode();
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
		if (ModelId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(ModelId);
		}
		parts_.WriteTo(ref output, _repeated_parts_codec);
		partPaints_.WriteTo(ref output, _repeated_partPaints_codec);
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
		num += parts_.CalculateSize(_repeated_parts_codec);
		num += partPaints_.CalculateSize(_repeated_partPaints_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(MechaSuitPb other)
	{
		if (other != null)
		{
			if (other.ModelId != 0)
			{
				ModelId = other.ModelId;
			}
			parts_.Add((IEnumerable<int>)other.parts_);
			partPaints_.Add((IEnumerable<MechaPartPaintPb>)other.partPaints_);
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
				ModelId = input.ReadInt32();
				break;
			case 16u:
			case 18u:
				parts_.AddEntriesFrom(ref input, _repeated_parts_codec);
				break;
			case 26u:
				partPaints_.AddEntriesFrom(ref input, _repeated_partPaints_codec);
				break;
			}
		}
	}
}
