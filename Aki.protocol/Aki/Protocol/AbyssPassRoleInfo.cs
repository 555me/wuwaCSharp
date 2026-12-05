using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class AbyssPassRoleInfo : IMessage<AbyssPassRoleInfo>, IMessage, IEquatable<AbyssPassRoleInfo>, IDeepCloneable<AbyssPassRoleInfo>, IBufferMessage
{
	private static readonly MessageParser<AbyssPassRoleInfo> _parser = new MessageParser<AbyssPassRoleInfo>((Func<AbyssPassRoleInfo>)(() => new AbyssPassRoleInfo()));

	private UnknownFieldSet _unknownFields;

	public const int RoleSkinIdFieldNumber = 1;

	private int roleSkinId_;

	public const int RoleLevelFieldNumber = 2;

	private int roleLevel_;

	public const int LittleRoleIdFieldNumber = 3;

	private int littleRoleId_;

	public const int PluginItemIdsFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_pluginItemIds_codec = FieldCodec.ForInt32(34u);

	private readonly RepeatedField<int> pluginItemIds_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<AbyssPassRoleInfo> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int RoleSkinId
	{
		get
		{
			return roleSkinId_;
		}
		set
		{
			roleSkinId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int RoleLevel
	{
		get
		{
			return roleLevel_;
		}
		set
		{
			roleLevel_ = value;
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
	public RepeatedField<int> PluginItemIds => pluginItemIds_;

	public static AbyssPassRoleInfo Create()
	{
		return new AbyssPassRoleInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AbyssPassRoleInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AbyssPassRoleInfo(AbyssPassRoleInfo other)
		: this()
	{
		roleSkinId_ = other.roleSkinId_;
		roleLevel_ = other.roleLevel_;
		littleRoleId_ = other.littleRoleId_;
		pluginItemIds_ = other.pluginItemIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AbyssPassRoleInfo Clone()
	{
		return new AbyssPassRoleInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as AbyssPassRoleInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(AbyssPassRoleInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (RoleSkinId != other.RoleSkinId)
		{
			return false;
		}
		if (RoleLevel != other.RoleLevel)
		{
			return false;
		}
		if (LittleRoleId != other.LittleRoleId)
		{
			return false;
		}
		if (!pluginItemIds_.Equals(other.pluginItemIds_))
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
		if (RoleSkinId != 0)
		{
			num ^= RoleSkinId.GetHashCode();
		}
		if (RoleLevel != 0)
		{
			num ^= RoleLevel.GetHashCode();
		}
		if (LittleRoleId != 0)
		{
			num ^= LittleRoleId.GetHashCode();
		}
		num ^= ((object)pluginItemIds_).GetHashCode();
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
		if (RoleSkinId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(RoleSkinId);
		}
		if (RoleLevel != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(RoleLevel);
		}
		if (LittleRoleId != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(LittleRoleId);
		}
		pluginItemIds_.WriteTo(ref output, _repeated_pluginItemIds_codec);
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
		if (RoleSkinId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RoleSkinId);
		}
		if (RoleLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RoleLevel);
		}
		if (LittleRoleId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LittleRoleId);
		}
		num += pluginItemIds_.CalculateSize(_repeated_pluginItemIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(AbyssPassRoleInfo other)
	{
		if (other != null)
		{
			if (other.RoleSkinId != 0)
			{
				RoleSkinId = other.RoleSkinId;
			}
			if (other.RoleLevel != 0)
			{
				RoleLevel = other.RoleLevel;
			}
			if (other.LittleRoleId != 0)
			{
				LittleRoleId = other.LittleRoleId;
			}
			pluginItemIds_.Add((IEnumerable<int>)other.pluginItemIds_);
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
				RoleSkinId = input.ReadInt32();
				break;
			case 16u:
				RoleLevel = input.ReadInt32();
				break;
			case 24u:
				LittleRoleId = input.ReadInt32();
				break;
			case 32u:
			case 34u:
				pluginItemIds_.AddEntriesFrom(ref input, _repeated_pluginItemIds_codec);
				break;
			}
		}
	}
}
