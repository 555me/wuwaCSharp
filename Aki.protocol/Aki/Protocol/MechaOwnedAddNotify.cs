using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.MechaOwnedAddNotify)]
public sealed class MechaOwnedAddNotify : IMessage<MechaOwnedAddNotify>, IMessage, IEquatable<MechaOwnedAddNotify>, IDeepCloneable<MechaOwnedAddNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ModelAddedFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_modelAdded_codec = FieldCodec.ForInt32(26u);

	private readonly RepeatedField<int> modelAdded_ = new RepeatedField<int>();

	public const int PartAddedFieldNumber = 14;

	private static readonly FieldCodec<int> _repeated_partAdded_codec = FieldCodec.ForInt32(114u);

	private readonly RepeatedField<int> partAdded_ = new RepeatedField<int>();

	public const int DyeColorAddedFieldNumber = 2;

	private static readonly FieldCodec<int> _repeated_dyeColorAdded_codec = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> dyeColorAdded_ = new RepeatedField<int>();

	public const int ChromaAddedFieldNumber = 1;

	private static readonly FieldCodec<int> _repeated_chromaAdded_codec = FieldCodec.ForInt32(10u);

	private readonly RepeatedField<int> chromaAdded_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> ModelAdded => modelAdded_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> PartAdded => partAdded_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> DyeColorAdded => dyeColorAdded_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> ChromaAdded => chromaAdded_;

	public static MechaOwnedAddNotify Create()
	{
		return new MechaOwnedAddNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MechaOwnedAddNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MechaOwnedAddNotify(MechaOwnedAddNotify other)
		: this()
	{
		modelAdded_ = other.modelAdded_.Clone();
		partAdded_ = other.partAdded_.Clone();
		dyeColorAdded_ = other.dyeColorAdded_.Clone();
		chromaAdded_ = other.chromaAdded_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MechaOwnedAddNotify Clone()
	{
		return new MechaOwnedAddNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as MechaOwnedAddNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MechaOwnedAddNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!modelAdded_.Equals(other.modelAdded_))
		{
			return false;
		}
		if (!partAdded_.Equals(other.partAdded_))
		{
			return false;
		}
		if (!dyeColorAdded_.Equals(other.dyeColorAdded_))
		{
			return false;
		}
		if (!chromaAdded_.Equals(other.chromaAdded_))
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
		num ^= ((object)modelAdded_).GetHashCode();
		num ^= ((object)partAdded_).GetHashCode();
		num ^= ((object)dyeColorAdded_).GetHashCode();
		num ^= ((object)chromaAdded_).GetHashCode();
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
		chromaAdded_.WriteTo(ref output, _repeated_chromaAdded_codec);
		dyeColorAdded_.WriteTo(ref output, _repeated_dyeColorAdded_codec);
		modelAdded_.WriteTo(ref output, _repeated_modelAdded_codec);
		partAdded_.WriteTo(ref output, _repeated_partAdded_codec);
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
		num += modelAdded_.CalculateSize(_repeated_modelAdded_codec);
		num += partAdded_.CalculateSize(_repeated_partAdded_codec);
		num += dyeColorAdded_.CalculateSize(_repeated_dyeColorAdded_codec);
		num += chromaAdded_.CalculateSize(_repeated_chromaAdded_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(MechaOwnedAddNotify other)
	{
		if (other != null)
		{
			modelAdded_.Add((IEnumerable<int>)other.modelAdded_);
			partAdded_.Add((IEnumerable<int>)other.partAdded_);
			dyeColorAdded_.Add((IEnumerable<int>)other.dyeColorAdded_);
			chromaAdded_.Add((IEnumerable<int>)other.chromaAdded_);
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
				chromaAdded_.AddEntriesFrom(ref input, _repeated_chromaAdded_codec);
				break;
			case 16u:
			case 18u:
				dyeColorAdded_.AddEntriesFrom(ref input, _repeated_dyeColorAdded_codec);
				break;
			case 24u:
			case 26u:
				modelAdded_.AddEntriesFrom(ref input, _repeated_modelAdded_codec);
				break;
			case 112u:
			case 114u:
				partAdded_.AddEntriesFrom(ref input, _repeated_partAdded_codec);
				break;
			}
		}
	}
}
