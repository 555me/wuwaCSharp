using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.AccessPasserbyNpcSpawnerRequest)]
public sealed class AccessPasserbyNpcSpawnerRequest : IMessage<AccessPasserbyNpcSpawnerRequest>, IMessage, IEquatable<AccessPasserbyNpcSpawnerRequest>, IDeepCloneable<AccessPasserbyNpcSpawnerRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int EntityIdFieldNumber = 5;

	private long entityId_;

	public const int SplineConfigIdFieldNumber = 11;

	private int splineConfigId_;

	public const int IsSplneNotValidFieldNumber = 8;

	private bool isSplneNotValid_;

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
	public int SplineConfigId
	{
		get
		{
			return splineConfigId_;
		}
		set
		{
			splineConfigId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsSplneNotValid
	{
		get
		{
			return isSplneNotValid_;
		}
		set
		{
			isSplneNotValid_ = value;
		}
	}

	public static AccessPasserbyNpcSpawnerRequest Create()
	{
		return new AccessPasserbyNpcSpawnerRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AccessPasserbyNpcSpawnerRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AccessPasserbyNpcSpawnerRequest(AccessPasserbyNpcSpawnerRequest other)
		: this()
	{
		entityId_ = other.entityId_;
		splineConfigId_ = other.splineConfigId_;
		isSplneNotValid_ = other.isSplneNotValid_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AccessPasserbyNpcSpawnerRequest Clone()
	{
		return new AccessPasserbyNpcSpawnerRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as AccessPasserbyNpcSpawnerRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(AccessPasserbyNpcSpawnerRequest other)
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
		if (SplineConfigId != other.SplineConfigId)
		{
			return false;
		}
		if (IsSplneNotValid != other.IsSplneNotValid)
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
		if (SplineConfigId != 0)
		{
			num ^= SplineConfigId.GetHashCode();
		}
		if (IsSplneNotValid)
		{
			num ^= IsSplneNotValid.GetHashCode();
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
		if (EntityId != 0L)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt64(EntityId);
		}
		if (IsSplneNotValid)
		{
			output.WriteRawTag((byte)64);
			output.WriteBool(IsSplneNotValid);
		}
		if (SplineConfigId != 0)
		{
			output.WriteRawTag((byte)88);
			output.WriteInt32(SplineConfigId);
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
		if (SplineConfigId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SplineConfigId);
		}
		if (IsSplneNotValid)
		{
			num += 2;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(AccessPasserbyNpcSpawnerRequest other)
	{
		if (other != null)
		{
			if (other.EntityId != 0L)
			{
				EntityId = other.EntityId;
			}
			if (other.SplineConfigId != 0)
			{
				SplineConfigId = other.SplineConfigId;
			}
			if (other.IsSplneNotValid)
			{
				IsSplneNotValid = other.IsSplneNotValid;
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
			case 40u:
				EntityId = input.ReadInt64();
				break;
			case 64u:
				IsSplneNotValid = input.ReadBool();
				break;
			case 88u:
				SplineConfigId = input.ReadInt32();
				break;
			}
		}
	}
}
