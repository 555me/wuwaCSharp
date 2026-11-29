using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class GachaRecord : IMessage<GachaRecord>, IMessage, IEquatable<GachaRecord>, IDeepCloneable<GachaRecord>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int GachaRewardFieldNumber = 1;

	private GachaReward gachaReward_;

	public const int GachaTimeFieldNumber = 2;

	private long gachaTime_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GachaReward GachaReward
	{
		get
		{
			return gachaReward_;
		}
		set
		{
			gachaReward_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long GachaTime
	{
		get
		{
			return gachaTime_;
		}
		set
		{
			gachaTime_ = value;
		}
	}

	public static GachaRecord Create()
	{
		return new GachaRecord();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GachaRecord()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GachaRecord(GachaRecord other)
		: this()
	{
		gachaReward_ = ((other.gachaReward_ != null) ? other.gachaReward_.Clone() : null);
		gachaTime_ = other.gachaTime_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GachaRecord Clone()
	{
		return new GachaRecord(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as GachaRecord);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(GachaRecord other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(GachaReward, other.GachaReward))
		{
			return false;
		}
		if (GachaTime != other.GachaTime)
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
		if (gachaReward_ != null)
		{
			num ^= GachaReward.GetHashCode();
		}
		if (GachaTime != 0L)
		{
			num ^= GachaTime.GetHashCode();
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
		if (gachaReward_ != null)
		{
			output.WriteRawTag((byte)10);
			output.WriteMessage((IMessage)(object)GachaReward);
		}
		if (GachaTime != 0L)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt64(GachaTime);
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
		if (gachaReward_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)GachaReward);
		}
		if (GachaTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(GachaTime);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(GachaRecord other)
	{
		if (other == null)
		{
			return;
		}
		if (other.gachaReward_ != null)
		{
			if (gachaReward_ == null)
			{
				GachaReward = new GachaReward();
			}
			GachaReward.MergeFrom(other.GachaReward);
		}
		if (other.GachaTime != 0L)
		{
			GachaTime = other.GachaTime;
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
			case 10u:
				if (gachaReward_ == null)
				{
					GachaReward = new GachaReward();
				}
				input.ReadMessage((IMessage)(object)GachaReward);
				break;
			case 16u:
				GachaTime = input.ReadInt64();
				break;
			}
		}
	}
}
