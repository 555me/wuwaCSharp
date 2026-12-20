using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.RacingBetsBulletScreenRequest)]
public sealed class RacingBetsBulletScreenRequest : IMessage<RacingBetsBulletScreenRequest>, IMessage, IEquatable<RacingBetsBulletScreenRequest>, IDeepCloneable<RacingBetsBulletScreenRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ActivityIdFieldNumber = 14;

	private int activityId_;

	public const int LegMatchIdFieldNumber = 12;

	private int legMatchId_;

	public const int BulletScreenIdFieldNumber = 1;

	private int bulletScreenId_;

	public const int ActionIndexFieldNumber = 9;

	private int actionIndex_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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
	public int LegMatchId
	{
		get
		{
			return legMatchId_;
		}
		set
		{
			legMatchId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int BulletScreenId
	{
		get
		{
			return bulletScreenId_;
		}
		set
		{
			bulletScreenId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ActionIndex
	{
		get
		{
			return actionIndex_;
		}
		set
		{
			actionIndex_ = value;
		}
	}

	public static RacingBetsBulletScreenRequest Create()
	{
		return new RacingBetsBulletScreenRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RacingBetsBulletScreenRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RacingBetsBulletScreenRequest(RacingBetsBulletScreenRequest other)
		: this()
	{
		activityId_ = other.activityId_;
		legMatchId_ = other.legMatchId_;
		bulletScreenId_ = other.bulletScreenId_;
		actionIndex_ = other.actionIndex_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RacingBetsBulletScreenRequest Clone()
	{
		return new RacingBetsBulletScreenRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RacingBetsBulletScreenRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RacingBetsBulletScreenRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ActivityId != other.ActivityId)
		{
			return false;
		}
		if (LegMatchId != other.LegMatchId)
		{
			return false;
		}
		if (BulletScreenId != other.BulletScreenId)
		{
			return false;
		}
		if (ActionIndex != other.ActionIndex)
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
		if (ActivityId != 0)
		{
			num ^= ActivityId.GetHashCode();
		}
		if (LegMatchId != 0)
		{
			num ^= LegMatchId.GetHashCode();
		}
		if (BulletScreenId != 0)
		{
			num ^= BulletScreenId.GetHashCode();
		}
		if (ActionIndex != 0)
		{
			num ^= ActionIndex.GetHashCode();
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
		if (BulletScreenId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(BulletScreenId);
		}
		if (ActionIndex != 0)
		{
			output.WriteRawTag((byte)72);
			output.WriteInt32(ActionIndex);
		}
		if (LegMatchId != 0)
		{
			output.WriteRawTag((byte)96);
			output.WriteInt32(LegMatchId);
		}
		if (ActivityId != 0)
		{
			output.WriteRawTag((byte)112);
			output.WriteInt32(ActivityId);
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
		if (ActivityId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ActivityId);
		}
		if (LegMatchId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LegMatchId);
		}
		if (BulletScreenId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BulletScreenId);
		}
		if (ActionIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ActionIndex);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RacingBetsBulletScreenRequest other)
	{
		if (other != null)
		{
			if (other.ActivityId != 0)
			{
				ActivityId = other.ActivityId;
			}
			if (other.LegMatchId != 0)
			{
				LegMatchId = other.LegMatchId;
			}
			if (other.BulletScreenId != 0)
			{
				BulletScreenId = other.BulletScreenId;
			}
			if (other.ActionIndex != 0)
			{
				ActionIndex = other.ActionIndex;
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
				BulletScreenId = input.ReadInt32();
				break;
			case 72u:
				ActionIndex = input.ReadInt32();
				break;
			case 96u:
				LegMatchId = input.ReadInt32();
				break;
			case 112u:
				ActivityId = input.ReadInt32();
				break;
			}
		}
	}
}
