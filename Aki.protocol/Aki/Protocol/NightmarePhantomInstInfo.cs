using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class NightmarePhantomInstInfo : IMessage<NightmarePhantomInstInfo>, IMessage, IEquatable<NightmarePhantomInstInfo>, IDeepCloneable<NightmarePhantomInstInfo>, IBufferMessage
{
	private static readonly MessageParser<NightmarePhantomInstInfo> _parser = new MessageParser<NightmarePhantomInstInfo>((Func<NightmarePhantomInstInfo>)(() => new NightmarePhantomInstInfo()));

	private UnknownFieldSet _unknownFields;

	public const int InsIdFieldNumber = 1;

	private int insId_;

	public const int KillNumFieldNumber = 2;

	private long killNum_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<NightmarePhantomInstInfo> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int InsId
	{
		get
		{
			return insId_;
		}
		set
		{
			insId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long KillNum
	{
		get
		{
			return killNum_;
		}
		set
		{
			killNum_ = value;
		}
	}

	public static NightmarePhantomInstInfo Create()
	{
		return new NightmarePhantomInstInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NightmarePhantomInstInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NightmarePhantomInstInfo(NightmarePhantomInstInfo other)
		: this()
	{
		insId_ = other.insId_;
		killNum_ = other.killNum_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NightmarePhantomInstInfo Clone()
	{
		return new NightmarePhantomInstInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as NightmarePhantomInstInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(NightmarePhantomInstInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (InsId != other.InsId)
		{
			return false;
		}
		if (KillNum != other.KillNum)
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
		if (InsId != 0)
		{
			num ^= InsId.GetHashCode();
		}
		if (KillNum != 0L)
		{
			num ^= KillNum.GetHashCode();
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
		if (InsId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(InsId);
		}
		if (KillNum != 0L)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt64(KillNum);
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
		if (InsId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(InsId);
		}
		if (KillNum != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(KillNum);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(NightmarePhantomInstInfo other)
	{
		if (other != null)
		{
			if (other.InsId != 0)
			{
				InsId = other.InsId;
			}
			if (other.KillNum != 0L)
			{
				KillNum = other.KillNum;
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
				InsId = input.ReadInt32();
				break;
			case 16u:
				KillNum = input.ReadInt64();
				break;
			}
		}
	}
}
