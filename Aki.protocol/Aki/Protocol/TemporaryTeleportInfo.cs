using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class TemporaryTeleportInfo : IMessage<TemporaryTeleportInfo>, IMessage, IEquatable<TemporaryTeleportInfo>, IDeepCloneable<TemporaryTeleportInfo>, IBufferMessage
{
	private static readonly MessageParser<TemporaryTeleportInfo> _parser = new MessageParser<TemporaryTeleportInfo>((Func<TemporaryTeleportInfo>)(() => new TemporaryTeleportInfo()));

	private UnknownFieldSet _unknownFields;

	public const int MarkIdFieldNumber = 1;

	private int markId_;

	public const int TemporaryTeleportIdFieldNumber = 2;

	private long temporaryTeleportId_;

	public const int MapIdFieldNumber = 3;

	private int mapId_;

	public const int InstIdFieldNumber = 4;

	private int instId_;

	public const int PosFieldNumber = 5;

	private Vector pos_;

	public const int RotFieldNumber = 6;

	private Rotator rot_;

	public const int PlayerTeleportPosFieldNumber = 7;

	private Vector playerTeleportPos_;

	public const int AreaFieldNumber = 8;

	private int area_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<TemporaryTeleportInfo> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int MarkId
	{
		get
		{
			return markId_;
		}
		set
		{
			markId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long TemporaryTeleportId
	{
		get
		{
			return temporaryTeleportId_;
		}
		set
		{
			temporaryTeleportId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int MapId
	{
		get
		{
			return mapId_;
		}
		set
		{
			mapId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int InstId
	{
		get
		{
			return instId_;
		}
		set
		{
			instId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Vector Pos
	{
		get
		{
			return pos_;
		}
		set
		{
			pos_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Rotator Rot
	{
		get
		{
			return rot_;
		}
		set
		{
			rot_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Vector PlayerTeleportPos
	{
		get
		{
			return playerTeleportPos_;
		}
		set
		{
			playerTeleportPos_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Area
	{
		get
		{
			return area_;
		}
		set
		{
			area_ = value;
		}
	}

	public static TemporaryTeleportInfo Create()
	{
		return new TemporaryTeleportInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TemporaryTeleportInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TemporaryTeleportInfo(TemporaryTeleportInfo other)
		: this()
	{
		markId_ = other.markId_;
		temporaryTeleportId_ = other.temporaryTeleportId_;
		mapId_ = other.mapId_;
		instId_ = other.instId_;
		pos_ = ((other.pos_ != null) ? other.pos_.Clone() : null);
		rot_ = ((other.rot_ != null) ? other.rot_.Clone() : null);
		playerTeleportPos_ = ((other.playerTeleportPos_ != null) ? other.playerTeleportPos_.Clone() : null);
		area_ = other.area_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TemporaryTeleportInfo Clone()
	{
		return new TemporaryTeleportInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as TemporaryTeleportInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(TemporaryTeleportInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (MarkId != other.MarkId)
		{
			return false;
		}
		if (TemporaryTeleportId != other.TemporaryTeleportId)
		{
			return false;
		}
		if (MapId != other.MapId)
		{
			return false;
		}
		if (InstId != other.InstId)
		{
			return false;
		}
		if (!object.Equals(Pos, other.Pos))
		{
			return false;
		}
		if (!object.Equals(Rot, other.Rot))
		{
			return false;
		}
		if (!object.Equals(PlayerTeleportPos, other.PlayerTeleportPos))
		{
			return false;
		}
		if (Area != other.Area)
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
		if (MarkId != 0)
		{
			num ^= MarkId.GetHashCode();
		}
		if (TemporaryTeleportId != 0L)
		{
			num ^= TemporaryTeleportId.GetHashCode();
		}
		if (MapId != 0)
		{
			num ^= MapId.GetHashCode();
		}
		if (InstId != 0)
		{
			num ^= InstId.GetHashCode();
		}
		if (pos_ != null)
		{
			num ^= Pos.GetHashCode();
		}
		if (rot_ != null)
		{
			num ^= Rot.GetHashCode();
		}
		if (playerTeleportPos_ != null)
		{
			num ^= PlayerTeleportPos.GetHashCode();
		}
		if (Area != 0)
		{
			num ^= Area.GetHashCode();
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
		if (MarkId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(MarkId);
		}
		if (TemporaryTeleportId != 0L)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt64(TemporaryTeleportId);
		}
		if (MapId != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(MapId);
		}
		if (InstId != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(InstId);
		}
		if (pos_ != null)
		{
			output.WriteRawTag((byte)42);
			output.WriteMessage((IMessage)(object)Pos);
		}
		if (rot_ != null)
		{
			output.WriteRawTag((byte)50);
			output.WriteMessage((IMessage)(object)Rot);
		}
		if (playerTeleportPos_ != null)
		{
			output.WriteRawTag((byte)58);
			output.WriteMessage((IMessage)(object)PlayerTeleportPos);
		}
		if (Area != 0)
		{
			output.WriteRawTag((byte)64);
			output.WriteInt32(Area);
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
		if (MarkId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MarkId);
		}
		if (TemporaryTeleportId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(TemporaryTeleportId);
		}
		if (MapId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MapId);
		}
		if (InstId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(InstId);
		}
		if (pos_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Pos);
		}
		if (rot_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Rot);
		}
		if (playerTeleportPos_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)PlayerTeleportPos);
		}
		if (Area != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Area);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(TemporaryTeleportInfo other)
	{
		if (other == null)
		{
			return;
		}
		if (other.MarkId != 0)
		{
			MarkId = other.MarkId;
		}
		if (other.TemporaryTeleportId != 0L)
		{
			TemporaryTeleportId = other.TemporaryTeleportId;
		}
		if (other.MapId != 0)
		{
			MapId = other.MapId;
		}
		if (other.InstId != 0)
		{
			InstId = other.InstId;
		}
		if (other.pos_ != null)
		{
			if (pos_ == null)
			{
				Pos = new Vector();
			}
			Pos.MergeFrom(other.Pos);
		}
		if (other.rot_ != null)
		{
			if (rot_ == null)
			{
				Rot = new Rotator();
			}
			Rot.MergeFrom(other.Rot);
		}
		if (other.playerTeleportPos_ != null)
		{
			if (playerTeleportPos_ == null)
			{
				PlayerTeleportPos = new Vector();
			}
			PlayerTeleportPos.MergeFrom(other.PlayerTeleportPos);
		}
		if (other.Area != 0)
		{
			Area = other.Area;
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
				MarkId = input.ReadInt32();
				break;
			case 16u:
				TemporaryTeleportId = input.ReadInt64();
				break;
			case 24u:
				MapId = input.ReadInt32();
				break;
			case 32u:
				InstId = input.ReadInt32();
				break;
			case 42u:
				if (pos_ == null)
				{
					Pos = new Vector();
				}
				input.ReadMessage((IMessage)(object)Pos);
				break;
			case 50u:
				if (rot_ == null)
				{
					Rot = new Rotator();
				}
				input.ReadMessage((IMessage)(object)Rot);
				break;
			case 58u:
				if (playerTeleportPos_ == null)
				{
					PlayerTeleportPos = new Vector();
				}
				input.ReadMessage((IMessage)(object)PlayerTeleportPos);
				break;
			case 64u:
				Area = input.ReadInt32();
				break;
			}
		}
	}
}
