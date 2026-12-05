using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class AttributeComponentPb : IMessage<AttributeComponentPb>, IMessage, IEquatable<AttributeComponentPb>, IDeepCloneable<AttributeComponentPb>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int HardnessModeIdFieldNumber = 2;

	private int hardnessModeId_;

	public const int RageModeIdFieldNumber = 3;

	private int rageModeId_;

	public const int WhiteGreenPropsFieldNumber = 4;

	private static readonly FieldCodec<WhiteGreenPropData> _repeated_whiteGreenProps_codec = FieldCodec.ForMessage<WhiteGreenPropData>(34u, WhiteGreenPropData.Parser);

	private readonly RepeatedField<WhiteGreenPropData> whiteGreenProps_ = new RepeatedField<WhiteGreenPropData>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int HardnessModeId
	{
		get
		{
			return hardnessModeId_;
		}
		set
		{
			hardnessModeId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int RageModeId
	{
		get
		{
			return rageModeId_;
		}
		set
		{
			rageModeId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<WhiteGreenPropData> WhiteGreenProps => whiteGreenProps_;

	public static AttributeComponentPb Create()
	{
		return new AttributeComponentPb();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AttributeComponentPb()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AttributeComponentPb(AttributeComponentPb other)
		: this()
	{
		hardnessModeId_ = other.hardnessModeId_;
		rageModeId_ = other.rageModeId_;
		whiteGreenProps_ = other.whiteGreenProps_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AttributeComponentPb Clone()
	{
		return new AttributeComponentPb(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as AttributeComponentPb);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(AttributeComponentPb other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (HardnessModeId != other.HardnessModeId)
		{
			return false;
		}
		if (RageModeId != other.RageModeId)
		{
			return false;
		}
		if (!whiteGreenProps_.Equals(other.whiteGreenProps_))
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
		if (HardnessModeId != 0)
		{
			num ^= HardnessModeId.GetHashCode();
		}
		if (RageModeId != 0)
		{
			num ^= RageModeId.GetHashCode();
		}
		num ^= ((object)whiteGreenProps_).GetHashCode();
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
		if (HardnessModeId != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(HardnessModeId);
		}
		if (RageModeId != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(RageModeId);
		}
		whiteGreenProps_.WriteTo(ref output, _repeated_whiteGreenProps_codec);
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
		if (HardnessModeId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(HardnessModeId);
		}
		if (RageModeId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RageModeId);
		}
		num += whiteGreenProps_.CalculateSize(_repeated_whiteGreenProps_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(AttributeComponentPb other)
	{
		if (other != null)
		{
			if (other.HardnessModeId != 0)
			{
				HardnessModeId = other.HardnessModeId;
			}
			if (other.RageModeId != 0)
			{
				RageModeId = other.RageModeId;
			}
			whiteGreenProps_.Add((IEnumerable<WhiteGreenPropData>)other.whiteGreenProps_);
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
				HardnessModeId = input.ReadInt32();
				break;
			case 24u:
				RageModeId = input.ReadInt32();
				break;
			case 34u:
				whiteGreenProps_.AddEntriesFrom(ref input, _repeated_whiteGreenProps_codec);
				break;
			}
		}
	}
}
