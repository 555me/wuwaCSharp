using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class MechaOwnedPb : IMessage<MechaOwnedPb>, IMessage, IEquatable<MechaOwnedPb>, IDeepCloneable<MechaOwnedPb>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ModelOwnedFieldNumber = 1;

	private static readonly FieldCodec<int> _repeated_modelOwned_codec = FieldCodec.ForInt32(10u);

	private readonly RepeatedField<int> modelOwned_ = new RepeatedField<int>();

	public const int PartOwnedFieldNumber = 2;

	private static readonly FieldCodec<int> _repeated_partOwned_codec = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> partOwned_ = new RepeatedField<int>();

	public const int DyeColorOwnedFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_dyeColorOwned_codec = FieldCodec.ForInt32(26u);

	private readonly RepeatedField<int> dyeColorOwned_ = new RepeatedField<int>();

	public const int ChromaOwnedFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_chromaOwned_codec = FieldCodec.ForInt32(34u);

	private readonly RepeatedField<int> chromaOwned_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> ModelOwned => modelOwned_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> PartOwned => partOwned_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> DyeColorOwned => dyeColorOwned_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> ChromaOwned => chromaOwned_;

	public static MechaOwnedPb Create()
	{
		return new MechaOwnedPb();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MechaOwnedPb()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MechaOwnedPb(MechaOwnedPb other)
		: this()
	{
		modelOwned_ = other.modelOwned_.Clone();
		partOwned_ = other.partOwned_.Clone();
		dyeColorOwned_ = other.dyeColorOwned_.Clone();
		chromaOwned_ = other.chromaOwned_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MechaOwnedPb Clone()
	{
		return new MechaOwnedPb(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as MechaOwnedPb);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MechaOwnedPb other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!modelOwned_.Equals(other.modelOwned_))
		{
			return false;
		}
		if (!partOwned_.Equals(other.partOwned_))
		{
			return false;
		}
		if (!dyeColorOwned_.Equals(other.dyeColorOwned_))
		{
			return false;
		}
		if (!chromaOwned_.Equals(other.chromaOwned_))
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
		num ^= ((object)modelOwned_).GetHashCode();
		num ^= ((object)partOwned_).GetHashCode();
		num ^= ((object)dyeColorOwned_).GetHashCode();
		num ^= ((object)chromaOwned_).GetHashCode();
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
		modelOwned_.WriteTo(ref output, _repeated_modelOwned_codec);
		partOwned_.WriteTo(ref output, _repeated_partOwned_codec);
		dyeColorOwned_.WriteTo(ref output, _repeated_dyeColorOwned_codec);
		chromaOwned_.WriteTo(ref output, _repeated_chromaOwned_codec);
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
		num += modelOwned_.CalculateSize(_repeated_modelOwned_codec);
		num += partOwned_.CalculateSize(_repeated_partOwned_codec);
		num += dyeColorOwned_.CalculateSize(_repeated_dyeColorOwned_codec);
		num += chromaOwned_.CalculateSize(_repeated_chromaOwned_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(MechaOwnedPb other)
	{
		if (other != null)
		{
			modelOwned_.Add((IEnumerable<int>)other.modelOwned_);
			partOwned_.Add((IEnumerable<int>)other.partOwned_);
			dyeColorOwned_.Add((IEnumerable<int>)other.dyeColorOwned_);
			chromaOwned_.Add((IEnumerable<int>)other.chromaOwned_);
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
				modelOwned_.AddEntriesFrom(ref input, _repeated_modelOwned_codec);
				break;
			case 16u:
			case 18u:
				partOwned_.AddEntriesFrom(ref input, _repeated_partOwned_codec);
				break;
			case 24u:
			case 26u:
				dyeColorOwned_.AddEntriesFrom(ref input, _repeated_dyeColorOwned_codec);
				break;
			case 32u:
			case 34u:
				chromaOwned_.AddEntriesFrom(ref input, _repeated_chromaOwned_codec);
				break;
			}
		}
	}
}
