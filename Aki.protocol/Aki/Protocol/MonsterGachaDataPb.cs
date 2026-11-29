using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class MonsterGachaDataPb : IMessage<MonsterGachaDataPb>, IMessage, IEquatable<MonsterGachaDataPb>, IDeepCloneable<MonsterGachaDataPb>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int MonsterCrystalInfoListFieldNumber = 1;

	private static readonly FieldCodec<CrystalMonsterInfoPb> _repeated_monsterCrystalInfoList_codec = FieldCodec.ForMessage<CrystalMonsterInfoPb>(10u, CrystalMonsterInfoPb.Parser);

	private readonly RepeatedField<CrystalMonsterInfoPb> monsterCrystalInfoList_ = new RepeatedField<CrystalMonsterInfoPb>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<CrystalMonsterInfoPb> MonsterCrystalInfoList => monsterCrystalInfoList_;

	public static MonsterGachaDataPb Create()
	{
		return new MonsterGachaDataPb();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MonsterGachaDataPb()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MonsterGachaDataPb(MonsterGachaDataPb other)
		: this()
	{
		monsterCrystalInfoList_ = other.monsterCrystalInfoList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MonsterGachaDataPb Clone()
	{
		return new MonsterGachaDataPb(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as MonsterGachaDataPb);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MonsterGachaDataPb other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!monsterCrystalInfoList_.Equals(other.monsterCrystalInfoList_))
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
		num ^= ((object)monsterCrystalInfoList_).GetHashCode();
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
		monsterCrystalInfoList_.WriteTo(ref output, _repeated_monsterCrystalInfoList_codec);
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
		num += monsterCrystalInfoList_.CalculateSize(_repeated_monsterCrystalInfoList_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(MonsterGachaDataPb other)
	{
		if (other != null)
		{
			monsterCrystalInfoList_.Add((IEnumerable<CrystalMonsterInfoPb>)other.monsterCrystalInfoList_);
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
				monsterCrystalInfoList_.AddEntriesFrom(ref input, _repeated_monsterCrystalInfoList_codec);
			}
		}
	}
}
