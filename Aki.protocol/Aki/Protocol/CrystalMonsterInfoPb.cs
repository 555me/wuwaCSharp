using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class CrystalMonsterInfoPb : IMessage<CrystalMonsterInfoPb>, IMessage, IEquatable<CrystalMonsterInfoPb>, IDeepCloneable<CrystalMonsterInfoPb>, IBufferMessage
{
	private static readonly MessageParser<CrystalMonsterInfoPb> _parser = new MessageParser<CrystalMonsterInfoPb>((Func<CrystalMonsterInfoPb>)(() => new CrystalMonsterInfoPb()));

	private UnknownFieldSet _unknownFields;

	public const int SlotInfoListFieldNumber = 1;

	private static readonly FieldCodec<CrystalMonsterSlotInfo> _repeated_slotInfoList_codec = FieldCodec.ForMessage<CrystalMonsterSlotInfo>(10u, CrystalMonsterSlotInfo.Parser);

	private readonly RepeatedField<CrystalMonsterSlotInfo> slotInfoList_ = new RepeatedField<CrystalMonsterSlotInfo>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<CrystalMonsterInfoPb> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<CrystalMonsterSlotInfo> SlotInfoList => slotInfoList_;

	public static CrystalMonsterInfoPb Create()
	{
		return new CrystalMonsterInfoPb();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CrystalMonsterInfoPb()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CrystalMonsterInfoPb(CrystalMonsterInfoPb other)
		: this()
	{
		slotInfoList_ = other.slotInfoList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CrystalMonsterInfoPb Clone()
	{
		return new CrystalMonsterInfoPb(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as CrystalMonsterInfoPb);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(CrystalMonsterInfoPb other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!slotInfoList_.Equals(other.slotInfoList_))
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
		num ^= ((object)slotInfoList_).GetHashCode();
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
		slotInfoList_.WriteTo(ref output, _repeated_slotInfoList_codec);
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
		num += slotInfoList_.CalculateSize(_repeated_slotInfoList_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CrystalMonsterInfoPb other)
	{
		if (other != null)
		{
			slotInfoList_.Add((IEnumerable<CrystalMonsterSlotInfo>)other.slotInfoList_);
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
				slotInfoList_.AddEntriesFrom(ref input, _repeated_slotInfoList_codec);
			}
		}
	}
}
