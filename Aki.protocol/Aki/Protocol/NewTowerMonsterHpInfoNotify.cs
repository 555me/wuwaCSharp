using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.NewTowerMonsterHpInfoNotify)]
public sealed class NewTowerMonsterHpInfoNotify : IMessage<NewTowerMonsterHpInfoNotify>, IMessage, IEquatable<NewTowerMonsterHpInfoNotify>, IDeepCloneable<NewTowerMonsterHpInfoNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int MonsterHpInfosFieldNumber = 12;

	private static readonly FieldCodec<NewTowerMonsterHpInfo> _repeated_monsterHpInfos_codec = FieldCodec.ForMessage<NewTowerMonsterHpInfo>(98u, NewTowerMonsterHpInfo.Parser);

	private readonly RepeatedField<NewTowerMonsterHpInfo> monsterHpInfos_ = new RepeatedField<NewTowerMonsterHpInfo>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<NewTowerMonsterHpInfo> MonsterHpInfos => monsterHpInfos_;

	public static NewTowerMonsterHpInfoNotify Create()
	{
		return new NewTowerMonsterHpInfoNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NewTowerMonsterHpInfoNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NewTowerMonsterHpInfoNotify(NewTowerMonsterHpInfoNotify other)
		: this()
	{
		monsterHpInfos_ = other.monsterHpInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NewTowerMonsterHpInfoNotify Clone()
	{
		return new NewTowerMonsterHpInfoNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as NewTowerMonsterHpInfoNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(NewTowerMonsterHpInfoNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!monsterHpInfos_.Equals(other.monsterHpInfos_))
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
		num ^= ((object)monsterHpInfos_).GetHashCode();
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
		monsterHpInfos_.WriteTo(ref output, _repeated_monsterHpInfos_codec);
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
		num += monsterHpInfos_.CalculateSize(_repeated_monsterHpInfos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(NewTowerMonsterHpInfoNotify other)
	{
		if (other != null)
		{
			monsterHpInfos_.Add((IEnumerable<NewTowerMonsterHpInfo>)other.monsterHpInfos_);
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
			if (num != 98)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
			}
			else
			{
				monsterHpInfos_.AddEntriesFrom(ref input, _repeated_monsterHpInfos_codec);
			}
		}
	}
}
