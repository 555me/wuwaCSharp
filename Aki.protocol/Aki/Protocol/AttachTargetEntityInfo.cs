using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class AttachTargetEntityInfo : IMessage<AttachTargetEntityInfo>, IMessage, IEquatable<AttachTargetEntityInfo>, IDeepCloneable<AttachTargetEntityInfo>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int TargetConfigIdFieldNumber = 1;

	private int targetConfigId_;

	public const int ActorFieldNumber = 2;

	private string actor_ = "";

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int TargetConfigId
	{
		get
		{
			return targetConfigId_;
		}
		set
		{
			targetConfigId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string Actor
	{
		get
		{
			return actor_;
		}
		set
		{
			actor_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	public static AttachTargetEntityInfo Create()
	{
		return new AttachTargetEntityInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AttachTargetEntityInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AttachTargetEntityInfo(AttachTargetEntityInfo other)
		: this()
	{
		targetConfigId_ = other.targetConfigId_;
		actor_ = other.actor_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AttachTargetEntityInfo Clone()
	{
		return new AttachTargetEntityInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as AttachTargetEntityInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(AttachTargetEntityInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (TargetConfigId != other.TargetConfigId)
		{
			return false;
		}
		if (Actor != other.Actor)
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
		if (TargetConfigId != 0)
		{
			num ^= TargetConfigId.GetHashCode();
		}
		if (Actor.Length != 0)
		{
			num ^= Actor.GetHashCode();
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
		if (TargetConfigId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(TargetConfigId);
		}
		if (Actor.Length != 0)
		{
			output.WriteRawTag((byte)18);
			output.WriteString(Actor);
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
		if (TargetConfigId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TargetConfigId);
		}
		if (Actor.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Actor);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(AttachTargetEntityInfo other)
	{
		if (other != null)
		{
			if (other.TargetConfigId != 0)
			{
				TargetConfigId = other.TargetConfigId;
			}
			if (other.Actor.Length != 0)
			{
				Actor = other.Actor;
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
				TargetConfigId = input.ReadInt32();
				break;
			case 18u:
				Actor = input.ReadString();
				break;
			}
		}
	}
}
