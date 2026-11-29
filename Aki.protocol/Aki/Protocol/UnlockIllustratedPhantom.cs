using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class UnlockIllustratedPhantom : IMessage<UnlockIllustratedPhantom>, IMessage, IEquatable<UnlockIllustratedPhantom>, IDeepCloneable<UnlockIllustratedPhantom>, IBufferMessage
{
	private static readonly MessageParser<UnlockIllustratedPhantom> _parser = new MessageParser<UnlockIllustratedPhantom>((Func<UnlockIllustratedPhantom>)(() => new UnlockIllustratedPhantom()));

	private UnknownFieldSet _unknownFields;

	public const int MonsterIdFieldNumber = 1;

	private int monsterId_;

	public const int SkinIdsFieldNumber = 2;

	private static readonly FieldCodec<int> _repeated_skinIds_codec = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> skinIds_ = new RepeatedField<int>();

	public const int EqupiedSkinFieldNumber = 3;

	private int equpiedSkin_;

	public const int IsSpecialFieldNumber = 4;

	private bool isSpecial_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<UnlockIllustratedPhantom> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int MonsterId
	{
		get
		{
			return monsterId_;
		}
		set
		{
			monsterId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> SkinIds => skinIds_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int EqupiedSkin
	{
		get
		{
			return equpiedSkin_;
		}
		set
		{
			equpiedSkin_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsSpecial
	{
		get
		{
			return isSpecial_;
		}
		set
		{
			isSpecial_ = value;
		}
	}

	public static UnlockIllustratedPhantom Create()
	{
		return new UnlockIllustratedPhantom();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public UnlockIllustratedPhantom()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public UnlockIllustratedPhantom(UnlockIllustratedPhantom other)
		: this()
	{
		monsterId_ = other.monsterId_;
		skinIds_ = other.skinIds_.Clone();
		equpiedSkin_ = other.equpiedSkin_;
		isSpecial_ = other.isSpecial_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public UnlockIllustratedPhantom Clone()
	{
		return new UnlockIllustratedPhantom(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as UnlockIllustratedPhantom);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(UnlockIllustratedPhantom other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (MonsterId != other.MonsterId)
		{
			return false;
		}
		if (!skinIds_.Equals(other.skinIds_))
		{
			return false;
		}
		if (EqupiedSkin != other.EqupiedSkin)
		{
			return false;
		}
		if (IsSpecial != other.IsSpecial)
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
		if (MonsterId != 0)
		{
			num ^= MonsterId.GetHashCode();
		}
		num ^= ((object)skinIds_).GetHashCode();
		if (EqupiedSkin != 0)
		{
			num ^= EqupiedSkin.GetHashCode();
		}
		if (IsSpecial)
		{
			num ^= IsSpecial.GetHashCode();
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
		if (MonsterId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(MonsterId);
		}
		skinIds_.WriteTo(ref output, _repeated_skinIds_codec);
		if (EqupiedSkin != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(EqupiedSkin);
		}
		if (IsSpecial)
		{
			output.WriteRawTag((byte)32);
			output.WriteBool(IsSpecial);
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
		if (MonsterId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MonsterId);
		}
		num += skinIds_.CalculateSize(_repeated_skinIds_codec);
		if (EqupiedSkin != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EqupiedSkin);
		}
		if (IsSpecial)
		{
			num += 2;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(UnlockIllustratedPhantom other)
	{
		if (other != null)
		{
			if (other.MonsterId != 0)
			{
				MonsterId = other.MonsterId;
			}
			skinIds_.Add((IEnumerable<int>)other.skinIds_);
			if (other.EqupiedSkin != 0)
			{
				EqupiedSkin = other.EqupiedSkin;
			}
			if (other.IsSpecial)
			{
				IsSpecial = other.IsSpecial;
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
			case 8u:
				MonsterId = input.ReadInt32();
				break;
			case 16u:
			case 18u:
				skinIds_.AddEntriesFrom(ref input, _repeated_skinIds_codec);
				break;
			case 24u:
				EqupiedSkin = input.ReadInt32();
				break;
			case 32u:
				IsSpecial = input.ReadBool();
				break;
			}
		}
	}
}
