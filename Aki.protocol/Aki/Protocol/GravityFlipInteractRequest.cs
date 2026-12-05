using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.GravityFlipInteractRequest)]
public sealed class GravityFlipInteractRequest : IMessage<GravityFlipInteractRequest>, IMessage, IEquatable<GravityFlipInteractRequest>, IDeepCloneable<GravityFlipInteractRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int GravityFlipEntityIdFieldNumber = 9;

	private long gravityFlipEntityId_;

	public const int TargetGravityFlipTypeFieldNumber = 13;

	private GravityFlipType targetGravityFlipType_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long GravityFlipEntityId
	{
		get
		{
			return gravityFlipEntityId_;
		}
		set
		{
			gravityFlipEntityId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GravityFlipType TargetGravityFlipType
	{
		get
		{
			return targetGravityFlipType_;
		}
		set
		{
			targetGravityFlipType_ = value;
		}
	}

	public static GravityFlipInteractRequest Create()
	{
		return new GravityFlipInteractRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GravityFlipInteractRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GravityFlipInteractRequest(GravityFlipInteractRequest other)
		: this()
	{
		gravityFlipEntityId_ = other.gravityFlipEntityId_;
		targetGravityFlipType_ = other.targetGravityFlipType_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GravityFlipInteractRequest Clone()
	{
		return new GravityFlipInteractRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as GravityFlipInteractRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(GravityFlipInteractRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (GravityFlipEntityId != other.GravityFlipEntityId)
		{
			return false;
		}
		if (TargetGravityFlipType != other.TargetGravityFlipType)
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
		if (GravityFlipEntityId != 0L)
		{
			num ^= GravityFlipEntityId.GetHashCode();
		}
		if (TargetGravityFlipType != GravityFlipType.GravityUp)
		{
			num ^= TargetGravityFlipType.GetHashCode();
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
		if (GravityFlipEntityId != 0L)
		{
			output.WriteRawTag((byte)72);
			output.WriteInt64(GravityFlipEntityId);
		}
		if (TargetGravityFlipType != GravityFlipType.GravityUp)
		{
			output.WriteRawTag((byte)104);
			output.WriteEnum((int)TargetGravityFlipType);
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
		if (GravityFlipEntityId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(GravityFlipEntityId);
		}
		if (TargetGravityFlipType != GravityFlipType.GravityUp)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)TargetGravityFlipType);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(GravityFlipInteractRequest other)
	{
		if (other != null)
		{
			if (other.GravityFlipEntityId != 0L)
			{
				GravityFlipEntityId = other.GravityFlipEntityId;
			}
			if (other.TargetGravityFlipType != GravityFlipType.GravityUp)
			{
				TargetGravityFlipType = other.TargetGravityFlipType;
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
			case 72u:
				GravityFlipEntityId = input.ReadInt64();
				break;
			case 104u:
				TargetGravityFlipType = (GravityFlipType)input.ReadEnum();
				break;
			}
		}
	}
}
