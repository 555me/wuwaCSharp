using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.MechaSaveSuitRequest)]
public sealed class MechaSaveSuitRequest : IMessage<MechaSaveSuitRequest>, IMessage, IEquatable<MechaSaveSuitRequest>, IDeepCloneable<MechaSaveSuitRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ModelIdFieldNumber = 4;

	private int modelId_;

	public const int PartsFieldNumber = 1;

	private static readonly FieldCodec<int> _repeated_parts_codec = FieldCodec.ForInt32(10u);

	private readonly RepeatedField<int> parts_ = new RepeatedField<int>();

	public const int PartPaintsFieldNumber = 10;

	private static readonly FieldCodec<MechaPartPaintPb> _repeated_partPaints_codec = FieldCodec.ForMessage<MechaPartPaintPb>(82u, MechaPartPaintPb.Parser);

	private readonly RepeatedField<MechaPartPaintPb> partPaints_ = new RepeatedField<MechaPartPaintPb>();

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

	public static MechaSaveSuitRequest Create()
	{
		return new MechaSaveSuitRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MechaSaveSuitRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MechaSaveSuitRequest(MechaSaveSuitRequest other)
		: this()
	{
		modelId_ = other.modelId_;
		parts_ = other.parts_.Clone();
		partPaints_ = other.partPaints_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MechaSaveSuitRequest Clone()
	{
		return new MechaSaveSuitRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as MechaSaveSuitRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MechaSaveSuitRequest other)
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
		parts_.WriteTo(ref output, _repeated_parts_codec);
		if (ModelId != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(ModelId);
		}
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
	public void MergeFrom(MechaSaveSuitRequest other)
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
			case 10u:
				parts_.AddEntriesFrom(ref input, _repeated_parts_codec);
				break;
			case 32u:
				ModelId = input.ReadInt32();
				break;
			case 82u:
				partPaints_.AddEntriesFrom(ref input, _repeated_partPaints_codec);
				break;
			}
		}
	}
}
