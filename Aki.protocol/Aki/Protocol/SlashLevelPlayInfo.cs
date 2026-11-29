using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class SlashLevelPlayInfo : IMessage<SlashLevelPlayInfo>, IMessage, IEquatable<SlashLevelPlayInfo>, IDeepCloneable<SlashLevelPlayInfo>, IBufferMessage
{
	private static readonly MessageParser<SlashLevelPlayInfo> _parser = new MessageParser<SlashLevelPlayInfo>((Func<SlashLevelPlayInfo>)(() => new SlashLevelPlayInfo()));

	private UnknownFieldSet _unknownFields;

	public const int IdFieldNumber = 1;

	private int id_;

	public const int UnLockFieldNumber = 2;

	private bool unLock_;

	public const int SlashFirstScoreFieldNumber = 3;

	private int slashFirstScore_;

	public const int SlashSecondScoreFieldNumber = 4;

	private int slashSecondScore_;

	public const int FirstBattleFieldNumber = 5;

	private BattleFormation firstBattle_;

	public const int SecondBattleFieldNumber = 6;

	private BattleFormation secondBattle_;

	public const int LevelPassFieldNumber = 7;

	private bool levelPass_;

	public const int IsEasyPassFieldNumber = 8;

	private bool isEasyPass_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<SlashLevelPlayInfo> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Id
	{
		get
		{
			return id_;
		}
		set
		{
			id_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool UnLock
	{
		get
		{
			return unLock_;
		}
		set
		{
			unLock_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int SlashFirstScore
	{
		get
		{
			return slashFirstScore_;
		}
		set
		{
			slashFirstScore_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int SlashSecondScore
	{
		get
		{
			return slashSecondScore_;
		}
		set
		{
			slashSecondScore_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BattleFormation FirstBattle
	{
		get
		{
			return firstBattle_;
		}
		set
		{
			firstBattle_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BattleFormation SecondBattle
	{
		get
		{
			return secondBattle_;
		}
		set
		{
			secondBattle_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool LevelPass
	{
		get
		{
			return levelPass_;
		}
		set
		{
			levelPass_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsEasyPass
	{
		get
		{
			return isEasyPass_;
		}
		set
		{
			isEasyPass_ = value;
		}
	}

	public static SlashLevelPlayInfo Create()
	{
		return new SlashLevelPlayInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SlashLevelPlayInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SlashLevelPlayInfo(SlashLevelPlayInfo other)
		: this()
	{
		id_ = other.id_;
		unLock_ = other.unLock_;
		slashFirstScore_ = other.slashFirstScore_;
		slashSecondScore_ = other.slashSecondScore_;
		firstBattle_ = ((other.firstBattle_ != null) ? other.firstBattle_.Clone() : null);
		secondBattle_ = ((other.secondBattle_ != null) ? other.secondBattle_.Clone() : null);
		levelPass_ = other.levelPass_;
		isEasyPass_ = other.isEasyPass_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SlashLevelPlayInfo Clone()
	{
		return new SlashLevelPlayInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as SlashLevelPlayInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(SlashLevelPlayInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Id != other.Id)
		{
			return false;
		}
		if (UnLock != other.UnLock)
		{
			return false;
		}
		if (SlashFirstScore != other.SlashFirstScore)
		{
			return false;
		}
		if (SlashSecondScore != other.SlashSecondScore)
		{
			return false;
		}
		if (!object.Equals(FirstBattle, other.FirstBattle))
		{
			return false;
		}
		if (!object.Equals(SecondBattle, other.SecondBattle))
		{
			return false;
		}
		if (LevelPass != other.LevelPass)
		{
			return false;
		}
		if (IsEasyPass != other.IsEasyPass)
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
		if (Id != 0)
		{
			num ^= Id.GetHashCode();
		}
		if (UnLock)
		{
			num ^= UnLock.GetHashCode();
		}
		if (SlashFirstScore != 0)
		{
			num ^= SlashFirstScore.GetHashCode();
		}
		if (SlashSecondScore != 0)
		{
			num ^= SlashSecondScore.GetHashCode();
		}
		if (firstBattle_ != null)
		{
			num ^= FirstBattle.GetHashCode();
		}
		if (secondBattle_ != null)
		{
			num ^= SecondBattle.GetHashCode();
		}
		if (LevelPass)
		{
			num ^= LevelPass.GetHashCode();
		}
		if (IsEasyPass)
		{
			num ^= IsEasyPass.GetHashCode();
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
		if (Id != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(Id);
		}
		if (UnLock)
		{
			output.WriteRawTag((byte)16);
			output.WriteBool(UnLock);
		}
		if (SlashFirstScore != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(SlashFirstScore);
		}
		if (SlashSecondScore != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(SlashSecondScore);
		}
		if (firstBattle_ != null)
		{
			output.WriteRawTag((byte)42);
			output.WriteMessage((IMessage)(object)FirstBattle);
		}
		if (secondBattle_ != null)
		{
			output.WriteRawTag((byte)50);
			output.WriteMessage((IMessage)(object)SecondBattle);
		}
		if (LevelPass)
		{
			output.WriteRawTag((byte)56);
			output.WriteBool(LevelPass);
		}
		if (IsEasyPass)
		{
			output.WriteRawTag((byte)64);
			output.WriteBool(IsEasyPass);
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
		if (Id != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Id);
		}
		if (UnLock)
		{
			num += 2;
		}
		if (SlashFirstScore != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SlashFirstScore);
		}
		if (SlashSecondScore != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SlashSecondScore);
		}
		if (firstBattle_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)FirstBattle);
		}
		if (secondBattle_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)SecondBattle);
		}
		if (LevelPass)
		{
			num += 2;
		}
		if (IsEasyPass)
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
	public void MergeFrom(SlashLevelPlayInfo other)
	{
		if (other == null)
		{
			return;
		}
		if (other.Id != 0)
		{
			Id = other.Id;
		}
		if (other.UnLock)
		{
			UnLock = other.UnLock;
		}
		if (other.SlashFirstScore != 0)
		{
			SlashFirstScore = other.SlashFirstScore;
		}
		if (other.SlashSecondScore != 0)
		{
			SlashSecondScore = other.SlashSecondScore;
		}
		if (other.firstBattle_ != null)
		{
			if (firstBattle_ == null)
			{
				FirstBattle = new BattleFormation();
			}
			FirstBattle.MergeFrom(other.FirstBattle);
		}
		if (other.secondBattle_ != null)
		{
			if (secondBattle_ == null)
			{
				SecondBattle = new BattleFormation();
			}
			SecondBattle.MergeFrom(other.SecondBattle);
		}
		if (other.LevelPass)
		{
			LevelPass = other.LevelPass;
		}
		if (other.IsEasyPass)
		{
			IsEasyPass = other.IsEasyPass;
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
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
				Id = input.ReadInt32();
				break;
			case 16u:
				UnLock = input.ReadBool();
				break;
			case 24u:
				SlashFirstScore = input.ReadInt32();
				break;
			case 32u:
				SlashSecondScore = input.ReadInt32();
				break;
			case 42u:
				if (firstBattle_ == null)
				{
					FirstBattle = new BattleFormation();
				}
				input.ReadMessage((IMessage)(object)FirstBattle);
				break;
			case 50u:
				if (secondBattle_ == null)
				{
					SecondBattle = new BattleFormation();
				}
				input.ReadMessage((IMessage)(object)SecondBattle);
				break;
			case 56u:
				LevelPass = input.ReadBool();
				break;
			case 64u:
				IsEasyPass = input.ReadBool();
				break;
			}
		}
	}
}
