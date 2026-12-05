using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class AbyssOneRoleSelectInfo : IMessage<AbyssOneRoleSelectInfo>, IMessage, IEquatable<AbyssOneRoleSelectInfo>, IDeepCloneable<AbyssOneRoleSelectInfo>, IBufferMessage
{
	private static readonly MessageParser<AbyssOneRoleSelectInfo> _parser = new MessageParser<AbyssOneRoleSelectInfo>((Func<AbyssOneRoleSelectInfo>)(() => new AbyssOneRoleSelectInfo()));

	private UnknownFieldSet _unknownFields;

	public const int RoleIdFieldNumber = 1;

	private int roleId_;

	public const int LittleRoleIdFieldNumber = 2;

	private int littleRoleId_;

	public const int PluginItemIdFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_pluginItemId_codec = FieldCodec.ForInt32(26u);

	private readonly RepeatedField<int> pluginItemId_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<AbyssOneRoleSelectInfo> Parser => _parser;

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
	public int LittleRoleId
	{
		get
		{
			return littleRoleId_;
		}
		set
		{
			littleRoleId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> PluginItemId => pluginItemId_;

	public static AbyssOneRoleSelectInfo Create()
	{
		return new AbyssOneRoleSelectInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AbyssOneRoleSelectInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AbyssOneRoleSelectInfo(AbyssOneRoleSelectInfo other)
		: this()
	{
		roleId_ = other.roleId_;
		littleRoleId_ = other.littleRoleId_;
		pluginItemId_ = other.pluginItemId_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AbyssOneRoleSelectInfo Clone()
	{
		return new AbyssOneRoleSelectInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as AbyssOneRoleSelectInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(AbyssOneRoleSelectInfo other)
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
		if (LittleRoleId != other.LittleRoleId)
		{
			return false;
		}
		if (!pluginItemId_.Equals(other.pluginItemId_))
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
		if (LittleRoleId != 0)
		{
			num ^= LittleRoleId.GetHashCode();
		}
		num ^= ((object)pluginItemId_).GetHashCode();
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
		if (LittleRoleId != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(LittleRoleId);
		}
		pluginItemId_.WriteTo(ref output, _repeated_pluginItemId_codec);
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
		if (LittleRoleId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LittleRoleId);
		}
		num += pluginItemId_.CalculateSize(_repeated_pluginItemId_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(AbyssOneRoleSelectInfo other)
	{
		if (other != null)
		{
			if (other.RoleId != 0)
			{
				RoleId = other.RoleId;
			}
			if (other.LittleRoleId != 0)
			{
				LittleRoleId = other.LittleRoleId;
			}
			pluginItemId_.Add((IEnumerable<int>)other.pluginItemId_);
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
			case 16u:
				LittleRoleId = input.ReadInt32();
				break;
			case 24u:
			case 26u:
				pluginItemId_.AddEntriesFrom(ref input, _repeated_pluginItemId_codec);
				break;
			}
		}
	}
}
