using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.BehaviorTreeDeleteNotify)]
public sealed class BehaviorTreeDeleteNotify : IMessage<BehaviorTreeDeleteNotify>, IMessage, IEquatable<BehaviorTreeDeleteNotify>, IDeepCloneable<BehaviorTreeDeleteNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int TreeIncIdsFieldNumber = 14;

	private static readonly FieldCodec<long> _repeated_treeIncIds_codec = FieldCodec.ForInt64(114u);

	private readonly RepeatedField<long> treeIncIds_ = new RepeatedField<long>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<long> TreeIncIds => treeIncIds_;

	public static BehaviorTreeDeleteNotify Create()
	{
		return new BehaviorTreeDeleteNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BehaviorTreeDeleteNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BehaviorTreeDeleteNotify(BehaviorTreeDeleteNotify other)
		: this()
	{
		treeIncIds_ = other.treeIncIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BehaviorTreeDeleteNotify Clone()
	{
		return new BehaviorTreeDeleteNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as BehaviorTreeDeleteNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(BehaviorTreeDeleteNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!treeIncIds_.Equals(other.treeIncIds_))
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
		num ^= ((object)treeIncIds_).GetHashCode();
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
		treeIncIds_.WriteTo(ref output, _repeated_treeIncIds_codec);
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
		num += treeIncIds_.CalculateSize(_repeated_treeIncIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(BehaviorTreeDeleteNotify other)
	{
		if (other != null)
		{
			treeIncIds_.Add((IEnumerable<long>)other.treeIncIds_);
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
			if (num != 112 && num != 114)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
			}
			else
			{
				treeIncIds_.AddEntriesFrom(ref input, _repeated_treeIncIds_codec);
			}
		}
	}
}
