using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.RoleSkinChangeRequest)]
public sealed class RoleSkinChangeRequest : IMessage<RoleSkinChangeRequest>, IMessage, IEquatable<RoleSkinChangeRequest>, IDeepCloneable<RoleSkinChangeRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int RoleIdFieldNumber = 2;

	private int roleId_;

	public const int SkinIdFieldNumber = 11;

	private int skinId_;

	public const int SignatureWeaponFieldNumber = 15;

	private bool signatureWeapon_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int RoleId
	{
		get
		{
			return roleId_;
		}
		set
		{
			roleId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int SkinId
	{
		get
		{
			return skinId_;
		}
		set
		{
			skinId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool SignatureWeapon
	{
		get
		{
			return signatureWeapon_;
		}
		set
		{
			signatureWeapon_ = value;
		}
	}

	public static RoleSkinChangeRequest Create()
	{
		return new RoleSkinChangeRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleSkinChangeRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleSkinChangeRequest(RoleSkinChangeRequest other)
		: this()
	{
		roleId_ = other.roleId_;
		skinId_ = other.skinId_;
		signatureWeapon_ = other.signatureWeapon_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleSkinChangeRequest Clone()
	{
		return new RoleSkinChangeRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RoleSkinChangeRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RoleSkinChangeRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (RoleId != other.RoleId)
		{
			return false;
		}
		if (SkinId != other.SkinId)
		{
			return false;
		}
		if (SignatureWeapon != other.SignatureWeapon)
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
		if (RoleId != 0)
		{
			num ^= RoleId.GetHashCode();
		}
		if (SkinId != 0)
		{
			num ^= SkinId.GetHashCode();
		}
		if (SignatureWeapon)
		{
			num ^= SignatureWeapon.GetHashCode();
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
		if (RoleId != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(RoleId);
		}
		if (SkinId != 0)
		{
			output.WriteRawTag((byte)88);
			output.WriteInt32(SkinId);
		}
		if (SignatureWeapon)
		{
			output.WriteRawTag((byte)120);
			output.WriteBool(SignatureWeapon);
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
		if (RoleId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RoleId);
		}
		if (SkinId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SkinId);
		}
		if (SignatureWeapon)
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
	public void MergeFrom(RoleSkinChangeRequest other)
	{
		if (other != null)
		{
			if (other.RoleId != 0)
			{
				RoleId = other.RoleId;
			}
			if (other.SkinId != 0)
			{
				SkinId = other.SkinId;
			}
			if (other.SignatureWeapon)
			{
				SignatureWeapon = other.SignatureWeapon;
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
				RoleId = input.ReadInt32();
				break;
			case 88u:
				SkinId = input.ReadInt32();
				break;
			case 120u:
				SignatureWeapon = input.ReadBool();
				break;
			}
		}
	}
}
