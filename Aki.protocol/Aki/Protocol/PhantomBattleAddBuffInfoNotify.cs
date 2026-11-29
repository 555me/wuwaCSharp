using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.PhantomBattleAddBuffInfoNotify)]
public sealed class PhantomBattleAddBuffInfoNotify : IMessage<PhantomBattleAddBuffInfoNotify>, IMessage, IEquatable<PhantomBattleAddBuffInfoNotify>, IDeepCloneable<PhantomBattleAddBuffInfoNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int AddBuffsFieldNumber = 14;

	private static readonly Codec<int, PhantomBattleAddBuffEffectCtx> _map_addBuffs_codec = new Codec<int, PhantomBattleAddBuffEffectCtx>(FieldCodec.ForInt32(8u, 0), FieldCodec.ForMessage<PhantomBattleAddBuffEffectCtx>(18u, PhantomBattleAddBuffEffectCtx.Parser), 114u);

	private readonly MapField<int, PhantomBattleAddBuffEffectCtx> addBuffs_ = new MapField<int, PhantomBattleAddBuffEffectCtx>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<int, PhantomBattleAddBuffEffectCtx> AddBuffs => addBuffs_;

	public static PhantomBattleAddBuffInfoNotify Create()
	{
		return new PhantomBattleAddBuffInfoNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleAddBuffInfoNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleAddBuffInfoNotify(PhantomBattleAddBuffInfoNotify other)
		: this()
	{
		addBuffs_ = other.addBuffs_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleAddBuffInfoNotify Clone()
	{
		return new PhantomBattleAddBuffInfoNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PhantomBattleAddBuffInfoNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PhantomBattleAddBuffInfoNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!AddBuffs.Equals(other.AddBuffs))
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
		num ^= ((object)AddBuffs).GetHashCode();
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
		addBuffs_.WriteTo(ref output, _map_addBuffs_codec);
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
		num += addBuffs_.CalculateSize(_map_addBuffs_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PhantomBattleAddBuffInfoNotify other)
	{
		if (other != null)
		{
			addBuffs_.MergeFrom((IDictionary<int, PhantomBattleAddBuffEffectCtx>)other.addBuffs_);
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
			if (num != 114)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
			}
			else
			{
				addBuffs_.AddEntriesFrom(ref input, _map_addBuffs_codec);
			}
		}
	}
}
