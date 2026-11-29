using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class AbyssMatchRoleContext : IMessage<AbyssMatchRoleContext>, IMessage, IEquatable<AbyssMatchRoleContext>, IDeepCloneable<AbyssMatchRoleContext>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int RoleInfoFieldNumber = 1;

	private AbyssRoleInfo roleInfo_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AbyssRoleInfo RoleInfo
	{
		get
		{
			return roleInfo_;
		}
		set
		{
			roleInfo_ = value;
		}
	}

	public static AbyssMatchRoleContext Create()
	{
		return new AbyssMatchRoleContext();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AbyssMatchRoleContext()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AbyssMatchRoleContext(AbyssMatchRoleContext other)
		: this()
	{
		roleInfo_ = ((other.roleInfo_ != null) ? other.roleInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AbyssMatchRoleContext Clone()
	{
		return new AbyssMatchRoleContext(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as AbyssMatchRoleContext);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(AbyssMatchRoleContext other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(RoleInfo, other.RoleInfo))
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
		if (roleInfo_ != null)
		{
			num ^= RoleInfo.GetHashCode();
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
		if (roleInfo_ != null)
		{
			output.WriteRawTag((byte)10);
			output.WriteMessage((IMessage)(object)RoleInfo);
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
		if (roleInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)RoleInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(AbyssMatchRoleContext other)
	{
		if (other == null)
		{
			return;
		}
		if (other.roleInfo_ != null)
		{
			if (roleInfo_ == null)
			{
				RoleInfo = new AbyssRoleInfo();
			}
			RoleInfo.MergeFrom(other.RoleInfo);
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
			if (num != 10)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
				continue;
			}
			if (roleInfo_ == null)
			{
				RoleInfo = new AbyssRoleInfo();
			}
			input.ReadMessage((IMessage)(object)RoleInfo);
		}
	}
}
