using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class RogueGotoLevelPlayOp : IMessage<RogueGotoLevelPlayOp>, IMessage, IEquatable<RogueGotoLevelPlayOp>, IDeepCloneable<RogueGotoLevelPlayOp>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int IsFormationFieldNumber = 1;

	private bool isFormation_;

	public const int RoomIdFieldNumber = 3;

	private int roomId_;

	public const int RommTypeFieldNumber = 4;

	private int rommType_;

	public const int CanSkipBattleFieldNumber = 5;

	private bool canSkipBattle_;

	public const int RogueResSubLevelDataFieldNumber = 6;

	private RogueResSubLevelData rogueResSubLevelData_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsFormation
	{
		get
		{
			return isFormation_;
		}
		set
		{
			isFormation_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int RoomId
	{
		get
		{
			return roomId_;
		}
		set
		{
			roomId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int RommType
	{
		get
		{
			return rommType_;
		}
		set
		{
			rommType_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool CanSkipBattle
	{
		get
		{
			return canSkipBattle_;
		}
		set
		{
			canSkipBattle_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueResSubLevelData RogueResSubLevelData
	{
		get
		{
			return rogueResSubLevelData_;
		}
		set
		{
			rogueResSubLevelData_ = value;
		}
	}

	public static RogueGotoLevelPlayOp Create()
	{
		return new RogueGotoLevelPlayOp();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueGotoLevelPlayOp()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueGotoLevelPlayOp(RogueGotoLevelPlayOp other)
		: this()
	{
		isFormation_ = other.isFormation_;
		roomId_ = other.roomId_;
		rommType_ = other.rommType_;
		canSkipBattle_ = other.canSkipBattle_;
		rogueResSubLevelData_ = ((other.rogueResSubLevelData_ != null) ? other.rogueResSubLevelData_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueGotoLevelPlayOp Clone()
	{
		return new RogueGotoLevelPlayOp(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RogueGotoLevelPlayOp);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RogueGotoLevelPlayOp other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (IsFormation != other.IsFormation)
		{
			return false;
		}
		if (RoomId != other.RoomId)
		{
			return false;
		}
		if (RommType != other.RommType)
		{
			return false;
		}
		if (CanSkipBattle != other.CanSkipBattle)
		{
			return false;
		}
		if (!object.Equals(RogueResSubLevelData, other.RogueResSubLevelData))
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
		if (IsFormation)
		{
			num ^= IsFormation.GetHashCode();
		}
		if (RoomId != 0)
		{
			num ^= RoomId.GetHashCode();
		}
		if (RommType != 0)
		{
			num ^= RommType.GetHashCode();
		}
		if (CanSkipBattle)
		{
			num ^= CanSkipBattle.GetHashCode();
		}
		if (rogueResSubLevelData_ != null)
		{
			num ^= RogueResSubLevelData.GetHashCode();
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
		if (IsFormation)
		{
			output.WriteRawTag((byte)8);
			output.WriteBool(IsFormation);
		}
		if (RoomId != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(RoomId);
		}
		if (RommType != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(RommType);
		}
		if (CanSkipBattle)
		{
			output.WriteRawTag((byte)40);
			output.WriteBool(CanSkipBattle);
		}
		if (rogueResSubLevelData_ != null)
		{
			output.WriteRawTag((byte)50);
			output.WriteMessage((IMessage)(object)RogueResSubLevelData);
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
		if (IsFormation)
		{
			num += 2;
		}
		if (RoomId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RoomId);
		}
		if (RommType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RommType);
		}
		if (CanSkipBattle)
		{
			num += 2;
		}
		if (rogueResSubLevelData_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)RogueResSubLevelData);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RogueGotoLevelPlayOp other)
	{
		if (other == null)
		{
			return;
		}
		if (other.IsFormation)
		{
			IsFormation = other.IsFormation;
		}
		if (other.RoomId != 0)
		{
			RoomId = other.RoomId;
		}
		if (other.RommType != 0)
		{
			RommType = other.RommType;
		}
		if (other.CanSkipBattle)
		{
			CanSkipBattle = other.CanSkipBattle;
		}
		if (other.rogueResSubLevelData_ != null)
		{
			if (rogueResSubLevelData_ == null)
			{
				RogueResSubLevelData = new RogueResSubLevelData();
			}
			RogueResSubLevelData.MergeFrom(other.RogueResSubLevelData);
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
				IsFormation = input.ReadBool();
				break;
			case 24u:
				RoomId = input.ReadInt32();
				break;
			case 32u:
				RommType = input.ReadInt32();
				break;
			case 40u:
				CanSkipBattle = input.ReadBool();
				break;
			case 50u:
				if (rogueResSubLevelData_ == null)
				{
					RogueResSubLevelData = new RogueResSubLevelData();
				}
				input.ReadMessage((IMessage)(object)RogueResSubLevelData);
				break;
			}
		}
	}
}
