using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.BattleSetMonsterMoveWithSplineNotify)]
public sealed class BattleSetMonsterMoveWithSplineNotify : IMessage<BattleSetMonsterMoveWithSplineNotify>, IMessage, IEquatable<BattleSetMonsterMoveWithSplineNotify>, IDeepCloneable<BattleSetMonsterMoveWithSplineNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int WithSplineInfoFieldNumber = 11;

	private static readonly FieldCodec<BattleMonsterMoveWithSplinePb> _repeated_withSplineInfo_codec = FieldCodec.ForMessage<BattleMonsterMoveWithSplinePb>(90u, BattleMonsterMoveWithSplinePb.Parser);

	private readonly RepeatedField<BattleMonsterMoveWithSplinePb> withSplineInfo_ = new RepeatedField<BattleMonsterMoveWithSplinePb>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<BattleMonsterMoveWithSplinePb> WithSplineInfo => withSplineInfo_;

	public static BattleSetMonsterMoveWithSplineNotify Create()
	{
		return new BattleSetMonsterMoveWithSplineNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BattleSetMonsterMoveWithSplineNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BattleSetMonsterMoveWithSplineNotify(BattleSetMonsterMoveWithSplineNotify other)
		: this()
	{
		withSplineInfo_ = other.withSplineInfo_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BattleSetMonsterMoveWithSplineNotify Clone()
	{
		return new BattleSetMonsterMoveWithSplineNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as BattleSetMonsterMoveWithSplineNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(BattleSetMonsterMoveWithSplineNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!withSplineInfo_.Equals(other.withSplineInfo_))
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
		num ^= ((object)withSplineInfo_).GetHashCode();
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
		withSplineInfo_.WriteTo(ref output, _repeated_withSplineInfo_codec);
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
		num += withSplineInfo_.CalculateSize(_repeated_withSplineInfo_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(BattleSetMonsterMoveWithSplineNotify other)
	{
		if (other != null)
		{
			withSplineInfo_.Add((IEnumerable<BattleMonsterMoveWithSplinePb>)other.withSplineInfo_);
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
			if (num != 90)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
			}
			else
			{
				withSplineInfo_.AddEntriesFrom(ref input, _repeated_withSplineInfo_codec);
			}
		}
	}
}
