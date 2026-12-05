using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class PhantomBattleAddBuffEffectCtx : IMessage<PhantomBattleAddBuffEffectCtx>, IMessage, IEquatable<PhantomBattleAddBuffEffectCtx>, IDeepCloneable<PhantomBattleAddBuffEffectCtx>, IBufferMessage
{
	private static readonly MessageParser<PhantomBattleAddBuffEffectCtx> _parser = new MessageParser<PhantomBattleAddBuffEffectCtx>((Func<PhantomBattleAddBuffEffectCtx>)(() => new PhantomBattleAddBuffEffectCtx()));

	private UnknownFieldSet _unknownFields;

	public const int PhantomBattleBuffIdFieldNumber = 1;

	private static readonly FieldCodec<int> _repeated_phantomBattleBuffId_codec = FieldCodec.ForInt32(10u);

	private readonly RepeatedField<int> phantomBattleBuffId_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<PhantomBattleAddBuffEffectCtx> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> PhantomBattleBuffId => phantomBattleBuffId_;

	public static PhantomBattleAddBuffEffectCtx Create()
	{
		return new PhantomBattleAddBuffEffectCtx();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleAddBuffEffectCtx()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleAddBuffEffectCtx(PhantomBattleAddBuffEffectCtx other)
		: this()
	{
		phantomBattleBuffId_ = other.phantomBattleBuffId_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleAddBuffEffectCtx Clone()
	{
		return new PhantomBattleAddBuffEffectCtx(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PhantomBattleAddBuffEffectCtx);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PhantomBattleAddBuffEffectCtx other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!phantomBattleBuffId_.Equals(other.phantomBattleBuffId_))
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
		num ^= ((object)phantomBattleBuffId_).GetHashCode();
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
		phantomBattleBuffId_.WriteTo(ref output, _repeated_phantomBattleBuffId_codec);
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
		num += phantomBattleBuffId_.CalculateSize(_repeated_phantomBattleBuffId_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PhantomBattleAddBuffEffectCtx other)
	{
		if (other != null)
		{
			phantomBattleBuffId_.Add((IEnumerable<int>)other.phantomBattleBuffId_);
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
			if (num != 8 && num != 10)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
			}
			else
			{
				phantomBattleBuffId_.AddEntriesFrom(ref input, _repeated_phantomBattleBuffId_codec);
			}
		}
	}
}
