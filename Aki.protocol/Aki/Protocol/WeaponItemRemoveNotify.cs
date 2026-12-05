using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.WeaponItemRemoveNotify)]
public sealed class WeaponItemRemoveNotify : IMessage<WeaponItemRemoveNotify>, IMessage, IEquatable<WeaponItemRemoveNotify>, IDeepCloneable<WeaponItemRemoveNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int WeaponItemIncrIdListFieldNumber = 7;

	private static readonly FieldCodec<int> _repeated_weaponItemIncrIdList_codec = FieldCodec.ForInt32(58u);

	private readonly RepeatedField<int> weaponItemIncrIdList_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> WeaponItemIncrIdList => weaponItemIncrIdList_;

	public static WeaponItemRemoveNotify Create()
	{
		return new WeaponItemRemoveNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public WeaponItemRemoveNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public WeaponItemRemoveNotify(WeaponItemRemoveNotify other)
		: this()
	{
		weaponItemIncrIdList_ = other.weaponItemIncrIdList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public WeaponItemRemoveNotify Clone()
	{
		return new WeaponItemRemoveNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as WeaponItemRemoveNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(WeaponItemRemoveNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!weaponItemIncrIdList_.Equals(other.weaponItemIncrIdList_))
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
		num ^= ((object)weaponItemIncrIdList_).GetHashCode();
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
		weaponItemIncrIdList_.WriteTo(ref output, _repeated_weaponItemIncrIdList_codec);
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
		num += weaponItemIncrIdList_.CalculateSize(_repeated_weaponItemIncrIdList_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(WeaponItemRemoveNotify other)
	{
		if (other != null)
		{
			weaponItemIncrIdList_.Add((IEnumerable<int>)other.weaponItemIncrIdList_);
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
			if (num != 56 && num != 58)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
			}
			else
			{
				weaponItemIncrIdList_.AddEntriesFrom(ref input, _repeated_weaponItemIncrIdList_codec);
			}
		}
	}
}
