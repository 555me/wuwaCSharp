using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class VisionSkillInformation : IMessage<VisionSkillInformation>, IMessage, IEquatable<VisionSkillInformation>, IDeepCloneable<VisionSkillInformation>, IBufferMessage
{
	private static readonly MessageParser<VisionSkillInformation> _parser = new MessageParser<VisionSkillInformation>((Func<VisionSkillInformation>)(() => new VisionSkillInformation()));

	private UnknownFieldSet _unknownFields;

	public const int SkillIdFieldNumber = 1;

	private int skillId_;

	public const int LevelFieldNumber = 2;

	private int level_;

	public const int QualityFieldNumber = 3;

	private int quality_;

	public const int VisionEntityIdFieldNumber = 4;

	private long visionEntityId_;

	public const int IndexFieldNumber = 5;

	private int index_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<VisionSkillInformation> Parser => _parser;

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
	public int Level
	{
		get
		{
			return level_;
		}
		set
		{
			level_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Quality
	{
		get
		{
			return quality_;
		}
		set
		{
			quality_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long VisionEntityId
	{
		get
		{
			return visionEntityId_;
		}
		set
		{
			visionEntityId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Index
	{
		get
		{
			return index_;
		}
		set
		{
			index_ = value;
		}
	}

	public static VisionSkillInformation Create()
	{
		return new VisionSkillInformation();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public VisionSkillInformation()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public VisionSkillInformation(VisionSkillInformation other)
		: this()
	{
		skillId_ = other.skillId_;
		level_ = other.level_;
		quality_ = other.quality_;
		visionEntityId_ = other.visionEntityId_;
		index_ = other.index_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public VisionSkillInformation Clone()
	{
		return new VisionSkillInformation(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as VisionSkillInformation);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(VisionSkillInformation other)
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
		if (Level != other.Level)
		{
			return false;
		}
		if (Quality != other.Quality)
		{
			return false;
		}
		if (VisionEntityId != other.VisionEntityId)
		{
			return false;
		}
		if (Index != other.Index)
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
		if (Level != 0)
		{
			num ^= Level.GetHashCode();
		}
		if (Quality != 0)
		{
			num ^= Quality.GetHashCode();
		}
		if (VisionEntityId != 0L)
		{
			num ^= VisionEntityId.GetHashCode();
		}
		if (Index != 0)
		{
			num ^= Index.GetHashCode();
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
		if (Level != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(Level);
		}
		if (Quality != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(Quality);
		}
		if (VisionEntityId != 0L)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt64(VisionEntityId);
		}
		if (Index != 0)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt32(Index);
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
		if (Level != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Level);
		}
		if (Quality != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Quality);
		}
		if (VisionEntityId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(VisionEntityId);
		}
		if (Index != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Index);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(VisionSkillInformation other)
	{
		if (other != null)
		{
			if (other.SkillId != 0)
			{
				SkillId = other.SkillId;
			}
			if (other.Level != 0)
			{
				Level = other.Level;
			}
			if (other.Quality != 0)
			{
				Quality = other.Quality;
			}
			if (other.VisionEntityId != 0L)
			{
				VisionEntityId = other.VisionEntityId;
			}
			if (other.Index != 0)
			{
				Index = other.Index;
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
				SkillId = input.ReadInt32();
				break;
			case 16u:
				Level = input.ReadInt32();
				break;
			case 24u:
				Quality = input.ReadInt32();
				break;
			case 32u:
				VisionEntityId = input.ReadInt64();
				break;
			case 40u:
				Index = input.ReadInt32();
				break;
			}
		}
	}
}
