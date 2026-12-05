using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class SummonRequestInfo : IMessage<SummonRequestInfo>, IMessage, IEquatable<SummonRequestInfo>, IDeepCloneable<SummonRequestInfo>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int SummonEntityIdFieldNumber = 1;

	private long summonEntityId_;

	public const int SkillIdFieldNumber = 2;

	private int skillId_;

	public const int SummonConfigIdFieldNumber = 3;

	private int summonConfigId_;

	public const int PosFieldNumber = 4;

	private Vector pos_;

	public const int RotFieldNumber = 5;

	private Rotator rot_;

	public const int IsVisibleFieldNumber = 6;

	private bool isVisible_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long SummonEntityId
	{
		get
		{
			return summonEntityId_;
		}
		set
		{
			summonEntityId_ = value;
		}
	}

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
	public int SummonConfigId
	{
		get
		{
			return summonConfigId_;
		}
		set
		{
			summonConfigId_ = value;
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

	public static SummonRequestInfo Create()
	{
		return new SummonRequestInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SummonRequestInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SummonRequestInfo(SummonRequestInfo other)
		: this()
	{
		summonEntityId_ = other.summonEntityId_;
		skillId_ = other.skillId_;
		summonConfigId_ = other.summonConfigId_;
		pos_ = ((other.pos_ != null) ? other.pos_.Clone() : null);
		rot_ = ((other.rot_ != null) ? other.rot_.Clone() : null);
		isVisible_ = other.isVisible_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SummonRequestInfo Clone()
	{
		return new SummonRequestInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as SummonRequestInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(SummonRequestInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (SummonEntityId != other.SummonEntityId)
		{
			return false;
		}
		if (SkillId != other.SkillId)
		{
			return false;
		}
		if (SummonConfigId != other.SummonConfigId)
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
		if (SummonEntityId != 0L)
		{
			num ^= SummonEntityId.GetHashCode();
		}
		if (SkillId != 0)
		{
			num ^= SkillId.GetHashCode();
		}
		if (SummonConfigId != 0)
		{
			num ^= SummonConfigId.GetHashCode();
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
		if (SummonEntityId != 0L)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt64(SummonEntityId);
		}
		if (SkillId != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(SkillId);
		}
		if (SummonConfigId != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(SummonConfigId);
		}
		if (pos_ != null)
		{
			output.WriteRawTag((byte)34);
			output.WriteMessage((IMessage)(object)Pos);
		}
		if (rot_ != null)
		{
			output.WriteRawTag((byte)42);
			output.WriteMessage((IMessage)(object)Rot);
		}
		if (IsVisible)
		{
			output.WriteRawTag((byte)48);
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
		if (SummonEntityId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(SummonEntityId);
		}
		if (SkillId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SkillId);
		}
		if (SummonConfigId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SummonConfigId);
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
	public void MergeFrom(SummonRequestInfo other)
	{
		if (other == null)
		{
			return;
		}
		if (other.SummonEntityId != 0L)
		{
			SummonEntityId = other.SummonEntityId;
		}
		if (other.SkillId != 0)
		{
			SkillId = other.SkillId;
		}
		if (other.SummonConfigId != 0)
		{
			SummonConfigId = other.SummonConfigId;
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
				SummonEntityId = input.ReadInt64();
				break;
			case 16u:
				SkillId = input.ReadInt32();
				break;
			case 24u:
				SummonConfigId = input.ReadInt32();
				break;
			case 34u:
				if (pos_ == null)
				{
					Pos = new Vector();
				}
				input.ReadMessage((IMessage)(object)Pos);
				break;
			case 42u:
				if (rot_ == null)
				{
					Rot = new Rotator();
				}
				input.ReadMessage((IMessage)(object)Rot);
				break;
			case 48u:
				IsVisible = input.ReadBool();
				break;
			}
		}
	}
}
