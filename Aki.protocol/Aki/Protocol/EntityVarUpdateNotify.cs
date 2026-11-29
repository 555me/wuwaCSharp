using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.EntityVarUpdateNotify)]
public sealed class EntityVarUpdateNotify : IMessage<EntityVarUpdateNotify>, IMessage, IEquatable<EntityVarUpdateNotify>, IDeepCloneable<EntityVarUpdateNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int EntityIdFieldNumber = 11;

	private long entityId_;

	public const int VarNameFieldNumber = 9;

	private string varName_ = "";

	public const int VarDefineFieldNumber = 8;

	private VarDefinePb varDefine_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long EntityId
	{
		get
		{
			return entityId_;
		}
		set
		{
			entityId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string VarName
	{
		get
		{
			return varName_;
		}
		set
		{
			varName_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public VarDefinePb VarDefine
	{
		get
		{
			return varDefine_;
		}
		set
		{
			varDefine_ = value;
		}
	}

	public static EntityVarUpdateNotify Create()
	{
		return new EntityVarUpdateNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EntityVarUpdateNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EntityVarUpdateNotify(EntityVarUpdateNotify other)
		: this()
	{
		entityId_ = other.entityId_;
		varName_ = other.varName_;
		varDefine_ = ((other.varDefine_ != null) ? other.varDefine_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EntityVarUpdateNotify Clone()
	{
		return new EntityVarUpdateNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as EntityVarUpdateNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(EntityVarUpdateNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (EntityId != other.EntityId)
		{
			return false;
		}
		if (VarName != other.VarName)
		{
			return false;
		}
		if (!object.Equals(VarDefine, other.VarDefine))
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
		if (EntityId != 0L)
		{
			num ^= EntityId.GetHashCode();
		}
		if (VarName.Length != 0)
		{
			num ^= VarName.GetHashCode();
		}
		if (varDefine_ != null)
		{
			num ^= VarDefine.GetHashCode();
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
		if (varDefine_ != null)
		{
			output.WriteRawTag((byte)66);
			output.WriteMessage((IMessage)(object)VarDefine);
		}
		if (VarName.Length != 0)
		{
			output.WriteRawTag((byte)74);
			output.WriteString(VarName);
		}
		if (EntityId != 0L)
		{
			output.WriteRawTag((byte)88);
			output.WriteInt64(EntityId);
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
		if (EntityId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(EntityId);
		}
		if (VarName.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(VarName);
		}
		if (varDefine_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)VarDefine);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(EntityVarUpdateNotify other)
	{
		if (other == null)
		{
			return;
		}
		if (other.EntityId != 0L)
		{
			EntityId = other.EntityId;
		}
		if (other.VarName.Length != 0)
		{
			VarName = other.VarName;
		}
		if (other.varDefine_ != null)
		{
			if (varDefine_ == null)
			{
				VarDefine = new VarDefinePb();
			}
			VarDefine.MergeFrom(other.VarDefine);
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
			case 66u:
				if (varDefine_ == null)
				{
					VarDefine = new VarDefinePb();
				}
				input.ReadMessage((IMessage)(object)VarDefine);
				break;
			case 74u:
				VarName = input.ReadString();
				break;
			case 88u:
				EntityId = input.ReadInt64();
				break;
			}
		}
	}
}
