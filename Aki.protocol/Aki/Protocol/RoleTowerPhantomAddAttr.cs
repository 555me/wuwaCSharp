using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class RoleTowerPhantomAddAttr : IMessage<RoleTowerPhantomAddAttr>, IMessage, IEquatable<RoleTowerPhantomAddAttr>, IDeepCloneable<RoleTowerPhantomAddAttr>, IBufferMessage
{
	private static readonly MessageParser<RoleTowerPhantomAddAttr> _parser = new MessageParser<RoleTowerPhantomAddAttr>((Func<RoleTowerPhantomAddAttr>)(() => new RoleTowerPhantomAddAttr()));

	private UnknownFieldSet _unknownFields;

	public const int PhantomIdFieldNumber = 1;

	private int phantomId_;

	public const int SlotIndexFieldNumber = 2;

	private int slotIndex_;

	public const int AttrsFieldNumber = 3;

	private static readonly Codec<int, int> _map_attrs_codec = new Codec<int, int>(FieldCodec.ForInt32(8u, 0), FieldCodec.ForInt32(16u, 0), 26u);

	private readonly MapField<int, int> attrs_ = new MapField<int, int>();

	public const int RoleIdOrTrialRoleIdFieldNumber = 4;

	private int roleIdOrTrialRoleId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<RoleTowerPhantomAddAttr> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int PhantomId
	{
		get
		{
			return phantomId_;
		}
		set
		{
			phantomId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int SlotIndex
	{
		get
		{
			return slotIndex_;
		}
		set
		{
			slotIndex_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<int, int> Attrs => attrs_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int RoleIdOrTrialRoleId
	{
		get
		{
			return roleIdOrTrialRoleId_;
		}
		set
		{
			roleIdOrTrialRoleId_ = value;
		}
	}

	public static RoleTowerPhantomAddAttr Create()
	{
		return new RoleTowerPhantomAddAttr();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleTowerPhantomAddAttr()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleTowerPhantomAddAttr(RoleTowerPhantomAddAttr other)
		: this()
	{
		phantomId_ = other.phantomId_;
		slotIndex_ = other.slotIndex_;
		attrs_ = other.attrs_.Clone();
		roleIdOrTrialRoleId_ = other.roleIdOrTrialRoleId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleTowerPhantomAddAttr Clone()
	{
		return new RoleTowerPhantomAddAttr(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RoleTowerPhantomAddAttr);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RoleTowerPhantomAddAttr other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (PhantomId != other.PhantomId)
		{
			return false;
		}
		if (SlotIndex != other.SlotIndex)
		{
			return false;
		}
		if (!Attrs.Equals(other.Attrs))
		{
			return false;
		}
		if (RoleIdOrTrialRoleId != other.RoleIdOrTrialRoleId)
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
		if (PhantomId != 0)
		{
			num ^= PhantomId.GetHashCode();
		}
		if (SlotIndex != 0)
		{
			num ^= SlotIndex.GetHashCode();
		}
		num ^= ((object)Attrs).GetHashCode();
		if (RoleIdOrTrialRoleId != 0)
		{
			num ^= RoleIdOrTrialRoleId.GetHashCode();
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
		if (PhantomId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(PhantomId);
		}
		if (SlotIndex != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(SlotIndex);
		}
		attrs_.WriteTo(ref output, _map_attrs_codec);
		if (RoleIdOrTrialRoleId != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(RoleIdOrTrialRoleId);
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
		if (PhantomId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PhantomId);
		}
		if (SlotIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SlotIndex);
		}
		num += attrs_.CalculateSize(_map_attrs_codec);
		if (RoleIdOrTrialRoleId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RoleIdOrTrialRoleId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RoleTowerPhantomAddAttr other)
	{
		if (other != null)
		{
			if (other.PhantomId != 0)
			{
				PhantomId = other.PhantomId;
			}
			if (other.SlotIndex != 0)
			{
				SlotIndex = other.SlotIndex;
			}
			attrs_.MergeFrom((IDictionary<int, int>)other.attrs_);
			if (other.RoleIdOrTrialRoleId != 0)
			{
				RoleIdOrTrialRoleId = other.RoleIdOrTrialRoleId;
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
				PhantomId = input.ReadInt32();
				break;
			case 16u:
				SlotIndex = input.ReadInt32();
				break;
			case 26u:
				attrs_.AddEntriesFrom(ref input, _map_attrs_codec);
				break;
			case 32u:
				RoleIdOrTrialRoleId = input.ReadInt32();
				break;
			}
		}
	}
}
