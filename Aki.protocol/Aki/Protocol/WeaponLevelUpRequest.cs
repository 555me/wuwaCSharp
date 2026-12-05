using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.WeaponLevelUpRequest)]
public sealed class WeaponLevelUpRequest : IMessage<WeaponLevelUpRequest>, IMessage, IEquatable<WeaponLevelUpRequest>, IDeepCloneable<WeaponLevelUpRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int IncIdFieldNumber = 8;

	private int incId_;

	public const int ConsumeListFieldNumber = 14;

	private static readonly FieldCodec<WeaponConsumeItem> _repeated_consumeList_codec = FieldCodec.ForMessage<WeaponConsumeItem>(114u, WeaponConsumeItem.Parser);

	private readonly RepeatedField<WeaponConsumeItem> consumeList_ = new RepeatedField<WeaponConsumeItem>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int IncId
	{
		get
		{
			return incId_;
		}
		set
		{
			incId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<WeaponConsumeItem> ConsumeList => consumeList_;

	public static WeaponLevelUpRequest Create()
	{
		return new WeaponLevelUpRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public WeaponLevelUpRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public WeaponLevelUpRequest(WeaponLevelUpRequest other)
		: this()
	{
		incId_ = other.incId_;
		consumeList_ = other.consumeList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public WeaponLevelUpRequest Clone()
	{
		return new WeaponLevelUpRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as WeaponLevelUpRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(WeaponLevelUpRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (IncId != other.IncId)
		{
			return false;
		}
		if (!consumeList_.Equals(other.consumeList_))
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
		if (IncId != 0)
		{
			num ^= IncId.GetHashCode();
		}
		num ^= ((object)consumeList_).GetHashCode();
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
		if (IncId != 0)
		{
			output.WriteRawTag((byte)64);
			output.WriteInt32(IncId);
		}
		consumeList_.WriteTo(ref output, _repeated_consumeList_codec);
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
		if (IncId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(IncId);
		}
		num += consumeList_.CalculateSize(_repeated_consumeList_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(WeaponLevelUpRequest other)
	{
		if (other != null)
		{
			if (other.IncId != 0)
			{
				IncId = other.IncId;
			}
			consumeList_.Add((IEnumerable<WeaponConsumeItem>)other.consumeList_);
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
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
				break;
			case 64u:
				IncId = input.ReadInt32();
				break;
			case 114u:
				consumeList_.AddEntriesFrom(ref input, _repeated_consumeList_codec);
				break;
			}
		}
	}
}
