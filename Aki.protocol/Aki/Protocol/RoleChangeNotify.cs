using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.RoleChangeNotify)]
public sealed class RoleChangeNotify : IMessage<RoleChangeNotify>, IMessage, IEquatable<RoleChangeNotify>, IDeepCloneable<RoleChangeNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int SourceRoleIdFieldNumber = 11;

	private int sourceRoleId_;

	public const int RoleInfoFieldNumber = 5;

	private roleInfo roleInfo_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int SourceRoleId
	{
		get
		{
			return sourceRoleId_;
		}
		set
		{
			sourceRoleId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public roleInfo RoleInfo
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

	public static RoleChangeNotify Create()
	{
		return new RoleChangeNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleChangeNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleChangeNotify(RoleChangeNotify other)
		: this()
	{
		sourceRoleId_ = other.sourceRoleId_;
		roleInfo_ = ((other.roleInfo_ != null) ? other.roleInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleChangeNotify Clone()
	{
		return new RoleChangeNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RoleChangeNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RoleChangeNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (SourceRoleId != other.SourceRoleId)
		{
			return false;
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
		if (SourceRoleId != 0)
		{
			num ^= SourceRoleId.GetHashCode();
		}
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
			output.WriteRawTag((byte)42);
			output.WriteMessage((IMessage)(object)RoleInfo);
		}
		if (SourceRoleId != 0)
		{
			output.WriteRawTag((byte)88);
			output.WriteInt32(SourceRoleId);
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
		if (SourceRoleId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SourceRoleId);
		}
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
	public void MergeFrom(RoleChangeNotify other)
	{
		if (other == null)
		{
			return;
		}
		if (other.SourceRoleId != 0)
		{
			SourceRoleId = other.SourceRoleId;
		}
		if (other.roleInfo_ != null)
		{
			if (roleInfo_ == null)
			{
				RoleInfo = new roleInfo();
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
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
				break;
			case 42u:
				if (roleInfo_ == null)
				{
					RoleInfo = new roleInfo();
				}
				input.ReadMessage((IMessage)(object)RoleInfo);
				break;
			case 88u:
				SourceRoleId = input.ReadInt32();
				break;
			}
		}
	}
}
