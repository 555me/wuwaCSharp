using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.TreasureBoxSlotAllInfoNotify)]
public sealed class TreasureBoxSlotAllInfoNotify : IMessage<TreasureBoxSlotAllInfoNotify>, IMessage, IEquatable<TreasureBoxSlotAllInfoNotify>, IDeepCloneable<TreasureBoxSlotAllInfoNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int AllTreasureBoxSlotInfoFieldNumber = 8;

	private static readonly FieldCodec<TreasureBoxSlotInfo> _repeated_allTreasureBoxSlotInfo_codec = FieldCodec.ForMessage<TreasureBoxSlotInfo>(66u, TreasureBoxSlotInfo.Parser);

	private readonly RepeatedField<TreasureBoxSlotInfo> allTreasureBoxSlotInfo_ = new RepeatedField<TreasureBoxSlotInfo>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<TreasureBoxSlotInfo> AllTreasureBoxSlotInfo => allTreasureBoxSlotInfo_;

	public static TreasureBoxSlotAllInfoNotify Create()
	{
		return new TreasureBoxSlotAllInfoNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TreasureBoxSlotAllInfoNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TreasureBoxSlotAllInfoNotify(TreasureBoxSlotAllInfoNotify other)
		: this()
	{
		allTreasureBoxSlotInfo_ = other.allTreasureBoxSlotInfo_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TreasureBoxSlotAllInfoNotify Clone()
	{
		return new TreasureBoxSlotAllInfoNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as TreasureBoxSlotAllInfoNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(TreasureBoxSlotAllInfoNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!allTreasureBoxSlotInfo_.Equals(other.allTreasureBoxSlotInfo_))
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
		num ^= ((object)allTreasureBoxSlotInfo_).GetHashCode();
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
		allTreasureBoxSlotInfo_.WriteTo(ref output, _repeated_allTreasureBoxSlotInfo_codec);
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
		num += allTreasureBoxSlotInfo_.CalculateSize(_repeated_allTreasureBoxSlotInfo_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(TreasureBoxSlotAllInfoNotify other)
	{
		if (other != null)
		{
			allTreasureBoxSlotInfo_.Add((IEnumerable<TreasureBoxSlotInfo>)other.allTreasureBoxSlotInfo_);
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
			if (num != 66)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
			}
			else
			{
				allTreasureBoxSlotInfo_.AddEntriesFrom(ref input, _repeated_allTreasureBoxSlotInfo_codec);
			}
		}
	}
}
