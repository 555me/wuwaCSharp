using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.WeaponSkinAddNotify)]
public sealed class WeaponSkinAddNotify : IMessage<WeaponSkinAddNotify>, IMessage, IEquatable<WeaponSkinAddNotify>, IDeepCloneable<WeaponSkinAddNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int SkinIdsFieldNumber = 10;

	private static readonly FieldCodec<int> _repeated_skinIds_codec = FieldCodec.ForInt32(82u);

	private readonly RepeatedField<int> skinIds_ = new RepeatedField<int>();

	public const int IsLoginFieldNumber = 2;

	private bool isLogin_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> SkinIds => skinIds_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsLogin
	{
		get
		{
			return isLogin_;
		}
		set
		{
			isLogin_ = value;
		}
	}

	public static WeaponSkinAddNotify Create()
	{
		return new WeaponSkinAddNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public WeaponSkinAddNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public WeaponSkinAddNotify(WeaponSkinAddNotify other)
		: this()
	{
		skinIds_ = other.skinIds_.Clone();
		isLogin_ = other.isLogin_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public WeaponSkinAddNotify Clone()
	{
		return new WeaponSkinAddNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as WeaponSkinAddNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(WeaponSkinAddNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!skinIds_.Equals(other.skinIds_))
		{
			return false;
		}
		if (IsLogin != other.IsLogin)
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
		num ^= ((object)skinIds_).GetHashCode();
		if (IsLogin)
		{
			num ^= IsLogin.GetHashCode();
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
		if (IsLogin)
		{
			output.WriteRawTag((byte)16);
			output.WriteBool(IsLogin);
		}
		skinIds_.WriteTo(ref output, _repeated_skinIds_codec);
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
		num += skinIds_.CalculateSize(_repeated_skinIds_codec);
		if (IsLogin)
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
	public void MergeFrom(WeaponSkinAddNotify other)
	{
		if (other != null)
		{
			skinIds_.Add((IEnumerable<int>)other.skinIds_);
			if (other.IsLogin)
			{
				IsLogin = other.IsLogin;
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
			case 16u:
				IsLogin = input.ReadBool();
				break;
			case 80u:
			case 82u:
				skinIds_.AddEntriesFrom(ref input, _repeated_skinIds_codec);
				break;
			}
		}
	}
}
