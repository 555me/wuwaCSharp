using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class MoveOp : IMessage<MoveOp>, IMessage, IEquatable<MoveOp>, IDeepCloneable<MoveOp>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int PathsFieldNumber = 1;

	private static readonly FieldCodec<int> _repeated_paths_codec = FieldCodec.ForInt32(10u);

	private readonly RepeatedField<int> paths_ = new RepeatedField<int>();

	public const int GridVisionsFieldNumber = 2;

	private static readonly FieldCodec<GridVision> _repeated_gridVisions_codec = FieldCodec.ForMessage<GridVision>(18u, GridVision.Parser);

	private readonly RepeatedField<GridVision> gridVisions_ = new RepeatedField<GridVision>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> Paths => paths_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<GridVision> GridVisions => gridVisions_;

	public static MoveOp Create()
	{
		return new MoveOp();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MoveOp()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MoveOp(MoveOp other)
		: this()
	{
		paths_ = other.paths_.Clone();
		gridVisions_ = other.gridVisions_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MoveOp Clone()
	{
		return new MoveOp(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as MoveOp);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MoveOp other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!paths_.Equals(other.paths_))
		{
			return false;
		}
		if (!gridVisions_.Equals(other.gridVisions_))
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
		num ^= ((object)paths_).GetHashCode();
		num ^= ((object)gridVisions_).GetHashCode();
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
		paths_.WriteTo(ref output, _repeated_paths_codec);
		gridVisions_.WriteTo(ref output, _repeated_gridVisions_codec);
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
		num += paths_.CalculateSize(_repeated_paths_codec);
		num += gridVisions_.CalculateSize(_repeated_gridVisions_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(MoveOp other)
	{
		if (other != null)
		{
			paths_.Add((IEnumerable<int>)other.paths_);
			gridVisions_.Add((IEnumerable<GridVision>)other.gridVisions_);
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
				paths_.AddEntriesFrom(ref input, _repeated_paths_codec);
				break;
			case 18u:
				gridVisions_.AddEntriesFrom(ref input, _repeated_gridVisions_codec);
				break;
			}
		}
	}
}
