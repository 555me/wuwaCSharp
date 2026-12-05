using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class DynamicAttachComponentPb : IMessage<DynamicAttachComponentPb>, IMessage, IEquatable<DynamicAttachComponentPb>, IDeepCloneable<DynamicAttachComponentPb>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int AttachTargetFieldNumber = 1;

	private int attachTarget_;

	public const int AttachActorFieldNumber = 2;

	private string attachActor_ = "";

	public const int RelatePosFieldNumber = 3;

	private Vector relatePos_;

	public const int RelateRotFieldNumber = 4;

	private Rotator relateRot_;

	public const int AttachPathFieldNumber = 5;

	private string attachPath_ = "";

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int AttachTarget
	{
		get
		{
			return attachTarget_;
		}
		set
		{
			attachTarget_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string AttachActor
	{
		get
		{
			return attachActor_;
		}
		set
		{
			attachActor_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Vector RelatePos
	{
		get
		{
			return relatePos_;
		}
		set
		{
			relatePos_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Rotator RelateRot
	{
		get
		{
			return relateRot_;
		}
		set
		{
			relateRot_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string AttachPath
	{
		get
		{
			return attachPath_;
		}
		set
		{
			attachPath_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	public static DynamicAttachComponentPb Create()
	{
		return new DynamicAttachComponentPb();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DynamicAttachComponentPb()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DynamicAttachComponentPb(DynamicAttachComponentPb other)
		: this()
	{
		attachTarget_ = other.attachTarget_;
		attachActor_ = other.attachActor_;
		relatePos_ = ((other.relatePos_ != null) ? other.relatePos_.Clone() : null);
		relateRot_ = ((other.relateRot_ != null) ? other.relateRot_.Clone() : null);
		attachPath_ = other.attachPath_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DynamicAttachComponentPb Clone()
	{
		return new DynamicAttachComponentPb(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as DynamicAttachComponentPb);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(DynamicAttachComponentPb other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (AttachTarget != other.AttachTarget)
		{
			return false;
		}
		if (AttachActor != other.AttachActor)
		{
			return false;
		}
		if (!object.Equals(RelatePos, other.RelatePos))
		{
			return false;
		}
		if (!object.Equals(RelateRot, other.RelateRot))
		{
			return false;
		}
		if (AttachPath != other.AttachPath)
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
		if (AttachTarget != 0)
		{
			num ^= AttachTarget.GetHashCode();
		}
		if (AttachActor.Length != 0)
		{
			num ^= AttachActor.GetHashCode();
		}
		if (relatePos_ != null)
		{
			num ^= RelatePos.GetHashCode();
		}
		if (relateRot_ != null)
		{
			num ^= RelateRot.GetHashCode();
		}
		if (AttachPath.Length != 0)
		{
			num ^= AttachPath.GetHashCode();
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
		if (AttachTarget != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(AttachTarget);
		}
		if (AttachActor.Length != 0)
		{
			output.WriteRawTag((byte)18);
			output.WriteString(AttachActor);
		}
		if (relatePos_ != null)
		{
			output.WriteRawTag((byte)26);
			output.WriteMessage((IMessage)(object)RelatePos);
		}
		if (relateRot_ != null)
		{
			output.WriteRawTag((byte)34);
			output.WriteMessage((IMessage)(object)RelateRot);
		}
		if (AttachPath.Length != 0)
		{
			output.WriteRawTag((byte)42);
			output.WriteString(AttachPath);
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
		if (AttachTarget != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AttachTarget);
		}
		if (AttachActor.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(AttachActor);
		}
		if (relatePos_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)RelatePos);
		}
		if (relateRot_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)RelateRot);
		}
		if (AttachPath.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(AttachPath);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(DynamicAttachComponentPb other)
	{
		if (other == null)
		{
			return;
		}
		if (other.AttachTarget != 0)
		{
			AttachTarget = other.AttachTarget;
		}
		if (other.AttachActor.Length != 0)
		{
			AttachActor = other.AttachActor;
		}
		if (other.relatePos_ != null)
		{
			if (relatePos_ == null)
			{
				RelatePos = new Vector();
			}
			RelatePos.MergeFrom(other.RelatePos);
		}
		if (other.relateRot_ != null)
		{
			if (relateRot_ == null)
			{
				RelateRot = new Rotator();
			}
			RelateRot.MergeFrom(other.RelateRot);
		}
		if (other.AttachPath.Length != 0)
		{
			AttachPath = other.AttachPath;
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
				AttachTarget = input.ReadInt32();
				break;
			case 18u:
				AttachActor = input.ReadString();
				break;
			case 26u:
				if (relatePos_ == null)
				{
					RelatePos = new Vector();
				}
				input.ReadMessage((IMessage)(object)RelatePos);
				break;
			case 34u:
				if (relateRot_ == null)
				{
					RelateRot = new Rotator();
				}
				input.ReadMessage((IMessage)(object)RelateRot);
				break;
			case 42u:
				AttachPath = input.ReadString();
				break;
			}
		}
	}
}
