using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.PassiveSkillAddPush)]
public sealed class PassiveSkillAddPush : IMessage<PassiveSkillAddPush>, IMessage, IEquatable<PassiveSkillAddPush>, IDeepCloneable<PassiveSkillAddPush>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int PassiveSkillIdFieldNumber = 13;

	private long passiveSkillId_;

	public const int TargetEntityIdFieldNumber = 8;

	private long targetEntityId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long PassiveSkillId
	{
		get
		{
			return passiveSkillId_;
		}
		set
		{
			passiveSkillId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long TargetEntityId
	{
		get
		{
			return targetEntityId_;
		}
		set
		{
			targetEntityId_ = value;
		}
	}

	public static PassiveSkillAddPush Create()
	{
		return new PassiveSkillAddPush();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PassiveSkillAddPush()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PassiveSkillAddPush(PassiveSkillAddPush other)
		: this()
	{
		passiveSkillId_ = other.passiveSkillId_;
		targetEntityId_ = other.targetEntityId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PassiveSkillAddPush Clone()
	{
		return new PassiveSkillAddPush(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PassiveSkillAddPush);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PassiveSkillAddPush other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (PassiveSkillId != other.PassiveSkillId)
		{
			return false;
		}
		if (TargetEntityId != other.TargetEntityId)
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
		if (PassiveSkillId != 0L)
		{
			num ^= PassiveSkillId.GetHashCode();
		}
		if (TargetEntityId != 0L)
		{
			num ^= TargetEntityId.GetHashCode();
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
		if (TargetEntityId != 0L)
		{
			output.WriteRawTag((byte)64);
			output.WriteInt64(TargetEntityId);
		}
		if (PassiveSkillId != 0L)
		{
			output.WriteRawTag((byte)104);
			output.WriteInt64(PassiveSkillId);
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
		if (PassiveSkillId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(PassiveSkillId);
		}
		if (TargetEntityId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(TargetEntityId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PassiveSkillAddPush other)
	{
		if (other != null)
		{
			if (other.PassiveSkillId != 0L)
			{
				PassiveSkillId = other.PassiveSkillId;
			}
			if (other.TargetEntityId != 0L)
			{
				TargetEntityId = other.TargetEntityId;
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
			case 64u:
				TargetEntityId = input.ReadInt64();
				break;
			case 104u:
				PassiveSkillId = input.ReadInt64();
				break;
			}
		}
	}
}
