using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class FsmCustomBlackboardDatas : IMessage<FsmCustomBlackboardDatas>, IMessage, IEquatable<FsmCustomBlackboardDatas>, IDeepCloneable<FsmCustomBlackboardDatas>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int BlackboardIntValuesFieldNumber = 1;

	private static readonly FieldCodec<DFsmBlackboardCustom> _repeated_blackboardIntValues_codec = FieldCodec.ForMessage<DFsmBlackboardCustom>(10u, DFsmBlackboardCustom.Parser);

	private readonly RepeatedField<DFsmBlackboardCustom> blackboardIntValues_ = new RepeatedField<DFsmBlackboardCustom>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<DFsmBlackboardCustom> BlackboardIntValues => blackboardIntValues_;

	public static FsmCustomBlackboardDatas Create()
	{
		return new FsmCustomBlackboardDatas();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FsmCustomBlackboardDatas()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FsmCustomBlackboardDatas(FsmCustomBlackboardDatas other)
		: this()
	{
		blackboardIntValues_ = other.blackboardIntValues_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FsmCustomBlackboardDatas Clone()
	{
		return new FsmCustomBlackboardDatas(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as FsmCustomBlackboardDatas);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(FsmCustomBlackboardDatas other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!blackboardIntValues_.Equals(other.blackboardIntValues_))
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
		num ^= ((object)blackboardIntValues_).GetHashCode();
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
		blackboardIntValues_.WriteTo(ref output, _repeated_blackboardIntValues_codec);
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
		num += blackboardIntValues_.CalculateSize(_repeated_blackboardIntValues_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(FsmCustomBlackboardDatas other)
	{
		if (other != null)
		{
			blackboardIntValues_.Add((IEnumerable<DFsmBlackboardCustom>)other.blackboardIntValues_);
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
			if (num != 10)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
			}
			else
			{
				blackboardIntValues_.AddEntriesFrom(ref input, _repeated_blackboardIntValues_codec);
			}
		}
	}
}
