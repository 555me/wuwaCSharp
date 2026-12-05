using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class RandomSummonRequestInfo : IMessage<RandomSummonRequestInfo>, IMessage, IEquatable<RandomSummonRequestInfo>, IDeepCloneable<RandomSummonRequestInfo>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int SkillIdFieldNumber = 1;

	private int skillId_;

	public const int SummonIndexFieldNumber = 2;

	private int summonIndex_;

	public const int PosFieldNumber = 3;

	private Vector pos_;

	public const int RotFieldNumber = 4;

	private Rotator rot_;

	public const int IsVisibleFieldNumber = 5;

	private bool isVisible_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int SkillId
	{
		get
		{
			return skillId_;
		}
		set
		{
			skillId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int SummonIndex
	{
		get
		{
			return summonIndex_;
		}
		set
		{
			summonIndex_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Vector Pos
	{
		get
		{
			return pos_;
		}
		set
		{
			pos_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Rotator Rot
	{
		get
		{
			return rot_;
		}
		set
		{
			rot_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsVisible
	{
		get
		{
			return isVisible_;
		}
		set
		{
			isVisible_ = value;
		}
	}

	public static RandomSummonRequestInfo Create()
	{
		return new RandomSummonRequestInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RandomSummonRequestInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RandomSummonRequestInfo(RandomSummonRequestInfo other)
		: this()
	{
		skillId_ = other.skillId_;
		summonIndex_ = other.summonIndex_;
		pos_ = ((other.pos_ != null) ? other.pos_.Clone() : null);
		rot_ = ((other.rot_ != null) ? other.rot_.Clone() : null);
		isVisible_ = other.isVisible_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RandomSummonRequestInfo Clone()
	{
		return new RandomSummonRequestInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RandomSummonRequestInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RandomSummonRequestInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (SkillId != other.SkillId)
		{
			return false;
		}
		if (SummonIndex != other.SummonIndex)
		{
			return false;
		}
		if (!object.Equals(Pos, other.Pos))
		{
			return false;
		}
		if (!object.Equals(Rot, other.Rot))
		{
			return false;
		}
		if (IsVisible != other.IsVisible)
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
		if (SkillId != 0)
		{
			num ^= SkillId.GetHashCode();
		}
		if (SummonIndex != 0)
		{
			num ^= SummonIndex.GetHashCode();
		}
		if (pos_ != null)
		{
			num ^= Pos.GetHashCode();
		}
		if (rot_ != null)
		{
			num ^= Rot.GetHashCode();
		}
		if (IsVisible)
		{
			num ^= IsVisible.GetHashCode();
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
		if (SkillId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(SkillId);
		}
		if (SummonIndex != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(SummonIndex);
		}
		if (pos_ != null)
		{
			output.WriteRawTag((byte)26);
			output.WriteMessage((IMessage)(object)Pos);
		}
		if (rot_ != null)
		{
			output.WriteRawTag((byte)34);
			output.WriteMessage((IMessage)(object)Rot);
		}
		if (IsVisible)
		{
			output.WriteRawTag((byte)40);
			output.WriteBool(IsVisible);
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
		if (SkillId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SkillId);
		}
		if (SummonIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SummonIndex);
		}
		if (pos_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Pos);
		}
		if (rot_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Rot);
		}
		if (IsVisible)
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
	public void MergeFrom(RandomSummonRequestInfo other)
	{
		if (other == null)
		{
			return;
		}
		if (other.SkillId != 0)
		{
			SkillId = other.SkillId;
		}
		if (other.SummonIndex != 0)
		{
			SummonIndex = other.SummonIndex;
		}
		if (other.pos_ != null)
		{
			if (pos_ == null)
			{
				Pos = new Vector();
			}
			Pos.MergeFrom(other.Pos);
		}
		if (other.rot_ != null)
		{
			if (rot_ == null)
			{
				Rot = new Rotator();
			}
			Rot.MergeFrom(other.Rot);
		}
		if (other.IsVisible)
		{
			IsVisible = other.IsVisible;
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
			case 8u:
				SkillId = input.ReadInt32();
				break;
			case 16u:
				SummonIndex = input.ReadInt32();
				break;
			case 26u:
				if (pos_ == null)
				{
					Pos = new Vector();
				}
				input.ReadMessage((IMessage)(object)Pos);
				break;
			case 34u:
				if (rot_ == null)
				{
					Rot = new Rotator();
				}
				input.ReadMessage((IMessage)(object)Rot);
				break;
			case 40u:
				IsVisible = input.ReadBool();
				break;
			}
		}
	}
}
