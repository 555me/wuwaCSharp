using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class HonamiStoryEnterCtx : IMessage<HonamiStoryEnterCtx>, IMessage, IEquatable<HonamiStoryEnterCtx>, IDeepCloneable<HonamiStoryEnterCtx>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int IsUpTowerFieldNumber = 1;

	private bool isUpTower_;

	public const int DangerLevelFieldNumber = 2;

	private int dangerLevel_;

	public const int ActivityIdFieldNumber = 3;

	private int activityId_;

	public const int BuySafeLeaveFieldNumber = 4;

	private bool buySafeLeave_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsUpTower
	{
		get
		{
			return isUpTower_;
		}
		set
		{
			isUpTower_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int DangerLevel
	{
		get
		{
			return dangerLevel_;
		}
		set
		{
			dangerLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ActivityId
	{
		get
		{
			return activityId_;
		}
		set
		{
			activityId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool BuySafeLeave
	{
		get
		{
			return buySafeLeave_;
		}
		set
		{
			buySafeLeave_ = value;
		}
	}

	public static HonamiStoryEnterCtx Create()
	{
		return new HonamiStoryEnterCtx();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HonamiStoryEnterCtx()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HonamiStoryEnterCtx(HonamiStoryEnterCtx other)
		: this()
	{
		isUpTower_ = other.isUpTower_;
		dangerLevel_ = other.dangerLevel_;
		activityId_ = other.activityId_;
		buySafeLeave_ = other.buySafeLeave_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HonamiStoryEnterCtx Clone()
	{
		return new HonamiStoryEnterCtx(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as HonamiStoryEnterCtx);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(HonamiStoryEnterCtx other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (IsUpTower != other.IsUpTower)
		{
			return false;
		}
		if (DangerLevel != other.DangerLevel)
		{
			return false;
		}
		if (ActivityId != other.ActivityId)
		{
			return false;
		}
		if (BuySafeLeave != other.BuySafeLeave)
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
		if (IsUpTower)
		{
			num ^= IsUpTower.GetHashCode();
		}
		if (DangerLevel != 0)
		{
			num ^= DangerLevel.GetHashCode();
		}
		if (ActivityId != 0)
		{
			num ^= ActivityId.GetHashCode();
		}
		if (BuySafeLeave)
		{
			num ^= BuySafeLeave.GetHashCode();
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
		if (IsUpTower)
		{
			output.WriteRawTag((byte)8);
			output.WriteBool(IsUpTower);
		}
		if (DangerLevel != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(DangerLevel);
		}
		if (ActivityId != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(ActivityId);
		}
		if (BuySafeLeave)
		{
			output.WriteRawTag((byte)32);
			output.WriteBool(BuySafeLeave);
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
		if (IsUpTower)
		{
			num += 2;
		}
		if (DangerLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DangerLevel);
		}
		if (ActivityId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ActivityId);
		}
		if (BuySafeLeave)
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
	public void MergeFrom(HonamiStoryEnterCtx other)
	{
		if (other != null)
		{
			if (other.IsUpTower)
			{
				IsUpTower = other.IsUpTower;
			}
			if (other.DangerLevel != 0)
			{
				DangerLevel = other.DangerLevel;
			}
			if (other.ActivityId != 0)
			{
				ActivityId = other.ActivityId;
			}
			if (other.BuySafeLeave)
			{
				BuySafeLeave = other.BuySafeLeave;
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
				IsUpTower = input.ReadBool();
				break;
			case 16u:
				DangerLevel = input.ReadInt32();
				break;
			case 24u:
				ActivityId = input.ReadInt32();
				break;
			case 32u:
				BuySafeLeave = input.ReadBool();
				break;
			}
		}
	}
}
