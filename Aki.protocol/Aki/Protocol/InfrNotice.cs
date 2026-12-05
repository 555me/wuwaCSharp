using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class InfrNotice : IMessage<InfrNotice>, IMessage, IEquatable<InfrNotice>, IDeepCloneable<InfrNotice>, IBufferMessage
{
	private static readonly MessageParser<InfrNotice> _parser = new MessageParser<InfrNotice>((Func<InfrNotice>)(() => new InfrNotice()));

	private UnknownFieldSet _unknownFields;

	public const int RoadIdFieldNumber = 1;

	private int roadId_;

	public const int PasserIdFieldNumber = 2;

	private int passerId_;

	public const int GiftCountFieldNumber = 3;

	private int giftCount_;

	public const int CreateTimeFieldNumber = 4;

	private long createTime_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<InfrNotice> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int RoadId
	{
		get
		{
			return roadId_;
		}
		set
		{
			roadId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int PasserId
	{
		get
		{
			return passerId_;
		}
		set
		{
			passerId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int GiftCount
	{
		get
		{
			return giftCount_;
		}
		set
		{
			giftCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long CreateTime
	{
		get
		{
			return createTime_;
		}
		set
		{
			createTime_ = value;
		}
	}

	public static InfrNotice Create()
	{
		return new InfrNotice();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public InfrNotice()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public InfrNotice(InfrNotice other)
		: this()
	{
		roadId_ = other.roadId_;
		passerId_ = other.passerId_;
		giftCount_ = other.giftCount_;
		createTime_ = other.createTime_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public InfrNotice Clone()
	{
		return new InfrNotice(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as InfrNotice);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(InfrNotice other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (RoadId != other.RoadId)
		{
			return false;
		}
		if (PasserId != other.PasserId)
		{
			return false;
		}
		if (GiftCount != other.GiftCount)
		{
			return false;
		}
		if (CreateTime != other.CreateTime)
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
		if (RoadId != 0)
		{
			num ^= RoadId.GetHashCode();
		}
		if (PasserId != 0)
		{
			num ^= PasserId.GetHashCode();
		}
		if (GiftCount != 0)
		{
			num ^= GiftCount.GetHashCode();
		}
		if (CreateTime != 0L)
		{
			num ^= CreateTime.GetHashCode();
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
		if (RoadId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(RoadId);
		}
		if (PasserId != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(PasserId);
		}
		if (GiftCount != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(GiftCount);
		}
		if (CreateTime != 0L)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt64(CreateTime);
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
		if (RoadId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RoadId);
		}
		if (PasserId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PasserId);
		}
		if (GiftCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GiftCount);
		}
		if (CreateTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(CreateTime);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(InfrNotice other)
	{
		if (other != null)
		{
			if (other.RoadId != 0)
			{
				RoadId = other.RoadId;
			}
			if (other.PasserId != 0)
			{
				PasserId = other.PasserId;
			}
			if (other.GiftCount != 0)
			{
				GiftCount = other.GiftCount;
			}
			if (other.CreateTime != 0L)
			{
				CreateTime = other.CreateTime;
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
				RoadId = input.ReadInt32();
				break;
			case 16u:
				PasserId = input.ReadInt32();
				break;
			case 24u:
				GiftCount = input.ReadInt32();
				break;
			case 32u:
				CreateTime = input.ReadInt64();
				break;
			}
		}
	}
}
