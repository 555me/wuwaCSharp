using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.MontagePlayResponse)]
public sealed class MontagePlayResponse : IMessage<MontagePlayResponse>, IMessage, IEquatable<MontagePlayResponse>, IDeepCloneable<MontagePlayResponse>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int SkillIdFieldNumber = 6;

	private long skillId_;

	public const int MontageIndexFieldNumber = 12;

	private int montageIndex_;

	public const int ErrorFieldNumber = 10;

	private DErrorResult error_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long SkillId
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
	public int MontageIndex
	{
		get
		{
			return montageIndex_;
		}
		set
		{
			montageIndex_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DErrorResult Error
	{
		get
		{
			return error_;
		}
		set
		{
			error_ = value;
		}
	}

	public static MontagePlayResponse Create()
	{
		return new MontagePlayResponse();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MontagePlayResponse()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MontagePlayResponse(MontagePlayResponse other)
		: this()
	{
		skillId_ = other.skillId_;
		montageIndex_ = other.montageIndex_;
		error_ = ((other.error_ != null) ? other.error_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MontagePlayResponse Clone()
	{
		return new MontagePlayResponse(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as MontagePlayResponse);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MontagePlayResponse other)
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
		if (MontageIndex != other.MontageIndex)
		{
			return false;
		}
		if (!object.Equals(Error, other.Error))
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
		if (SkillId != 0L)
		{
			num ^= SkillId.GetHashCode();
		}
		if (MontageIndex != 0)
		{
			num ^= MontageIndex.GetHashCode();
		}
		if (error_ != null)
		{
			num ^= Error.GetHashCode();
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
		if (SkillId != 0L)
		{
			output.WriteRawTag((byte)48);
			output.WriteInt64(SkillId);
		}
		if (error_ != null)
		{
			output.WriteRawTag((byte)82);
			output.WriteMessage((IMessage)(object)Error);
		}
		if (MontageIndex != 0)
		{
			output.WriteRawTag((byte)96);
			output.WriteInt32(MontageIndex);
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
		if (SkillId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(SkillId);
		}
		if (MontageIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MontageIndex);
		}
		if (error_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Error);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(MontagePlayResponse other)
	{
		if (other == null)
		{
			return;
		}
		if (other.SkillId != 0L)
		{
			SkillId = other.SkillId;
		}
		if (other.MontageIndex != 0)
		{
			MontageIndex = other.MontageIndex;
		}
		if (other.error_ != null)
		{
			if (error_ == null)
			{
				Error = new DErrorResult();
			}
			Error.MergeFrom(other.Error);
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
			case 48u:
				SkillId = input.ReadInt64();
				break;
			case 82u:
				if (error_ == null)
				{
					Error = new DErrorResult();
				}
				input.ReadMessage((IMessage)(object)Error);
				break;
			case 96u:
				MontageIndex = input.ReadInt32();
				break;
			}
		}
	}
}
