using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.ModifyEntityCampNotify)]
public sealed class ModifyEntityCampNotify : IMessage<ModifyEntityCampNotify>, IMessage, IEquatable<ModifyEntityCampNotify>, IDeepCloneable<ModifyEntityCampNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int TargetEntityIdFieldNumber = 12;

	private long targetEntityId_;

	public const int CampFieldNumber = 9;

	private int camp_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long TargetEntityId
	{
		get
		{
			return targetEntityId_;
		}
		set
		{
			targetEntityId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Camp
	{
		get
		{
			return camp_;
		}
		set
		{
			camp_ = value;
		}
	}

	public static ModifyEntityCampNotify Create()
	{
		return new ModifyEntityCampNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ModifyEntityCampNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ModifyEntityCampNotify(ModifyEntityCampNotify other)
		: this()
	{
		targetEntityId_ = other.targetEntityId_;
		camp_ = other.camp_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ModifyEntityCampNotify Clone()
	{
		return new ModifyEntityCampNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as ModifyEntityCampNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(ModifyEntityCampNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (TargetEntityId != other.TargetEntityId)
		{
			return false;
		}
		if (Camp != other.Camp)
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
		if (TargetEntityId != 0L)
		{
			num ^= TargetEntityId.GetHashCode();
		}
		if (Camp != 0)
		{
			num ^= Camp.GetHashCode();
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
		if (Camp != 0)
		{
			output.WriteRawTag((byte)72);
			output.WriteInt32(Camp);
		}
		if (TargetEntityId != 0L)
		{
			output.WriteRawTag((byte)96);
			output.WriteInt64(TargetEntityId);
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
		if (TargetEntityId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(TargetEntityId);
		}
		if (Camp != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Camp);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(ModifyEntityCampNotify other)
	{
		if (other != null)
		{
			if (other.TargetEntityId != 0L)
			{
				TargetEntityId = other.TargetEntityId;
			}
			if (other.Camp != 0)
			{
				Camp = other.Camp;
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
			case 72u:
				Camp = input.ReadInt32();
				break;
			case 96u:
				TargetEntityId = input.ReadInt64();
				break;
			}
		}
	}
}
