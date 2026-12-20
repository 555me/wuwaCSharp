using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.KurotatoRefineWeaponNotify)]
public sealed class KurotatoRefineWeaponNotify : IMessage<KurotatoRefineWeaponNotify>, IMessage, IEquatable<KurotatoRefineWeaponNotify>, IDeepCloneable<KurotatoRefineWeaponNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int RefinedWeaponIncIdsFieldNumber = 8;

	private static readonly FieldCodec<int> _repeated_refinedWeaponIncIds_codec = FieldCodec.ForInt32(66u);

	private readonly RepeatedField<int> refinedWeaponIncIds_ = new RepeatedField<int>();

	public const int NewWeaponIncIdFieldNumber = 10;

	private int newWeaponIncId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> RefinedWeaponIncIds => refinedWeaponIncIds_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int NewWeaponIncId
	{
		get
		{
			return newWeaponIncId_;
		}
		set
		{
			newWeaponIncId_ = value;
		}
	}

	public static KurotatoRefineWeaponNotify Create()
	{
		return new KurotatoRefineWeaponNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KurotatoRefineWeaponNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KurotatoRefineWeaponNotify(KurotatoRefineWeaponNotify other)
		: this()
	{
		refinedWeaponIncIds_ = other.refinedWeaponIncIds_.Clone();
		newWeaponIncId_ = other.newWeaponIncId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KurotatoRefineWeaponNotify Clone()
	{
		return new KurotatoRefineWeaponNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as KurotatoRefineWeaponNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(KurotatoRefineWeaponNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!refinedWeaponIncIds_.Equals(other.refinedWeaponIncIds_))
		{
			return false;
		}
		if (NewWeaponIncId != other.NewWeaponIncId)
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
		num ^= ((object)refinedWeaponIncIds_).GetHashCode();
		if (NewWeaponIncId != 0)
		{
			num ^= NewWeaponIncId.GetHashCode();
		}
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
		refinedWeaponIncIds_.WriteTo(ref output, _repeated_refinedWeaponIncIds_codec);
		if (NewWeaponIncId != 0)
		{
			output.WriteRawTag((byte)80);
			output.WriteInt32(NewWeaponIncId);
		}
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
		num += refinedWeaponIncIds_.CalculateSize(_repeated_refinedWeaponIncIds_codec);
		if (NewWeaponIncId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NewWeaponIncId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(KurotatoRefineWeaponNotify other)
	{
		if (other != null)
		{
			refinedWeaponIncIds_.Add((IEnumerable<int>)other.refinedWeaponIncIds_);
			if (other.NewWeaponIncId != 0)
			{
				NewWeaponIncId = other.NewWeaponIncId;
			}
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
			case 66u:
				refinedWeaponIncIds_.AddEntriesFrom(ref input, _repeated_refinedWeaponIncIds_codec);
				break;
			case 80u:
				NewWeaponIncId = input.ReadInt32();
				break;
			}
		}
	}
}
