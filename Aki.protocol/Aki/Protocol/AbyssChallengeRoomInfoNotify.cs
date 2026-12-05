using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.AbyssChallengeRoomInfoNotify)]
public sealed class AbyssChallengeRoomInfoNotify : IMessage<AbyssChallengeRoomInfoNotify>, IMessage, IEquatable<AbyssChallengeRoomInfoNotify>, IDeepCloneable<AbyssChallengeRoomInfoNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int CurFloorFieldNumber = 8;

	private int curFloor_;

	public const int MaxFloorFieldNumber = 4;

	private int maxFloor_;

	public const int MaxBoxFieldNumber = 15;

	private int maxBox_;

	public const int GainBoxFieldNumber = 3;

	private int gainBox_;

	public const int RoomIdFieldNumber = 5;

	private int roomId_;

	public const int RouteIdFieldNumber = 13;

	private int routeId_;

	public const int ChallengeIdFieldNumber = 7;

	private int challengeId_;

	public const int RoleEquipMapFieldNumber = 11;

	private static readonly Codec<int, int> _map_roleEquipMap_codec = new Codec<int, int>(FieldCodec.ForInt32(8u, 0), FieldCodec.ForInt32(16u, 0), 90u);

	private readonly MapField<int, int> roleEquipMap_ = new MapField<int, int>();

	public const int MaxScoreFieldNumber = 2;

	private int maxScore_;

	public const int CurScoreFieldNumber = 6;

	private int curScore_;

	public const int LikeRecordFieldNumber = 9;

	private static readonly FieldCodec<AbyssLikeRecord> _repeated_likeRecord_codec = FieldCodec.ForMessage<AbyssLikeRecord>(74u, AbyssLikeRecord.Parser);

	private readonly RepeatedField<AbyssLikeRecord> likeRecord_ = new RepeatedField<AbyssLikeRecord>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CurFloor
	{
		get
		{
			return curFloor_;
		}
		set
		{
			curFloor_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int MaxFloor
	{
		get
		{
			return maxFloor_;
		}
		set
		{
			maxFloor_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int MaxBox
	{
		get
		{
			return maxBox_;
		}
		set
		{
			maxBox_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int GainBox
	{
		get
		{
			return gainBox_;
		}
		set
		{
			gainBox_ = value;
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
	public int RouteId
	{
		get
		{
			return routeId_;
		}
		set
		{
			routeId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ChallengeId
	{
		get
		{
			return challengeId_;
		}
		set
		{
			challengeId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<int, int> RoleEquipMap => roleEquipMap_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int MaxScore
	{
		get
		{
			return maxScore_;
		}
		set
		{
			maxScore_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CurScore
	{
		get
		{
			return curScore_;
		}
		set
		{
			curScore_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<AbyssLikeRecord> LikeRecord => likeRecord_;

	public static AbyssChallengeRoomInfoNotify Create()
	{
		return new AbyssChallengeRoomInfoNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AbyssChallengeRoomInfoNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AbyssChallengeRoomInfoNotify(AbyssChallengeRoomInfoNotify other)
		: this()
	{
		curFloor_ = other.curFloor_;
		maxFloor_ = other.maxFloor_;
		maxBox_ = other.maxBox_;
		gainBox_ = other.gainBox_;
		roomId_ = other.roomId_;
		routeId_ = other.routeId_;
		challengeId_ = other.challengeId_;
		roleEquipMap_ = other.roleEquipMap_.Clone();
		maxScore_ = other.maxScore_;
		curScore_ = other.curScore_;
		likeRecord_ = other.likeRecord_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AbyssChallengeRoomInfoNotify Clone()
	{
		return new AbyssChallengeRoomInfoNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as AbyssChallengeRoomInfoNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(AbyssChallengeRoomInfoNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (CurFloor != other.CurFloor)
		{
			return false;
		}
		if (MaxFloor != other.MaxFloor)
		{
			return false;
		}
		if (MaxBox != other.MaxBox)
		{
			return false;
		}
		if (GainBox != other.GainBox)
		{
			return false;
		}
		if (RoomId != other.RoomId)
		{
			return false;
		}
		if (RouteId != other.RouteId)
		{
			return false;
		}
		if (ChallengeId != other.ChallengeId)
		{
			return false;
		}
		if (!RoleEquipMap.Equals(other.RoleEquipMap))
		{
			return false;
		}
		if (MaxScore != other.MaxScore)
		{
			return false;
		}
		if (CurScore != other.CurScore)
		{
			return false;
		}
		if (!likeRecord_.Equals(other.likeRecord_))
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
		if (CurFloor != 0)
		{
			num ^= CurFloor.GetHashCode();
		}
		if (MaxFloor != 0)
		{
			num ^= MaxFloor.GetHashCode();
		}
		if (MaxBox != 0)
		{
			num ^= MaxBox.GetHashCode();
		}
		if (GainBox != 0)
		{
			num ^= GainBox.GetHashCode();
		}
		if (RoomId != 0)
		{
			num ^= RoomId.GetHashCode();
		}
		if (RouteId != 0)
		{
			num ^= RouteId.GetHashCode();
		}
		if (ChallengeId != 0)
		{
			num ^= ChallengeId.GetHashCode();
		}
		num ^= ((object)RoleEquipMap).GetHashCode();
		if (MaxScore != 0)
		{
			num ^= MaxScore.GetHashCode();
		}
		if (CurScore != 0)
		{
			num ^= CurScore.GetHashCode();
		}
		num ^= ((object)likeRecord_).GetHashCode();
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
		if (MaxScore != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(MaxScore);
		}
		if (GainBox != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(GainBox);
		}
		if (MaxFloor != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(MaxFloor);
		}
		if (RoomId != 0)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt32(RoomId);
		}
		if (CurScore != 0)
		{
			output.WriteRawTag((byte)48);
			output.WriteInt32(CurScore);
		}
		if (ChallengeId != 0)
		{
			output.WriteRawTag((byte)56);
			output.WriteInt32(ChallengeId);
		}
		if (CurFloor != 0)
		{
			output.WriteRawTag((byte)64);
			output.WriteInt32(CurFloor);
		}
		likeRecord_.WriteTo(ref output, _repeated_likeRecord_codec);
		roleEquipMap_.WriteTo(ref output, _map_roleEquipMap_codec);
		if (RouteId != 0)
		{
			output.WriteRawTag((byte)104);
			output.WriteInt32(RouteId);
		}
		if (MaxBox != 0)
		{
			output.WriteRawTag((byte)120);
			output.WriteInt32(MaxBox);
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
		if (CurFloor != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CurFloor);
		}
		if (MaxFloor != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MaxFloor);
		}
		if (MaxBox != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MaxBox);
		}
		if (GainBox != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GainBox);
		}
		if (RoomId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RoomId);
		}
		if (RouteId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RouteId);
		}
		if (ChallengeId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ChallengeId);
		}
		num += roleEquipMap_.CalculateSize(_map_roleEquipMap_codec);
		if (MaxScore != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MaxScore);
		}
		if (CurScore != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CurScore);
		}
		num += likeRecord_.CalculateSize(_repeated_likeRecord_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(AbyssChallengeRoomInfoNotify other)
	{
		if (other != null)
		{
			if (other.CurFloor != 0)
			{
				CurFloor = other.CurFloor;
			}
			if (other.MaxFloor != 0)
			{
				MaxFloor = other.MaxFloor;
			}
			if (other.MaxBox != 0)
			{
				MaxBox = other.MaxBox;
			}
			if (other.GainBox != 0)
			{
				GainBox = other.GainBox;
			}
			if (other.RoomId != 0)
			{
				RoomId = other.RoomId;
			}
			if (other.RouteId != 0)
			{
				RouteId = other.RouteId;
			}
			if (other.ChallengeId != 0)
			{
				ChallengeId = other.ChallengeId;
			}
			roleEquipMap_.MergeFrom((IDictionary<int, int>)other.roleEquipMap_);
			if (other.MaxScore != 0)
			{
				MaxScore = other.MaxScore;
			}
			if (other.CurScore != 0)
			{
				CurScore = other.CurScore;
			}
			likeRecord_.Add((IEnumerable<AbyssLikeRecord>)other.likeRecord_);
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
			case 16u:
				MaxScore = input.ReadInt32();
				break;
			case 24u:
				GainBox = input.ReadInt32();
				break;
			case 32u:
				MaxFloor = input.ReadInt32();
				break;
			case 40u:
				RoomId = input.ReadInt32();
				break;
			case 48u:
				CurScore = input.ReadInt32();
				break;
			case 56u:
				ChallengeId = input.ReadInt32();
				break;
			case 64u:
				CurFloor = input.ReadInt32();
				break;
			case 74u:
				likeRecord_.AddEntriesFrom(ref input, _repeated_likeRecord_codec);
				break;
			case 90u:
				roleEquipMap_.AddEntriesFrom(ref input, _map_roleEquipMap_codec);
				break;
			case 104u:
				RouteId = input.ReadInt32();
				break;
			case 120u:
				MaxBox = input.ReadInt32();
				break;
			}
		}
	}
}
