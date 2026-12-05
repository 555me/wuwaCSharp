using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class PinballResult : IMessage<PinballResult>, IMessage, IEquatable<PinballResult>, IDeepCloneable<PinballResult>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int LevelIdFieldNumber = 1;

	private int levelId_;

	public const int RolePbsFieldNumber = 2;

	private static readonly FieldCodec<PinballResultRolePb> _repeated_rolePbs_codec = FieldCodec.ForMessage<PinballResultRolePb>(18u, PinballResultRolePb.Parser);

	private readonly RepeatedField<PinballResultRolePb> rolePbs_ = new RepeatedField<PinballResultRolePb>();

	public const int MvpRoleIdFieldNumber = 3;

	private int mvpRoleId_;

	public const int StarInfoFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_starInfo_codec = FieldCodec.ForInt32(34u);

	private readonly RepeatedField<int> starInfo_ = new RepeatedField<int>();

	public const int ScoreFieldNumber = 5;

	private int score_;

	public const int CostTimeFieldNumber = 6;

	private int costTime_;

	public const int FirstPassFieldNumber = 7;

	private bool firstPass_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int LevelId
	{
		get
		{
			return levelId_;
		}
		set
		{
			levelId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<PinballResultRolePb> RolePbs => rolePbs_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int MvpRoleId
	{
		get
		{
			return mvpRoleId_;
		}
		set
		{
			mvpRoleId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> StarInfo => starInfo_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Score
	{
		get
		{
			return score_;
		}
		set
		{
			score_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CostTime
	{
		get
		{
			return costTime_;
		}
		set
		{
			costTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool FirstPass
	{
		get
		{
			return firstPass_;
		}
		set
		{
			firstPass_ = value;
		}
	}

	public static PinballResult Create()
	{
		return new PinballResult();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PinballResult()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PinballResult(PinballResult other)
		: this()
	{
		levelId_ = other.levelId_;
		rolePbs_ = other.rolePbs_.Clone();
		mvpRoleId_ = other.mvpRoleId_;
		starInfo_ = other.starInfo_.Clone();
		score_ = other.score_;
		costTime_ = other.costTime_;
		firstPass_ = other.firstPass_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PinballResult Clone()
	{
		return new PinballResult(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PinballResult);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PinballResult other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (LevelId != other.LevelId)
		{
			return false;
		}
		if (!rolePbs_.Equals(other.rolePbs_))
		{
			return false;
		}
		if (MvpRoleId != other.MvpRoleId)
		{
			return false;
		}
		if (!starInfo_.Equals(other.starInfo_))
		{
			return false;
		}
		if (Score != other.Score)
		{
			return false;
		}
		if (CostTime != other.CostTime)
		{
			return false;
		}
		if (FirstPass != other.FirstPass)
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
		if (LevelId != 0)
		{
			num ^= LevelId.GetHashCode();
		}
		num ^= ((object)rolePbs_).GetHashCode();
		if (MvpRoleId != 0)
		{
			num ^= MvpRoleId.GetHashCode();
		}
		num ^= ((object)starInfo_).GetHashCode();
		if (Score != 0)
		{
			num ^= Score.GetHashCode();
		}
		if (CostTime != 0)
		{
			num ^= CostTime.GetHashCode();
		}
		if (FirstPass)
		{
			num ^= FirstPass.GetHashCode();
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
		if (LevelId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(LevelId);
		}
		rolePbs_.WriteTo(ref output, _repeated_rolePbs_codec);
		if (MvpRoleId != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(MvpRoleId);
		}
		starInfo_.WriteTo(ref output, _repeated_starInfo_codec);
		if (Score != 0)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt32(Score);
		}
		if (CostTime != 0)
		{
			output.WriteRawTag((byte)48);
			output.WriteInt32(CostTime);
		}
		if (FirstPass)
		{
			output.WriteRawTag((byte)56);
			output.WriteBool(FirstPass);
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
		if (LevelId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LevelId);
		}
		num += rolePbs_.CalculateSize(_repeated_rolePbs_codec);
		if (MvpRoleId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MvpRoleId);
		}
		num += starInfo_.CalculateSize(_repeated_starInfo_codec);
		if (Score != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Score);
		}
		if (CostTime != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CostTime);
		}
		if (FirstPass)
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
	public void MergeFrom(PinballResult other)
	{
		if (other != null)
		{
			if (other.LevelId != 0)
			{
				LevelId = other.LevelId;
			}
			rolePbs_.Add((IEnumerable<PinballResultRolePb>)other.rolePbs_);
			if (other.MvpRoleId != 0)
			{
				MvpRoleId = other.MvpRoleId;
			}
			starInfo_.Add((IEnumerable<int>)other.starInfo_);
			if (other.Score != 0)
			{
				Score = other.Score;
			}
			if (other.CostTime != 0)
			{
				CostTime = other.CostTime;
			}
			if (other.FirstPass)
			{
				FirstPass = other.FirstPass;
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
				LevelId = input.ReadInt32();
				break;
			case 18u:
				rolePbs_.AddEntriesFrom(ref input, _repeated_rolePbs_codec);
				break;
			case 24u:
				MvpRoleId = input.ReadInt32();
				break;
			case 32u:
			case 34u:
				starInfo_.AddEntriesFrom(ref input, _repeated_starInfo_codec);
				break;
			case 40u:
				Score = input.ReadInt32();
				break;
			case 48u:
				CostTime = input.ReadInt32();
				break;
			case 56u:
				FirstPass = input.ReadBool();
				break;
			}
		}
	}
}
