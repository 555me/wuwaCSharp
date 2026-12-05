using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.CorniceChallengeTransRequest)]
public sealed class CorniceChallengeTransRequest : IMessage<CorniceChallengeTransRequest>, IMessage, IEquatable<CorniceChallengeTransRequest>, IDeepCloneable<CorniceChallengeTransRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int LevelPlayIdFieldNumber = 13;

	private int levelPlayId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int LevelPlayId
	{
		get
		{
			return levelPlayId_;
		}
		set
		{
			levelPlayId_ = value;
		}
	}

	public static CorniceChallengeTransRequest Create()
	{
		return new CorniceChallengeTransRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CorniceChallengeTransRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CorniceChallengeTransRequest(CorniceChallengeTransRequest other)
		: this()
	{
		levelPlayId_ = other.levelPlayId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CorniceChallengeTransRequest Clone()
	{
		return new CorniceChallengeTransRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as CorniceChallengeTransRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(CorniceChallengeTransRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (LevelPlayId != other.LevelPlayId)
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
		if (LevelPlayId != 0)
		{
			num ^= LevelPlayId.GetHashCode();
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
		if (LevelPlayId != 0)
		{
			output.WriteRawTag((byte)104);
			output.WriteInt32(LevelPlayId);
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
		if (LevelPlayId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LevelPlayId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CorniceChallengeTransRequest other)
	{
		if (other != null)
		{
			if (other.LevelPlayId != 0)
			{
				LevelPlayId = other.LevelPlayId;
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
			if (num != 104)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
			}
			else
			{
				LevelPlayId = input.ReadInt32();
			}
		}
	}
}
