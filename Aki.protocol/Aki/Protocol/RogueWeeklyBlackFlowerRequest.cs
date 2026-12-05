using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.RogueWeeklyBlackFlowerRequest)]
public sealed class RogueWeeklyBlackFlowerRequest : IMessage<RogueWeeklyBlackFlowerRequest>, IMessage, IEquatable<RogueWeeklyBlackFlowerRequest>, IDeepCloneable<RogueWeeklyBlackFlowerRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int EntityConfigIdFieldNumber = 1;

	private int entityConfigId_;

	public const int RetFieldNumber = 10;

	private bool ret_;

	public const int IsDoubleFieldNumber = 8;

	private bool isDouble_;

	public const int SilentAreaIdFieldNumber = 15;

	private int silentAreaId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int EntityConfigId
	{
		get
		{
			return entityConfigId_;
		}
		set
		{
			entityConfigId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Ret
	{
		get
		{
			return ret_;
		}
		set
		{
			ret_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsDouble
	{
		get
		{
			return isDouble_;
		}
		set
		{
			isDouble_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int SilentAreaId
	{
		get
		{
			return silentAreaId_;
		}
		set
		{
			silentAreaId_ = value;
		}
	}

	public static RogueWeeklyBlackFlowerRequest Create()
	{
		return new RogueWeeklyBlackFlowerRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueWeeklyBlackFlowerRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueWeeklyBlackFlowerRequest(RogueWeeklyBlackFlowerRequest other)
		: this()
	{
		entityConfigId_ = other.entityConfigId_;
		ret_ = other.ret_;
		isDouble_ = other.isDouble_;
		silentAreaId_ = other.silentAreaId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueWeeklyBlackFlowerRequest Clone()
	{
		return new RogueWeeklyBlackFlowerRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RogueWeeklyBlackFlowerRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RogueWeeklyBlackFlowerRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (EntityConfigId != other.EntityConfigId)
		{
			return false;
		}
		if (Ret != other.Ret)
		{
			return false;
		}
		if (IsDouble != other.IsDouble)
		{
			return false;
		}
		if (SilentAreaId != other.SilentAreaId)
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
		if (EntityConfigId != 0)
		{
			num ^= EntityConfigId.GetHashCode();
		}
		if (Ret)
		{
			num ^= Ret.GetHashCode();
		}
		if (IsDouble)
		{
			num ^= IsDouble.GetHashCode();
		}
		if (SilentAreaId != 0)
		{
			num ^= SilentAreaId.GetHashCode();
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
		if (EntityConfigId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(EntityConfigId);
		}
		if (IsDouble)
		{
			output.WriteRawTag((byte)64);
			output.WriteBool(IsDouble);
		}
		if (Ret)
		{
			output.WriteRawTag((byte)80);
			output.WriteBool(Ret);
		}
		if (SilentAreaId != 0)
		{
			output.WriteRawTag((byte)120);
			output.WriteInt32(SilentAreaId);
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
		if (EntityConfigId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EntityConfigId);
		}
		if (Ret)
		{
			num += 2;
		}
		if (IsDouble)
		{
			num += 2;
		}
		if (SilentAreaId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SilentAreaId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RogueWeeklyBlackFlowerRequest other)
	{
		if (other != null)
		{
			if (other.EntityConfigId != 0)
			{
				EntityConfigId = other.EntityConfigId;
			}
			if (other.Ret)
			{
				Ret = other.Ret;
			}
			if (other.IsDouble)
			{
				IsDouble = other.IsDouble;
			}
			if (other.SilentAreaId != 0)
			{
				SilentAreaId = other.SilentAreaId;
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
				EntityConfigId = input.ReadInt32();
				break;
			case 64u:
				IsDouble = input.ReadBool();
				break;
			case 80u:
				Ret = input.ReadBool();
				break;
			case 120u:
				SilentAreaId = input.ReadInt32();
				break;
			}
		}
	}
}
