using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class SummonInfo : IMessage<SummonInfo>, IMessage, IEquatable<SummonInfo>, IDeepCloneable<SummonInfo>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int SummonCfgIdFieldNumber = 1;

	private int summonCfgId_;

	public const int SummonerIdFieldNumber = 2;

	private long summonerId_;

	public const int SummonSkillIdFieldNumber = 3;

	private int summonSkillId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int SummonCfgId
	{
		get
		{
			return summonCfgId_;
		}
		set
		{
			summonCfgId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long SummonerId
	{
		get
		{
			return summonerId_;
		}
		set
		{
			summonerId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int SummonSkillId
	{
		get
		{
			return summonSkillId_;
		}
		set
		{
			summonSkillId_ = value;
		}
	}

	public static SummonInfo Create()
	{
		return new SummonInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SummonInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SummonInfo(SummonInfo other)
		: this()
	{
		summonCfgId_ = other.summonCfgId_;
		summonerId_ = other.summonerId_;
		summonSkillId_ = other.summonSkillId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SummonInfo Clone()
	{
		return new SummonInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as SummonInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(SummonInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (SummonCfgId != other.SummonCfgId)
		{
			return false;
		}
		if (SummonerId != other.SummonerId)
		{
			return false;
		}
		if (SummonSkillId != other.SummonSkillId)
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
		if (SummonCfgId != 0)
		{
			num ^= SummonCfgId.GetHashCode();
		}
		if (SummonerId != 0L)
		{
			num ^= SummonerId.GetHashCode();
		}
		if (SummonSkillId != 0)
		{
			num ^= SummonSkillId.GetHashCode();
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
		if (SummonCfgId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(SummonCfgId);
		}
		if (SummonerId != 0L)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt64(SummonerId);
		}
		if (SummonSkillId != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(SummonSkillId);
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
		if (SummonCfgId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SummonCfgId);
		}
		if (SummonerId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(SummonerId);
		}
		if (SummonSkillId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SummonSkillId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(SummonInfo other)
	{
		if (other != null)
		{
			if (other.SummonCfgId != 0)
			{
				SummonCfgId = other.SummonCfgId;
			}
			if (other.SummonerId != 0L)
			{
				SummonerId = other.SummonerId;
			}
			if (other.SummonSkillId != 0)
			{
				SummonSkillId = other.SummonSkillId;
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
				SummonCfgId = input.ReadInt32();
				break;
			case 16u:
				SummonerId = input.ReadInt64();
				break;
			case 24u:
				SummonSkillId = input.ReadInt32();
				break;
			}
		}
	}
}
