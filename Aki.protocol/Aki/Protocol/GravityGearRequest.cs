using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.GravityGearRequest)]
public sealed class GravityGearRequest : IMessage<GravityGearRequest>, IMessage, IEquatable<GravityGearRequest>, IDeepCloneable<GravityGearRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int EntityConfIdFieldNumber = 14;

	private int entityConfId_;

	public const int GravityGearOperateFieldNumber = 2;

	private GravityGearOperate gravityGearOperate_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int EntityConfId
	{
		get
		{
			return entityConfId_;
		}
		set
		{
			entityConfId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GravityGearOperate GravityGearOperate
	{
		get
		{
			return gravityGearOperate_;
		}
		set
		{
			gravityGearOperate_ = value;
		}
	}

	public static GravityGearRequest Create()
	{
		return new GravityGearRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GravityGearRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GravityGearRequest(GravityGearRequest other)
		: this()
	{
		entityConfId_ = other.entityConfId_;
		gravityGearOperate_ = other.gravityGearOperate_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GravityGearRequest Clone()
	{
		return new GravityGearRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as GravityGearRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(GravityGearRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (EntityConfId != other.EntityConfId)
		{
			return false;
		}
		if (GravityGearOperate != other.GravityGearOperate)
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
		if (EntityConfId != 0)
		{
			num ^= EntityConfId.GetHashCode();
		}
		if (GravityGearOperate != GravityGearOperate.InActive)
		{
			num ^= GravityGearOperate.GetHashCode();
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
		if (GravityGearOperate != GravityGearOperate.InActive)
		{
			output.WriteRawTag((byte)16);
			output.WriteEnum((int)GravityGearOperate);
		}
		if (EntityConfId != 0)
		{
			output.WriteRawTag((byte)112);
			output.WriteInt32(EntityConfId);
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
		if (EntityConfId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EntityConfId);
		}
		if (GravityGearOperate != GravityGearOperate.InActive)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)GravityGearOperate);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(GravityGearRequest other)
	{
		if (other != null)
		{
			if (other.EntityConfId != 0)
			{
				EntityConfId = other.EntityConfId;
			}
			if (other.GravityGearOperate != GravityGearOperate.InActive)
			{
				GravityGearOperate = other.GravityGearOperate;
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
			case 16u:
				GravityGearOperate = (GravityGearOperate)input.ReadEnum();
				break;
			case 112u:
				EntityConfId = input.ReadInt32();
				break;
			}
		}
	}
}
