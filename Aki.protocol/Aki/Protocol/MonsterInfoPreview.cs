using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class MonsterInfoPreview : IMessage<MonsterInfoPreview>, IMessage, IEquatable<MonsterInfoPreview>, IDeepCloneable<MonsterInfoPreview>, IBufferMessage
{
	private static readonly MessageParser<MonsterInfoPreview> _parser = new MessageParser<MonsterInfoPreview>((Func<MonsterInfoPreview>)(() => new MonsterInfoPreview()));

	private UnknownFieldSet _unknownFields;

	public const int WaveConfigIdFieldNumber = 1;

	private int waveConfigId_;

	public const int HpPpbFieldNumber = 2;

	private int hpPpb_;

	public const int DamageFieldNumber = 3;

	private long damage_;

	public const int RoundFieldNumber = 4;

	private int round_;

	public const int IsDeadFieldNumber = 5;

	private bool isDead_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<MonsterInfoPreview> Parser => _parser;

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
	public int HpPpb
	{
		get
		{
			return hpPpb_;
		}
		set
		{
			hpPpb_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long Damage
	{
		get
		{
			return damage_;
		}
		set
		{
			damage_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Round
	{
		get
		{
			return round_;
		}
		set
		{
			round_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsDead
	{
		get
		{
			return isDead_;
		}
		set
		{
			isDead_ = value;
		}
	}

	public static MonsterInfoPreview Create()
	{
		return new MonsterInfoPreview();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MonsterInfoPreview()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MonsterInfoPreview(MonsterInfoPreview other)
		: this()
	{
		waveConfigId_ = other.waveConfigId_;
		hpPpb_ = other.hpPpb_;
		damage_ = other.damage_;
		round_ = other.round_;
		isDead_ = other.isDead_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MonsterInfoPreview Clone()
	{
		return new MonsterInfoPreview(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as MonsterInfoPreview);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MonsterInfoPreview other)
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
		if (HpPpb != other.HpPpb)
		{
			return false;
		}
		if (Damage != other.Damage)
		{
			return false;
		}
		if (Round != other.Round)
		{
			return false;
		}
		if (IsDead != other.IsDead)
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
		if (HpPpb != 0)
		{
			num ^= HpPpb.GetHashCode();
		}
		if (Damage != 0L)
		{
			num ^= Damage.GetHashCode();
		}
		if (Round != 0)
		{
			num ^= Round.GetHashCode();
		}
		if (IsDead)
		{
			num ^= IsDead.GetHashCode();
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
		if (HpPpb != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(HpPpb);
		}
		if (Damage != 0L)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt64(Damage);
		}
		if (Round != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(Round);
		}
		if (IsDead)
		{
			output.WriteRawTag((byte)40);
			output.WriteBool(IsDead);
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
		if (HpPpb != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(HpPpb);
		}
		if (Damage != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(Damage);
		}
		if (Round != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Round);
		}
		if (IsDead)
		{
			num += 2;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(MonsterInfoPreview other)
	{
		if (other != null)
		{
			if (other.WaveConfigId != 0)
			{
				WaveConfigId = other.WaveConfigId;
			}
			if (other.HpPpb != 0)
			{
				HpPpb = other.HpPpb;
			}
			if (other.Damage != 0L)
			{
				Damage = other.Damage;
			}
			if (other.Round != 0)
			{
				Round = other.Round;
			}
			if (other.IsDead)
			{
				IsDead = other.IsDead;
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
				HpPpb = input.ReadInt32();
				break;
			case 24u:
				Damage = input.ReadInt64();
				break;
			case 32u:
				Round = input.ReadInt32();
				break;
			case 40u:
				IsDead = input.ReadBool();
				break;
			}
		}
	}
}
