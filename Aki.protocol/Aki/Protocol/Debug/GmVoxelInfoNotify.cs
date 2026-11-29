using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol.Debug;

[NetMessage(EMessageId.GmVoxelInfoNotify)]
public sealed class GmVoxelInfoNotify : IMessage<GmVoxelInfoNotify>, IMessage, IEquatable<GmVoxelInfoNotify>, IDeepCloneable<GmVoxelInfoNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int CellSizeFieldNumber = 10;

	private float cellSize_;

	public const int SpansFieldNumber = 1;

	private static readonly FieldCodec<VoxelSpan> _repeated_spans_codec = FieldCodec.ForMessage<VoxelSpan>(10u, VoxelSpan.Parser);

	private readonly RepeatedField<VoxelSpan> spans_ = new RepeatedField<VoxelSpan>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float CellSize
	{
		get
		{
			return cellSize_;
		}
		set
		{
			cellSize_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<VoxelSpan> Spans => spans_;

	public static GmVoxelInfoNotify Create()
	{
		return new GmVoxelInfoNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GmVoxelInfoNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GmVoxelInfoNotify(GmVoxelInfoNotify other)
		: this()
	{
		cellSize_ = other.cellSize_;
		spans_ = other.spans_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GmVoxelInfoNotify Clone()
	{
		return new GmVoxelInfoNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as GmVoxelInfoNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(GmVoxelInfoNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(CellSize, other.CellSize))
		{
			return false;
		}
		if (!spans_.Equals(other.spans_))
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
		if (CellSize != 0f)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(CellSize);
		}
		num ^= ((object)spans_).GetHashCode();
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
		spans_.WriteTo(ref output, _repeated_spans_codec);
		if (CellSize != 0f)
		{
			output.WriteRawTag((byte)85);
			output.WriteFloat(CellSize);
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
		if (CellSize != 0f)
		{
			num += 5;
		}
		num += spans_.CalculateSize(_repeated_spans_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(GmVoxelInfoNotify other)
	{
		if (other != null)
		{
			if (other.CellSize != 0f)
			{
				CellSize = other.CellSize;
			}
			spans_.Add((IEnumerable<VoxelSpan>)other.spans_);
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
				spans_.AddEntriesFrom(ref input, _repeated_spans_codec);
				break;
			case 85u:
				CellSize = input.ReadFloat();
				break;
			}
		}
	}
}
