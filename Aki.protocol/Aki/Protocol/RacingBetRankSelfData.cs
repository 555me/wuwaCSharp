using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class RacingBetRankSelfData : IMessage<RacingBetRankSelfData>, IMessage, IEquatable<RacingBetRankSelfData>, IDeepCloneable<RacingBetRankSelfData>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int HeadIconFieldNumber = 1;

	private int headIcon_;

	public const int NameFieldNumber = 2;

	private string name_ = "";

	public const int CashFieldNumber = 3;

	private int cash_;

	public const int HitNumFieldNumber = 4;

	private int hitNum_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int HeadIcon
	{
		get
		{
			return headIcon_;
		}
		set
		{
			headIcon_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string Name
	{
		get
		{
			return name_;
		}
		set
		{
			name_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Cash
	{
		get
		{
			return cash_;
		}
		set
		{
			cash_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int HitNum
	{
		get
		{
			return hitNum_;
		}
		set
		{
			hitNum_ = value;
		}
	}

	public static RacingBetRankSelfData Create()
	{
		return new RacingBetRankSelfData();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RacingBetRankSelfData()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RacingBetRankSelfData(RacingBetRankSelfData other)
		: this()
	{
		headIcon_ = other.headIcon_;
		name_ = other.name_;
		cash_ = other.cash_;
		hitNum_ = other.hitNum_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RacingBetRankSelfData Clone()
	{
		return new RacingBetRankSelfData(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RacingBetRankSelfData);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RacingBetRankSelfData other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (HeadIcon != other.HeadIcon)
		{
			return false;
		}
		if (Name != other.Name)
		{
			return false;
		}
		if (Cash != other.Cash)
		{
			return false;
		}
		if (HitNum != other.HitNum)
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
		if (HeadIcon != 0)
		{
			num ^= HeadIcon.GetHashCode();
		}
		if (Name.Length != 0)
		{
			num ^= Name.GetHashCode();
		}
		if (Cash != 0)
		{
			num ^= Cash.GetHashCode();
		}
		if (HitNum != 0)
		{
			num ^= HitNum.GetHashCode();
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
		if (HeadIcon != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(HeadIcon);
		}
		if (Name.Length != 0)
		{
			output.WriteRawTag((byte)18);
			output.WriteString(Name);
		}
		if (Cash != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(Cash);
		}
		if (HitNum != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(HitNum);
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
		if (HeadIcon != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(HeadIcon);
		}
		if (Name.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Name);
		}
		if (Cash != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Cash);
		}
		if (HitNum != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(HitNum);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RacingBetRankSelfData other)
	{
		if (other != null)
		{
			if (other.HeadIcon != 0)
			{
				HeadIcon = other.HeadIcon;
			}
			if (other.Name.Length != 0)
			{
				Name = other.Name;
			}
			if (other.Cash != 0)
			{
				Cash = other.Cash;
			}
			if (other.HitNum != 0)
			{
				HitNum = other.HitNum;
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
				HeadIcon = input.ReadInt32();
				break;
			case 18u:
				Name = input.ReadString();
				break;
			case 24u:
				Cash = input.ReadInt32();
				break;
			case 32u:
				HitNum = input.ReadInt32();
				break;
			}
		}
	}
}
