using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.RogueWeeklyRoomInfoNotify)]
public sealed class RogueWeeklyRoomInfoNotify : IMessage<RogueWeeklyRoomInfoNotify>, IMessage, IEquatable<RogueWeeklyRoomInfoNotify>, IDeepCloneable<RogueWeeklyRoomInfoNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int CurLayerFieldNumber = 8;

	private int curLayer_;

	public const int MaxLayerFieldNumber = 6;

	private int maxLayer_;

	public const int RoguelikeRoomTypeIdFieldNumber = 10;

	private int roguelikeRoomTypeId_;

	public const int SkyBoxIdFieldNumber = 4;

	private int skyBoxId_;

	public const int RoguelikeRoomIdFieldNumber = 2;

	private int roguelikeRoomId_;

	public const int ScoreFieldNumber = 11;

	private int score_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CurLayer
	{
		get
		{
			return curLayer_;
		}
		set
		{
			curLayer_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int MaxLayer
	{
		get
		{
			return maxLayer_;
		}
		set
		{
			maxLayer_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int RoguelikeRoomTypeId
	{
		get
		{
			return roguelikeRoomTypeId_;
		}
		set
		{
			roguelikeRoomTypeId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int SkyBoxId
	{
		get
		{
			return skyBoxId_;
		}
		set
		{
			skyBoxId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int RoguelikeRoomId
	{
		get
		{
			return roguelikeRoomId_;
		}
		set
		{
			roguelikeRoomId_ = value;
		}
	}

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

	public static RogueWeeklyRoomInfoNotify Create()
	{
		return new RogueWeeklyRoomInfoNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueWeeklyRoomInfoNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueWeeklyRoomInfoNotify(RogueWeeklyRoomInfoNotify other)
		: this()
	{
		curLayer_ = other.curLayer_;
		maxLayer_ = other.maxLayer_;
		roguelikeRoomTypeId_ = other.roguelikeRoomTypeId_;
		skyBoxId_ = other.skyBoxId_;
		roguelikeRoomId_ = other.roguelikeRoomId_;
		score_ = other.score_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueWeeklyRoomInfoNotify Clone()
	{
		return new RogueWeeklyRoomInfoNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RogueWeeklyRoomInfoNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RogueWeeklyRoomInfoNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (CurLayer != other.CurLayer)
		{
			return false;
		}
		if (MaxLayer != other.MaxLayer)
		{
			return false;
		}
		if (RoguelikeRoomTypeId != other.RoguelikeRoomTypeId)
		{
			return false;
		}
		if (SkyBoxId != other.SkyBoxId)
		{
			return false;
		}
		if (RoguelikeRoomId != other.RoguelikeRoomId)
		{
			return false;
		}
		if (Score != other.Score)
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
		if (CurLayer != 0)
		{
			num ^= CurLayer.GetHashCode();
		}
		if (MaxLayer != 0)
		{
			num ^= MaxLayer.GetHashCode();
		}
		if (RoguelikeRoomTypeId != 0)
		{
			num ^= RoguelikeRoomTypeId.GetHashCode();
		}
		if (SkyBoxId != 0)
		{
			num ^= SkyBoxId.GetHashCode();
		}
		if (RoguelikeRoomId != 0)
		{
			num ^= RoguelikeRoomId.GetHashCode();
		}
		if (Score != 0)
		{
			num ^= Score.GetHashCode();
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
		if (RoguelikeRoomId != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(RoguelikeRoomId);
		}
		if (SkyBoxId != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(SkyBoxId);
		}
		if (MaxLayer != 0)
		{
			output.WriteRawTag((byte)48);
			output.WriteInt32(MaxLayer);
		}
		if (CurLayer != 0)
		{
			output.WriteRawTag((byte)64);
			output.WriteInt32(CurLayer);
		}
		if (RoguelikeRoomTypeId != 0)
		{
			output.WriteRawTag((byte)80);
			output.WriteInt32(RoguelikeRoomTypeId);
		}
		if (Score != 0)
		{
			output.WriteRawTag((byte)88);
			output.WriteInt32(Score);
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
		if (CurLayer != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CurLayer);
		}
		if (MaxLayer != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MaxLayer);
		}
		if (RoguelikeRoomTypeId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RoguelikeRoomTypeId);
		}
		if (SkyBoxId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SkyBoxId);
		}
		if (RoguelikeRoomId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RoguelikeRoomId);
		}
		if (Score != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Score);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RogueWeeklyRoomInfoNotify other)
	{
		if (other != null)
		{
			if (other.CurLayer != 0)
			{
				CurLayer = other.CurLayer;
			}
			if (other.MaxLayer != 0)
			{
				MaxLayer = other.MaxLayer;
			}
			if (other.RoguelikeRoomTypeId != 0)
			{
				RoguelikeRoomTypeId = other.RoguelikeRoomTypeId;
			}
			if (other.SkyBoxId != 0)
			{
				SkyBoxId = other.SkyBoxId;
			}
			if (other.RoguelikeRoomId != 0)
			{
				RoguelikeRoomId = other.RoguelikeRoomId;
			}
			if (other.Score != 0)
			{
				Score = other.Score;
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
			case 16u:
				RoguelikeRoomId = input.ReadInt32();
				break;
			case 32u:
				SkyBoxId = input.ReadInt32();
				break;
			case 48u:
				MaxLayer = input.ReadInt32();
				break;
			case 64u:
				CurLayer = input.ReadInt32();
				break;
			case 80u:
				RoguelikeRoomTypeId = input.ReadInt32();
				break;
			case 88u:
				Score = input.ReadInt32();
				break;
			}
		}
	}
}
