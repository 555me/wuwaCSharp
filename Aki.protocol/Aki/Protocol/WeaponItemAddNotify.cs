using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.WeaponItemAddNotify)]
public sealed class WeaponItemAddNotify : IMessage<WeaponItemAddNotify>, IMessage, IEquatable<WeaponItemAddNotify>, IDeepCloneable<WeaponItemAddNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int WeaponItemListFieldNumber = 8;

	private static readonly FieldCodec<WeaponItem> _repeated_weaponItemList_codec = FieldCodec.ForMessage<WeaponItem>(66u, WeaponItem.Parser);

	private readonly RepeatedField<WeaponItem> weaponItemList_ = new RepeatedField<WeaponItem>();

	public const int AddFromRoleFieldNumber = 3;

	private bool addFromRole_;

	public const int ReasonFieldNumber = 10;

	private int reason_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<WeaponItem> WeaponItemList => weaponItemList_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool AddFromRole
	{
		get
		{
			return addFromRole_;
		}
		set
		{
			addFromRole_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Reason
	{
		get
		{
			return reason_;
		}
		set
		{
			reason_ = value;
		}
	}

	public static WeaponItemAddNotify Create()
	{
		return new WeaponItemAddNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public WeaponItemAddNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public WeaponItemAddNotify(WeaponItemAddNotify other)
		: this()
	{
		weaponItemList_ = other.weaponItemList_.Clone();
		addFromRole_ = other.addFromRole_;
		reason_ = other.reason_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public WeaponItemAddNotify Clone()
	{
		return new WeaponItemAddNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as WeaponItemAddNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(WeaponItemAddNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!weaponItemList_.Equals(other.weaponItemList_))
		{
			return false;
		}
		if (AddFromRole != other.AddFromRole)
		{
			return false;
		}
		if (Reason != other.Reason)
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
		num ^= ((object)weaponItemList_).GetHashCode();
		if (AddFromRole)
		{
			num ^= AddFromRole.GetHashCode();
		}
		if (Reason != 0)
		{
			num ^= Reason.GetHashCode();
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
		if (AddFromRole)
		{
			output.WriteRawTag((byte)24);
			output.WriteBool(AddFromRole);
		}
		weaponItemList_.WriteTo(ref output, _repeated_weaponItemList_codec);
		if (Reason != 0)
		{
			output.WriteRawTag((byte)80);
			output.WriteInt32(Reason);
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
		num += weaponItemList_.CalculateSize(_repeated_weaponItemList_codec);
		if (AddFromRole)
		{
			num += 2;
		}
		if (Reason != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Reason);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(WeaponItemAddNotify other)
	{
		if (other != null)
		{
			weaponItemList_.Add((IEnumerable<WeaponItem>)other.weaponItemList_);
			if (other.AddFromRole)
			{
				AddFromRole = other.AddFromRole;
			}
			if (other.Reason != 0)
			{
				Reason = other.Reason;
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
			case 24u:
				AddFromRole = input.ReadBool();
				break;
			case 66u:
				weaponItemList_.AddEntriesFrom(ref input, _repeated_weaponItemList_codec);
				break;
			case 80u:
				Reason = input.ReadInt32();
				break;
			}
		}
	}
}
