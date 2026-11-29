using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class FRUnitEatingActionGroup : IMessage<FRUnitEatingActionGroup>, IMessage, IEquatable<FRUnitEatingActionGroup>, IDeepCloneable<FRUnitEatingActionGroup>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ActionsFieldNumber = 1;

	private static readonly FieldCodec<FRUnitEatingAction> _repeated_actions_codec = FieldCodec.ForMessage<FRUnitEatingAction>(10u, FRUnitEatingAction.Parser);

	private readonly RepeatedField<FRUnitEatingAction> actions_ = new RepeatedField<FRUnitEatingAction>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<FRUnitEatingAction> Actions => actions_;

	public static FRUnitEatingActionGroup Create()
	{
		return new FRUnitEatingActionGroup();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FRUnitEatingActionGroup()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FRUnitEatingActionGroup(FRUnitEatingActionGroup other)
		: this()
	{
		actions_ = other.actions_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FRUnitEatingActionGroup Clone()
	{
		return new FRUnitEatingActionGroup(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as FRUnitEatingActionGroup);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(FRUnitEatingActionGroup other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!actions_.Equals(other.actions_))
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
		num ^= ((object)actions_).GetHashCode();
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
		actions_.WriteTo(ref output, _repeated_actions_codec);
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
		num += actions_.CalculateSize(_repeated_actions_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(FRUnitEatingActionGroup other)
	{
		if (other != null)
		{
			actions_.Add((IEnumerable<FRUnitEatingAction>)other.actions_);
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
				actions_.AddEntriesFrom(ref input, _repeated_actions_codec);
			}
		}
	}
}
