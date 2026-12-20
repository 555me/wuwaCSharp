using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class KillLineParamMsg : IMessage<KillLineParamMsg>, IMessage, IEquatable<KillLineParamMsg>, IDeepCloneable<KillLineParamMsg>, IBufferMessage
{
	private static readonly MessageParser<KillLineParamMsg> _parser = new MessageParser<KillLineParamMsg>((Func<KillLineParamMsg>)(() => new KillLineParamMsg()));

	private UnknownFieldSet _unknownFields;

	public const int MonsterMatchTypeFieldNumber = 1;

	private int monsterMatchType_;

	public const int KillLineRatioFieldNumber = 2;

	private int killLineRatio_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<KillLineParamMsg> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int MonsterMatchType
	{
		get
		{
			return monsterMatchType_;
		}
		set
		{
			monsterMatchType_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int KillLineRatio
	{
		get
		{
			return killLineRatio_;
		}
		set
		{
			killLineRatio_ = value;
		}
	}

	public static KillLineParamMsg Create()
	{
		return new KillLineParamMsg();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KillLineParamMsg()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KillLineParamMsg(KillLineParamMsg other)
		: this()
	{
		monsterMatchType_ = other.monsterMatchType_;
		killLineRatio_ = other.killLineRatio_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KillLineParamMsg Clone()
	{
		return new KillLineParamMsg(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as KillLineParamMsg);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(KillLineParamMsg other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (MonsterMatchType != other.MonsterMatchType)
		{
			return false;
		}
		if (KillLineRatio != other.KillLineRatio)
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
		if (MonsterMatchType != 0)
		{
			num ^= MonsterMatchType.GetHashCode();
		}
		if (KillLineRatio != 0)
		{
			num ^= KillLineRatio.GetHashCode();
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
		if (MonsterMatchType != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(MonsterMatchType);
		}
		if (KillLineRatio != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(KillLineRatio);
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
		if (MonsterMatchType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MonsterMatchType);
		}
		if (KillLineRatio != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(KillLineRatio);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(KillLineParamMsg other)
	{
		if (other != null)
		{
			if (other.MonsterMatchType != 0)
			{
				MonsterMatchType = other.MonsterMatchType;
			}
			if (other.KillLineRatio != 0)
			{
				KillLineRatio = other.KillLineRatio;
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
				MonsterMatchType = input.ReadInt32();
				break;
			case 16u:
				KillLineRatio = input.ReadInt32();
				break;
			}
		}
	}
}
