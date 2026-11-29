using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class NewTowerMonsterHpInfo : IMessage<NewTowerMonsterHpInfo>, IMessage, IEquatable<NewTowerMonsterHpInfo>, IDeepCloneable<NewTowerMonsterHpInfo>, IBufferMessage
{
	private static readonly MessageParser<NewTowerMonsterHpInfo> _parser = new MessageParser<NewTowerMonsterHpInfo>((Func<NewTowerMonsterHpInfo>)(() => new NewTowerMonsterHpInfo()));

	private UnknownFieldSet _unknownFields;

	public const int WaveConfigIdFieldNumber = 1;

	private int waveConfigId_;

	public const int IncIdFieldNumber = 2;

	private long incId_;

	public const int MaxHpFieldNumber = 3;

	private long maxHp_;

	public const int CurHpFieldNumber = 4;

	private long curHp_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<NewTowerMonsterHpInfo> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int WaveConfigId
	{
		get
		{
			return waveConfigId_;
		}
		set
		{
			waveConfigId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long IncId
	{
		get
		{
			return incId_;
		}
		set
		{
			incId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long MaxHp
	{
		get
		{
			return maxHp_;
		}
		set
		{
			maxHp_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long CurHp
	{
		get
		{
			return curHp_;
		}
		set
		{
			curHp_ = value;
		}
	}

	public static NewTowerMonsterHpInfo Create()
	{
		return new NewTowerMonsterHpInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NewTowerMonsterHpInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NewTowerMonsterHpInfo(NewTowerMonsterHpInfo other)
		: this()
	{
		waveConfigId_ = other.waveConfigId_;
		incId_ = other.incId_;
		maxHp_ = other.maxHp_;
		curHp_ = other.curHp_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NewTowerMonsterHpInfo Clone()
	{
		return new NewTowerMonsterHpInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as NewTowerMonsterHpInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(NewTowerMonsterHpInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (WaveConfigId != other.WaveConfigId)
		{
			return false;
		}
		if (IncId != other.IncId)
		{
			return false;
		}
		if (MaxHp != other.MaxHp)
		{
			return false;
		}
		if (CurHp != other.CurHp)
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
		if (WaveConfigId != 0)
		{
			num ^= WaveConfigId.GetHashCode();
		}
		if (IncId != 0L)
		{
			num ^= IncId.GetHashCode();
		}
		if (MaxHp != 0L)
		{
			num ^= MaxHp.GetHashCode();
		}
		if (CurHp != 0L)
		{
			num ^= CurHp.GetHashCode();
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
		if (WaveConfigId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(WaveConfigId);
		}
		if (IncId != 0L)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt64(IncId);
		}
		if (MaxHp != 0L)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt64(MaxHp);
		}
		if (CurHp != 0L)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt64(CurHp);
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
		if (WaveConfigId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(WaveConfigId);
		}
		if (IncId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(IncId);
		}
		if (MaxHp != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(MaxHp);
		}
		if (CurHp != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(CurHp);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(NewTowerMonsterHpInfo other)
	{
		if (other != null)
		{
			if (other.WaveConfigId != 0)
			{
				WaveConfigId = other.WaveConfigId;
			}
			if (other.IncId != 0L)
			{
				IncId = other.IncId;
			}
			if (other.MaxHp != 0L)
			{
				MaxHp = other.MaxHp;
			}
			if (other.CurHp != 0L)
			{
				CurHp = other.CurHp;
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
				WaveConfigId = input.ReadInt32();
				break;
			case 16u:
				IncId = input.ReadInt64();
				break;
			case 24u:
				MaxHp = input.ReadInt64();
				break;
			case 32u:
				CurHp = input.ReadInt64();
				break;
			}
		}
	}
}
