using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.BattleStopMonsterMoveWithSplineNotify)]
public sealed class BattleStopMonsterMoveWithSplineNotify : IMessage<BattleStopMonsterMoveWithSplineNotify>, IMessage, IEquatable<BattleStopMonsterMoveWithSplineNotify>, IDeepCloneable<BattleStopMonsterMoveWithSplineNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int TargetMonsterEntityIdFieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_targetMonsterEntityId_codec = FieldCodec.ForInt32(42u);

	private readonly RepeatedField<int> targetMonsterEntityId_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> TargetMonsterEntityId => targetMonsterEntityId_;

	public static BattleStopMonsterMoveWithSplineNotify Create()
	{
		return new BattleStopMonsterMoveWithSplineNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BattleStopMonsterMoveWithSplineNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BattleStopMonsterMoveWithSplineNotify(BattleStopMonsterMoveWithSplineNotify other)
		: this()
	{
		targetMonsterEntityId_ = other.targetMonsterEntityId_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BattleStopMonsterMoveWithSplineNotify Clone()
	{
		return new BattleStopMonsterMoveWithSplineNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as BattleStopMonsterMoveWithSplineNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(BattleStopMonsterMoveWithSplineNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!targetMonsterEntityId_.Equals(other.targetMonsterEntityId_))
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
		num ^= ((object)targetMonsterEntityId_).GetHashCode();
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
		targetMonsterEntityId_.WriteTo(ref output, _repeated_targetMonsterEntityId_codec);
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
		num += targetMonsterEntityId_.CalculateSize(_repeated_targetMonsterEntityId_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(BattleStopMonsterMoveWithSplineNotify other)
	{
		if (other != null)
		{
			targetMonsterEntityId_.Add((IEnumerable<int>)other.targetMonsterEntityId_);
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
			if (num != 40 && num != 42)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
			}
			else
			{
				targetMonsterEntityId_.AddEntriesFrom(ref input, _repeated_targetMonsterEntityId_codec);
			}
		}
	}
}
