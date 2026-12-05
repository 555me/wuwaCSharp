using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class RoleSkillInfoPb : IMessage<RoleSkillInfoPb>, IMessage, IEquatable<RoleSkillInfoPb>, IDeepCloneable<RoleSkillInfoPb>, IBufferMessage
{
	private static readonly MessageParser<RoleSkillInfoPb> _parser = new MessageParser<RoleSkillInfoPb>((Func<RoleSkillInfoPb>)(() => new RoleSkillInfoPb()));

	private UnknownFieldSet _unknownFields;

	public const int RoleEntityConfigIdFieldNumber = 1;

	private int roleEntityConfigId_;

	public const int SkillInfoPbFieldNumber = 2;

	private SkillInfoPb skillInfoPb_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<RoleSkillInfoPb> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int RoleEntityConfigId
	{
		get
		{
			return roleEntityConfigId_;
		}
		set
		{
			roleEntityConfigId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SkillInfoPb SkillInfoPb
	{
		get
		{
			return skillInfoPb_;
		}
		set
		{
			skillInfoPb_ = value;
		}
	}

	public static RoleSkillInfoPb Create()
	{
		return new RoleSkillInfoPb();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleSkillInfoPb()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleSkillInfoPb(RoleSkillInfoPb other)
		: this()
	{
		roleEntityConfigId_ = other.roleEntityConfigId_;
		skillInfoPb_ = ((other.skillInfoPb_ != null) ? other.skillInfoPb_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleSkillInfoPb Clone()
	{
		return new RoleSkillInfoPb(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RoleSkillInfoPb);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RoleSkillInfoPb other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (RoleEntityConfigId != other.RoleEntityConfigId)
		{
			return false;
		}
		if (!object.Equals(SkillInfoPb, other.SkillInfoPb))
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
		if (RoleEntityConfigId != 0)
		{
			num ^= RoleEntityConfigId.GetHashCode();
		}
		if (skillInfoPb_ != null)
		{
			num ^= SkillInfoPb.GetHashCode();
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
		if (RoleEntityConfigId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(RoleEntityConfigId);
		}
		if (skillInfoPb_ != null)
		{
			output.WriteRawTag((byte)18);
			output.WriteMessage((IMessage)(object)SkillInfoPb);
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
		if (RoleEntityConfigId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RoleEntityConfigId);
		}
		if (skillInfoPb_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)SkillInfoPb);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RoleSkillInfoPb other)
	{
		if (other == null)
		{
			return;
		}
		if (other.RoleEntityConfigId != 0)
		{
			RoleEntityConfigId = other.RoleEntityConfigId;
		}
		if (other.skillInfoPb_ != null)
		{
			if (skillInfoPb_ == null)
			{
				SkillInfoPb = new SkillInfoPb();
			}
			SkillInfoPb.MergeFrom(other.SkillInfoPb);
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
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
				RoleEntityConfigId = input.ReadInt32();
				break;
			case 18u:
				if (skillInfoPb_ == null)
				{
					SkillInfoPb = new SkillInfoPb();
				}
				input.ReadMessage((IMessage)(object)SkillInfoPb);
				break;
			}
		}
	}
}
