using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.VisionExploreSkillSetRequest)]
public sealed class VisionExploreSkillSetRequest : IMessage<VisionExploreSkillSetRequest>, IMessage, IEquatable<VisionExploreSkillSetRequest>, IDeepCloneable<VisionExploreSkillSetRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int SkillIdFieldNumber = 7;

	private int skillId_;

	public const int IsAutoChangeFieldNumber = 11;

	private bool isAutoChange_;

	public const int RouletteTypeFieldNumber = 4;

	private RouletteType rouletteType_;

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
	public bool IsAutoChange
	{
		get
		{
			return isAutoChange_;
		}
		set
		{
			isAutoChange_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RouletteType RouletteType
	{
		get
		{
			return rouletteType_;
		}
		set
		{
			rouletteType_ = value;
		}
	}

	public static VisionExploreSkillSetRequest Create()
	{
		return new VisionExploreSkillSetRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public VisionExploreSkillSetRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public VisionExploreSkillSetRequest(VisionExploreSkillSetRequest other)
		: this()
	{
		skillId_ = other.skillId_;
		isAutoChange_ = other.isAutoChange_;
		rouletteType_ = other.rouletteType_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public VisionExploreSkillSetRequest Clone()
	{
		return new VisionExploreSkillSetRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as VisionExploreSkillSetRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(VisionExploreSkillSetRequest other)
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
		if (IsAutoChange != other.IsAutoChange)
		{
			return false;
		}
		if (RouletteType != other.RouletteType)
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
		if (IsAutoChange)
		{
			num ^= IsAutoChange.GetHashCode();
		}
		if (RouletteType != RouletteType.Explore)
		{
			num ^= RouletteType.GetHashCode();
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
		if (RouletteType != RouletteType.Explore)
		{
			output.WriteRawTag((byte)32);
			output.WriteEnum((int)RouletteType);
		}
		if (SkillId != 0)
		{
			output.WriteRawTag((byte)56);
			output.WriteInt32(SkillId);
		}
		if (IsAutoChange)
		{
			output.WriteRawTag((byte)88);
			output.WriteBool(IsAutoChange);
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
		if (IsAutoChange)
		{
			num += 2;
		}
		if (RouletteType != RouletteType.Explore)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)RouletteType);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(VisionExploreSkillSetRequest other)
	{
		if (other != null)
		{
			if (other.SkillId != 0)
			{
				SkillId = other.SkillId;
			}
			if (other.IsAutoChange)
			{
				IsAutoChange = other.IsAutoChange;
			}
			if (other.RouletteType != RouletteType.Explore)
			{
				RouletteType = other.RouletteType;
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
			case 32u:
				RouletteType = (RouletteType)input.ReadEnum();
				break;
			case 56u:
				SkillId = input.ReadInt32();
				break;
			case 88u:
				IsAutoChange = input.ReadBool();
				break;
			}
		}
	}
}
