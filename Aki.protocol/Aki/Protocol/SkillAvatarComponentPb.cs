using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class SkillAvatarComponentPb : IMessage<SkillAvatarComponentPb>, IMessage, IEquatable<SkillAvatarComponentPb>, IDeepCloneable<SkillAvatarComponentPb>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int AvatarIdsFieldNumber = 1;

	private static readonly FieldCodec<int> _repeated_avatarIds_codec = FieldCodec.ForInt32(10u);

	private readonly RepeatedField<int> avatarIds_ = new RepeatedField<int>();

	public const int AvatarEntityIdsFieldNumber = 2;

	private static readonly FieldCodec<long> _repeated_avatarEntityIds_codec = FieldCodec.ForInt64(18u);

	private readonly RepeatedField<long> avatarEntityIds_ = new RepeatedField<long>();

	public const int WeaponAvatarIdsFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_weaponAvatarIds_codec = FieldCodec.ForInt32(26u);

	private readonly RepeatedField<int> weaponAvatarIds_ = new RepeatedField<int>();

	public const int WeaponAvatarEntityIdsFieldNumber = 4;

	private static readonly FieldCodec<long> _repeated_weaponAvatarEntityIds_codec = FieldCodec.ForInt64(34u);

	private readonly RepeatedField<long> weaponAvatarEntityIds_ = new RepeatedField<long>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> AvatarIds => avatarIds_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<long> AvatarEntityIds => avatarEntityIds_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> WeaponAvatarIds => weaponAvatarIds_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<long> WeaponAvatarEntityIds => weaponAvatarEntityIds_;

	public static SkillAvatarComponentPb Create()
	{
		return new SkillAvatarComponentPb();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SkillAvatarComponentPb()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SkillAvatarComponentPb(SkillAvatarComponentPb other)
		: this()
	{
		avatarIds_ = other.avatarIds_.Clone();
		avatarEntityIds_ = other.avatarEntityIds_.Clone();
		weaponAvatarIds_ = other.weaponAvatarIds_.Clone();
		weaponAvatarEntityIds_ = other.weaponAvatarEntityIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SkillAvatarComponentPb Clone()
	{
		return new SkillAvatarComponentPb(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as SkillAvatarComponentPb);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(SkillAvatarComponentPb other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!avatarIds_.Equals(other.avatarIds_))
		{
			return false;
		}
		if (!avatarEntityIds_.Equals(other.avatarEntityIds_))
		{
			return false;
		}
		if (!weaponAvatarIds_.Equals(other.weaponAvatarIds_))
		{
			return false;
		}
		if (!weaponAvatarEntityIds_.Equals(other.weaponAvatarEntityIds_))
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
		num ^= ((object)avatarIds_).GetHashCode();
		num ^= ((object)avatarEntityIds_).GetHashCode();
		num ^= ((object)weaponAvatarIds_).GetHashCode();
		num ^= ((object)weaponAvatarEntityIds_).GetHashCode();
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
		avatarIds_.WriteTo(ref output, _repeated_avatarIds_codec);
		avatarEntityIds_.WriteTo(ref output, _repeated_avatarEntityIds_codec);
		weaponAvatarIds_.WriteTo(ref output, _repeated_weaponAvatarIds_codec);
		weaponAvatarEntityIds_.WriteTo(ref output, _repeated_weaponAvatarEntityIds_codec);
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
		num += avatarIds_.CalculateSize(_repeated_avatarIds_codec);
		num += avatarEntityIds_.CalculateSize(_repeated_avatarEntityIds_codec);
		num += weaponAvatarIds_.CalculateSize(_repeated_weaponAvatarIds_codec);
		num += weaponAvatarEntityIds_.CalculateSize(_repeated_weaponAvatarEntityIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(SkillAvatarComponentPb other)
	{
		if (other != null)
		{
			avatarIds_.Add((IEnumerable<int>)other.avatarIds_);
			avatarEntityIds_.Add((IEnumerable<long>)other.avatarEntityIds_);
			weaponAvatarIds_.Add((IEnumerable<int>)other.weaponAvatarIds_);
			weaponAvatarEntityIds_.Add((IEnumerable<long>)other.weaponAvatarEntityIds_);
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
			case 10u:
				avatarIds_.AddEntriesFrom(ref input, _repeated_avatarIds_codec);
				break;
			case 16u:
			case 18u:
				avatarEntityIds_.AddEntriesFrom(ref input, _repeated_avatarEntityIds_codec);
				break;
			case 24u:
			case 26u:
				weaponAvatarIds_.AddEntriesFrom(ref input, _repeated_weaponAvatarIds_codec);
				break;
			case 32u:
			case 34u:
				weaponAvatarEntityIds_.AddEntriesFrom(ref input, _repeated_weaponAvatarEntityIds_codec);
				break;
			}
		}
	}
}
