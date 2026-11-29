using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.RhythmShipStartNotify)]
public sealed class RhythmShipStartNotify : IMessage<RhythmShipStartNotify>, IMessage, IEquatable<RhythmShipStartNotify>, IDeepCloneable<RhythmShipStartNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int SubLevelIdFieldNumber = 2;

	private int subLevelId_;

	public const int RhythmRoleIdFieldNumber = 15;

	private int rhythmRoleId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int SubLevelId
	{
		get
		{
			return subLevelId_;
		}
		set
		{
			subLevelId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int RhythmRoleId
	{
		get
		{
			return rhythmRoleId_;
		}
		set
		{
			rhythmRoleId_ = value;
		}
	}

	public static RhythmShipStartNotify Create()
	{
		return new RhythmShipStartNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RhythmShipStartNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RhythmShipStartNotify(RhythmShipStartNotify other)
		: this()
	{
		subLevelId_ = other.subLevelId_;
		rhythmRoleId_ = other.rhythmRoleId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RhythmShipStartNotify Clone()
	{
		return new RhythmShipStartNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RhythmShipStartNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RhythmShipStartNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (SubLevelId != other.SubLevelId)
		{
			return false;
		}
		if (RhythmRoleId != other.RhythmRoleId)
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
		if (SubLevelId != 0)
		{
			num ^= SubLevelId.GetHashCode();
		}
		if (RhythmRoleId != 0)
		{
			num ^= RhythmRoleId.GetHashCode();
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
		if (SubLevelId != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(SubLevelId);
		}
		if (RhythmRoleId != 0)
		{
			output.WriteRawTag((byte)120);
			output.WriteInt32(RhythmRoleId);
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
		if (SubLevelId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SubLevelId);
		}
		if (RhythmRoleId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RhythmRoleId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RhythmShipStartNotify other)
	{
		if (other != null)
		{
			if (other.SubLevelId != 0)
			{
				SubLevelId = other.SubLevelId;
			}
			if (other.RhythmRoleId != 0)
			{
				RhythmRoleId = other.RhythmRoleId;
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
			case 16u:
				SubLevelId = input.ReadInt32();
				break;
			case 120u:
				RhythmRoleId = input.ReadInt32();
				break;
			}
		}
	}
}
