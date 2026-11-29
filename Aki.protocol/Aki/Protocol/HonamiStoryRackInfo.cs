using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class HonamiStoryRackInfo : IMessage<HonamiStoryRackInfo>, IMessage, IEquatable<HonamiStoryRackInfo>, IDeepCloneable<HonamiStoryRackInfo>, IBufferMessage
{
	private static readonly MessageParser<HonamiStoryRackInfo> _parser = new MessageParser<HonamiStoryRackInfo>((Func<HonamiStoryRackInfo>)(() => new HonamiStoryRackInfo()));

	private UnknownFieldSet _unknownFields;

	public const int RoleIdFieldNumber = 1;

	private int roleId_;

	public const int HonamiStorySlotInfosFieldNumber = 2;

	private static readonly FieldCodec<HonamiStorySlotInfo> _repeated_honamiStorySlotInfos_codec = FieldCodec.ForMessage<HonamiStorySlotInfo>(18u, HonamiStorySlotInfo.Parser);

	private readonly RepeatedField<HonamiStorySlotInfo> honamiStorySlotInfos_ = new RepeatedField<HonamiStorySlotInfo>();

	public const int DressWeaponFieldNumber = 3;

	private int dressWeapon_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<HonamiStoryRackInfo> Parser => _parser;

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
	public RepeatedField<HonamiStorySlotInfo> HonamiStorySlotInfos => honamiStorySlotInfos_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int DressWeapon
	{
		get
		{
			return dressWeapon_;
		}
		set
		{
			dressWeapon_ = value;
		}
	}

	public static HonamiStoryRackInfo Create()
	{
		return new HonamiStoryRackInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HonamiStoryRackInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HonamiStoryRackInfo(HonamiStoryRackInfo other)
		: this()
	{
		roleId_ = other.roleId_;
		honamiStorySlotInfos_ = other.honamiStorySlotInfos_.Clone();
		dressWeapon_ = other.dressWeapon_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HonamiStoryRackInfo Clone()
	{
		return new HonamiStoryRackInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as HonamiStoryRackInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(HonamiStoryRackInfo other)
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
		if (!honamiStorySlotInfos_.Equals(other.honamiStorySlotInfos_))
		{
			return false;
		}
		if (DressWeapon != other.DressWeapon)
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
		num ^= ((object)honamiStorySlotInfos_).GetHashCode();
		if (DressWeapon != 0)
		{
			num ^= DressWeapon.GetHashCode();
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
			output.WriteRawTag((byte)8);
			output.WriteInt32(RoleId);
		}
		honamiStorySlotInfos_.WriteTo(ref output, _repeated_honamiStorySlotInfos_codec);
		if (DressWeapon != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(DressWeapon);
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
		num += honamiStorySlotInfos_.CalculateSize(_repeated_honamiStorySlotInfos_codec);
		if (DressWeapon != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DressWeapon);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(HonamiStoryRackInfo other)
	{
		if (other != null)
		{
			if (other.RoleId != 0)
			{
				RoleId = other.RoleId;
			}
			honamiStorySlotInfos_.Add((IEnumerable<HonamiStorySlotInfo>)other.honamiStorySlotInfos_);
			if (other.DressWeapon != 0)
			{
				DressWeapon = other.DressWeapon;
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
				RoleId = input.ReadInt32();
				break;
			case 18u:
				honamiStorySlotInfos_.AddEntriesFrom(ref input, _repeated_honamiStorySlotInfos_codec);
				break;
			case 24u:
				DressWeapon = input.ReadInt32();
				break;
			}
		}
	}
}
