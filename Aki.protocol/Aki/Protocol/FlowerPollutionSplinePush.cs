using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.FlowerPollutionSplinePush)]
public sealed class FlowerPollutionSplinePush : IMessage<FlowerPollutionSplinePush>, IMessage, IEquatable<FlowerPollutionSplinePush>, IDeepCloneable<FlowerPollutionSplinePush>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ManagerEntityIdFieldNumber = 2;

	private long managerEntityId_;

	public const int SplineConfigIdFieldNumber = 9;

	private int splineConfigId_;

	public const int IsRemovePollutionFieldNumber = 5;

	private bool isRemovePollution_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long ManagerEntityId
	{
		get
		{
			return managerEntityId_;
		}
		set
		{
			managerEntityId_ = value;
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
	public bool IsRemovePollution
	{
		get
		{
			return isRemovePollution_;
		}
		set
		{
			isRemovePollution_ = value;
		}
	}

	public static FlowerPollutionSplinePush Create()
	{
		return new FlowerPollutionSplinePush();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FlowerPollutionSplinePush()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FlowerPollutionSplinePush(FlowerPollutionSplinePush other)
		: this()
	{
		managerEntityId_ = other.managerEntityId_;
		splineConfigId_ = other.splineConfigId_;
		isRemovePollution_ = other.isRemovePollution_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FlowerPollutionSplinePush Clone()
	{
		return new FlowerPollutionSplinePush(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as FlowerPollutionSplinePush);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(FlowerPollutionSplinePush other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ManagerEntityId != other.ManagerEntityId)
		{
			return false;
		}
		if (SplineConfigId != other.SplineConfigId)
		{
			return false;
		}
		if (IsRemovePollution != other.IsRemovePollution)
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
		if (ManagerEntityId != 0L)
		{
			num ^= ManagerEntityId.GetHashCode();
		}
		if (SplineConfigId != 0)
		{
			num ^= SplineConfigId.GetHashCode();
		}
		if (IsRemovePollution)
		{
			num ^= IsRemovePollution.GetHashCode();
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
		if (ManagerEntityId != 0L)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt64(ManagerEntityId);
		}
		if (IsRemovePollution)
		{
			output.WriteRawTag((byte)40);
			output.WriteBool(IsRemovePollution);
		}
		if (SplineConfigId != 0)
		{
			output.WriteRawTag((byte)72);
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
		if (ManagerEntityId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(ManagerEntityId);
		}
		if (SplineConfigId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SplineConfigId);
		}
		if (IsRemovePollution)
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
	public void MergeFrom(FlowerPollutionSplinePush other)
	{
		if (other != null)
		{
			if (other.ManagerEntityId != 0L)
			{
				ManagerEntityId = other.ManagerEntityId;
			}
			if (other.SplineConfigId != 0)
			{
				SplineConfigId = other.SplineConfigId;
			}
			if (other.IsRemovePollution)
			{
				IsRemovePollution = other.IsRemovePollution;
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
				ManagerEntityId = input.ReadInt64();
				break;
			case 40u:
				IsRemovePollution = input.ReadBool();
				break;
			case 72u:
				SplineConfigId = input.ReadInt32();
				break;
			}
		}
	}
}
