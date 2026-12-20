using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.MechaMoveStatPush)]
public sealed class MechaMoveStatPush : IMessage<MechaMoveStatPush>, IMessage, IEquatable<MechaMoveStatPush>, IDeepCloneable<MechaMoveStatPush>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ModelIdFieldNumber = 8;

	private int modelId_;

	public const int FlyDistanceFieldNumber = 1;

	private int flyDistance_;

	public const int HoverDistanceFieldNumber = 13;

	private int hoverDistance_;

	public const int LiftHeightFieldNumber = 11;

	private int liftHeight_;

	public const int DiveDepthFieldNumber = 14;

	private int diveDepth_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ModelId
	{
		get
		{
			return modelId_;
		}
		set
		{
			modelId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int FlyDistance
	{
		get
		{
			return flyDistance_;
		}
		set
		{
			flyDistance_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int HoverDistance
	{
		get
		{
			return hoverDistance_;
		}
		set
		{
			hoverDistance_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int LiftHeight
	{
		get
		{
			return liftHeight_;
		}
		set
		{
			liftHeight_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int DiveDepth
	{
		get
		{
			return diveDepth_;
		}
		set
		{
			diveDepth_ = value;
		}
	}

	public static MechaMoveStatPush Create()
	{
		return new MechaMoveStatPush();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MechaMoveStatPush()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MechaMoveStatPush(MechaMoveStatPush other)
		: this()
	{
		modelId_ = other.modelId_;
		flyDistance_ = other.flyDistance_;
		hoverDistance_ = other.hoverDistance_;
		liftHeight_ = other.liftHeight_;
		diveDepth_ = other.diveDepth_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MechaMoveStatPush Clone()
	{
		return new MechaMoveStatPush(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as MechaMoveStatPush);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MechaMoveStatPush other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ModelId != other.ModelId)
		{
			return false;
		}
		if (FlyDistance != other.FlyDistance)
		{
			return false;
		}
		if (HoverDistance != other.HoverDistance)
		{
			return false;
		}
		if (LiftHeight != other.LiftHeight)
		{
			return false;
		}
		if (DiveDepth != other.DiveDepth)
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
		if (ModelId != 0)
		{
			num ^= ModelId.GetHashCode();
		}
		if (FlyDistance != 0)
		{
			num ^= FlyDistance.GetHashCode();
		}
		if (HoverDistance != 0)
		{
			num ^= HoverDistance.GetHashCode();
		}
		if (LiftHeight != 0)
		{
			num ^= LiftHeight.GetHashCode();
		}
		if (DiveDepth != 0)
		{
			num ^= DiveDepth.GetHashCode();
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
		if (FlyDistance != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(FlyDistance);
		}
		if (ModelId != 0)
		{
			output.WriteRawTag((byte)64);
			output.WriteInt32(ModelId);
		}
		if (LiftHeight != 0)
		{
			output.WriteRawTag((byte)88);
			output.WriteInt32(LiftHeight);
		}
		if (HoverDistance != 0)
		{
			output.WriteRawTag((byte)104);
			output.WriteInt32(HoverDistance);
		}
		if (DiveDepth != 0)
		{
			output.WriteRawTag((byte)112);
			output.WriteInt32(DiveDepth);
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
		if (ModelId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ModelId);
		}
		if (FlyDistance != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FlyDistance);
		}
		if (HoverDistance != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(HoverDistance);
		}
		if (LiftHeight != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LiftHeight);
		}
		if (DiveDepth != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DiveDepth);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(MechaMoveStatPush other)
	{
		if (other != null)
		{
			if (other.ModelId != 0)
			{
				ModelId = other.ModelId;
			}
			if (other.FlyDistance != 0)
			{
				FlyDistance = other.FlyDistance;
			}
			if (other.HoverDistance != 0)
			{
				HoverDistance = other.HoverDistance;
			}
			if (other.LiftHeight != 0)
			{
				LiftHeight = other.LiftHeight;
			}
			if (other.DiveDepth != 0)
			{
				DiveDepth = other.DiveDepth;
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
				FlyDistance = input.ReadInt32();
				break;
			case 64u:
				ModelId = input.ReadInt32();
				break;
			case 88u:
				LiftHeight = input.ReadInt32();
				break;
			case 104u:
				HoverDistance = input.ReadInt32();
				break;
			case 112u:
				DiveDepth = input.ReadInt32();
				break;
			}
		}
	}
}
