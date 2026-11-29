using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class RoleLoadEquipData : IMessage<RoleLoadEquipData>, IMessage, IEquatable<RoleLoadEquipData>, IDeepCloneable<RoleLoadEquipData>, IBufferMessage
{
	private static readonly MessageParser<RoleLoadEquipData> _parser = new MessageParser<RoleLoadEquipData>((Func<RoleLoadEquipData>)(() => new RoleLoadEquipData()));

	private UnknownFieldSet _unknownFields;

	public const int RoleIDFieldNumber = 1;

	private int roleID_;

	public const int PosFieldNumber = 2;

	private EquipPos pos_;

	public const int EquipIncIDFieldNumber = 3;

	private int equipIncID_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<RoleLoadEquipData> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int RoleID
	{
		get
		{
			return roleID_;
		}
		set
		{
			roleID_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EquipPos Pos
	{
		get
		{
			return pos_;
		}
		set
		{
			pos_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int EquipIncID
	{
		get
		{
			return equipIncID_;
		}
		set
		{
			equipIncID_ = value;
		}
	}

	public static RoleLoadEquipData Create()
	{
		return new RoleLoadEquipData();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleLoadEquipData()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleLoadEquipData(RoleLoadEquipData other)
		: this()
	{
		roleID_ = other.roleID_;
		pos_ = other.pos_;
		equipIncID_ = other.equipIncID_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleLoadEquipData Clone()
	{
		return new RoleLoadEquipData(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RoleLoadEquipData);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RoleLoadEquipData other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (RoleID != other.RoleID)
		{
			return false;
		}
		if (Pos != other.Pos)
		{
			return false;
		}
		if (EquipIncID != other.EquipIncID)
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
		if (RoleID != 0)
		{
			num ^= RoleID.GetHashCode();
		}
		if (Pos != EquipPos.Weapon)
		{
			num ^= Pos.GetHashCode();
		}
		if (EquipIncID != 0)
		{
			num ^= EquipIncID.GetHashCode();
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
		if (RoleID != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(RoleID);
		}
		if (Pos != EquipPos.Weapon)
		{
			output.WriteRawTag((byte)16);
			output.WriteEnum((int)Pos);
		}
		if (EquipIncID != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(EquipIncID);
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
		if (RoleID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RoleID);
		}
		if (Pos != EquipPos.Weapon)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Pos);
		}
		if (EquipIncID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EquipIncID);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RoleLoadEquipData other)
	{
		if (other != null)
		{
			if (other.RoleID != 0)
			{
				RoleID = other.RoleID;
			}
			if (other.Pos != EquipPos.Weapon)
			{
				Pos = other.Pos;
			}
			if (other.EquipIncID != 0)
			{
				EquipIncID = other.EquipIncID;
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
				RoleID = input.ReadInt32();
				break;
			case 16u:
				Pos = (EquipPos)input.ReadEnum();
				break;
			case 24u:
				EquipIncID = input.ReadInt32();
				break;
			}
		}
	}
}
