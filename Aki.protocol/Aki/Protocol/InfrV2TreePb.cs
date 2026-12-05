using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class InfrV2TreePb : IMessage<InfrV2TreePb>, IMessage, IEquatable<InfrV2TreePb>, IDeepCloneable<InfrV2TreePb>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int TreesFieldNumber = 1;

	private static readonly FieldCodec<InfrV2OneTree> _repeated_trees_codec = FieldCodec.ForMessage<InfrV2OneTree>(10u, InfrV2OneTree.Parser);

	private readonly RepeatedField<InfrV2OneTree> trees_ = new RepeatedField<InfrV2OneTree>();

	public const int ManualTraceTreeFieldNumber = 3;

	private int manualTraceTree_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<InfrV2OneTree> Trees => trees_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ManualTraceTree
	{
		get
		{
			return manualTraceTree_;
		}
		set
		{
			manualTraceTree_ = value;
		}
	}

	public static InfrV2TreePb Create()
	{
		return new InfrV2TreePb();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public InfrV2TreePb()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public InfrV2TreePb(InfrV2TreePb other)
		: this()
	{
		trees_ = other.trees_.Clone();
		manualTraceTree_ = other.manualTraceTree_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public InfrV2TreePb Clone()
	{
		return new InfrV2TreePb(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as InfrV2TreePb);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(InfrV2TreePb other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!trees_.Equals(other.trees_))
		{
			return false;
		}
		if (ManualTraceTree != other.ManualTraceTree)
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
		num ^= ((object)trees_).GetHashCode();
		if (ManualTraceTree != 0)
		{
			num ^= ManualTraceTree.GetHashCode();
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
		trees_.WriteTo(ref output, _repeated_trees_codec);
		if (ManualTraceTree != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(ManualTraceTree);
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
		num += trees_.CalculateSize(_repeated_trees_codec);
		if (ManualTraceTree != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ManualTraceTree);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(InfrV2TreePb other)
	{
		if (other != null)
		{
			trees_.Add((IEnumerable<InfrV2OneTree>)other.trees_);
			if (other.ManualTraceTree != 0)
			{
				ManualTraceTree = other.ManualTraceTree;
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
			case 10u:
				trees_.AddEntriesFrom(ref input, _repeated_trees_codec);
				break;
			case 24u:
				ManualTraceTree = input.ReadInt32();
				break;
			}
		}
	}
}
