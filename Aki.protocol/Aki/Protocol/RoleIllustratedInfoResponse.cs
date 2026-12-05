using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.RoleIllustratedInfoResponse)]
public sealed class RoleIllustratedInfoResponse : IMessage<RoleIllustratedInfoResponse>, IMessage, IEquatable<RoleIllustratedInfoResponse>, IDeepCloneable<RoleIllustratedInfoResponse>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int RoleIllustratedInfosFieldNumber = 12;

	private static readonly FieldCodec<RoleIllustratedInfo> _repeated_roleIllustratedInfos_codec = FieldCodec.ForMessage<RoleIllustratedInfo>(98u, RoleIllustratedInfo.Parser);

	private readonly RepeatedField<RoleIllustratedInfo> roleIllustratedInfos_ = new RepeatedField<RoleIllustratedInfo>();

	public const int WeaponIllustratedInfosFieldNumber = 3;

	private static readonly FieldCodec<WeaponIllustratedInfo> _repeated_weaponIllustratedInfos_codec = FieldCodec.ForMessage<WeaponIllustratedInfo>(26u, WeaponIllustratedInfo.Parser);

	private readonly RepeatedField<WeaponIllustratedInfo> weaponIllustratedInfos_ = new RepeatedField<WeaponIllustratedInfo>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<RoleIllustratedInfo> RoleIllustratedInfos => roleIllustratedInfos_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<WeaponIllustratedInfo> WeaponIllustratedInfos => weaponIllustratedInfos_;

	public static RoleIllustratedInfoResponse Create()
	{
		return new RoleIllustratedInfoResponse();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleIllustratedInfoResponse()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleIllustratedInfoResponse(RoleIllustratedInfoResponse other)
		: this()
	{
		roleIllustratedInfos_ = other.roleIllustratedInfos_.Clone();
		weaponIllustratedInfos_ = other.weaponIllustratedInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleIllustratedInfoResponse Clone()
	{
		return new RoleIllustratedInfoResponse(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RoleIllustratedInfoResponse);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RoleIllustratedInfoResponse other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!roleIllustratedInfos_.Equals(other.roleIllustratedInfos_))
		{
			return false;
		}
		if (!weaponIllustratedInfos_.Equals(other.weaponIllustratedInfos_))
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
		num ^= ((object)roleIllustratedInfos_).GetHashCode();
		num ^= ((object)weaponIllustratedInfos_).GetHashCode();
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
		weaponIllustratedInfos_.WriteTo(ref output, _repeated_weaponIllustratedInfos_codec);
		roleIllustratedInfos_.WriteTo(ref output, _repeated_roleIllustratedInfos_codec);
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
		num += roleIllustratedInfos_.CalculateSize(_repeated_roleIllustratedInfos_codec);
		num += weaponIllustratedInfos_.CalculateSize(_repeated_weaponIllustratedInfos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RoleIllustratedInfoResponse other)
	{
		if (other != null)
		{
			roleIllustratedInfos_.Add((IEnumerable<RoleIllustratedInfo>)other.roleIllustratedInfos_);
			weaponIllustratedInfos_.Add((IEnumerable<WeaponIllustratedInfo>)other.weaponIllustratedInfos_);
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
			case 26u:
				weaponIllustratedInfos_.AddEntriesFrom(ref input, _repeated_weaponIllustratedInfos_codec);
				break;
			case 98u:
				roleIllustratedInfos_.AddEntriesFrom(ref input, _repeated_roleIllustratedInfos_codec);
				break;
			}
		}
	}
}
