using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.PhantomBattleMasterLevelRewardRequest)]
public sealed class PhantomBattleMasterLevelRewardRequest : IMessage<PhantomBattleMasterLevelRewardRequest>, IMessage, IEquatable<PhantomBattleMasterLevelRewardRequest>, IDeepCloneable<PhantomBattleMasterLevelRewardRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int PhantomBattleMasterLevelIdFieldNumber = 8;

	private int phantomBattleMasterLevelId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int PhantomBattleMasterLevelId
	{
		get
		{
			return phantomBattleMasterLevelId_;
		}
		set
		{
			phantomBattleMasterLevelId_ = value;
		}
	}

	public static PhantomBattleMasterLevelRewardRequest Create()
	{
		return new PhantomBattleMasterLevelRewardRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleMasterLevelRewardRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleMasterLevelRewardRequest(PhantomBattleMasterLevelRewardRequest other)
		: this()
	{
		phantomBattleMasterLevelId_ = other.phantomBattleMasterLevelId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleMasterLevelRewardRequest Clone()
	{
		return new PhantomBattleMasterLevelRewardRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PhantomBattleMasterLevelRewardRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PhantomBattleMasterLevelRewardRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (PhantomBattleMasterLevelId != other.PhantomBattleMasterLevelId)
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
		if (PhantomBattleMasterLevelId != 0)
		{
			num ^= PhantomBattleMasterLevelId.GetHashCode();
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
		if (PhantomBattleMasterLevelId != 0)
		{
			output.WriteRawTag((byte)64);
			output.WriteInt32(PhantomBattleMasterLevelId);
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
		if (PhantomBattleMasterLevelId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PhantomBattleMasterLevelId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PhantomBattleMasterLevelRewardRequest other)
	{
		if (other != null)
		{
			if (other.PhantomBattleMasterLevelId != 0)
			{
				PhantomBattleMasterLevelId = other.PhantomBattleMasterLevelId;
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
			if (num != 64)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
			}
			else
			{
				PhantomBattleMasterLevelId = input.ReadInt32();
			}
		}
	}
}
