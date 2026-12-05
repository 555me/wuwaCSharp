using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.ApplyJoinWorldNotify)]
public sealed class ApplyJoinWorldNotify : IMessage<ApplyJoinWorldNotify>, IMessage, IEquatable<ApplyJoinWorldNotify>, IDeepCloneable<ApplyJoinWorldNotify>, IBufferMessage
{
	private static readonly MessageParser<ApplyJoinWorldNotify> _parser = new MessageParser<ApplyJoinWorldNotify>((Func<ApplyJoinWorldNotify>)(() => new ApplyJoinWorldNotify()));

	private UnknownFieldSet _unknownFields;

	public const int PlayerIdFieldNumber = 4;

	private int playerId_;

	public const int RefuseTimestampFieldNumber = 14;

	private long refuseTimestamp_;

	public const int PlayerNameFieldNumber = 8;

	private string playerName_ = "";

	public const int HeadIdFieldNumber = 2;

	private int headId_;

	public const int LevelFieldNumber = 5;

	private int level_;

	public const int PsnUserIdFieldNumber = 9;

	private string psnUserId_ = "";

	public const int PsnOnlineIdFieldNumber = 7;

	private string psnOnlineId_ = "";

	public const int PsnAccountIdFieldNumber = 6;

	private string psnAccountId_ = "";

	public const int XboxUserIdFieldNumber = 15;

	private string xboxUserId_ = "";

	public const int XboxOnlineIdFieldNumber = 1;

	private string xboxOnlineId_ = "";

	public const int XboxAccountIdFieldNumber = 10;

	private string xboxAccountId_ = "";

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<ApplyJoinWorldNotify> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int PlayerId
	{
		get
		{
			return playerId_;
		}
		set
		{
			playerId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long RefuseTimestamp
	{
		get
		{
			return refuseTimestamp_;
		}
		set
		{
			refuseTimestamp_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string PlayerName
	{
		get
		{
			return playerName_;
		}
		set
		{
			playerName_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int HeadId
	{
		get
		{
			return headId_;
		}
		set
		{
			headId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Level
	{
		get
		{
			return level_;
		}
		set
		{
			level_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string PsnUserId
	{
		get
		{
			return psnUserId_;
		}
		set
		{
			psnUserId_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string PsnOnlineId
	{
		get
		{
			return psnOnlineId_;
		}
		set
		{
			psnOnlineId_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string PsnAccountId
	{
		get
		{
			return psnAccountId_;
		}
		set
		{
			psnAccountId_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string XboxUserId
	{
		get
		{
			return xboxUserId_;
		}
		set
		{
			xboxUserId_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string XboxOnlineId
	{
		get
		{
			return xboxOnlineId_;
		}
		set
		{
			xboxOnlineId_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string XboxAccountId
	{
		get
		{
			return xboxAccountId_;
		}
		set
		{
			xboxAccountId_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	public static ApplyJoinWorldNotify Create()
	{
		return new ApplyJoinWorldNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ApplyJoinWorldNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ApplyJoinWorldNotify(ApplyJoinWorldNotify other)
		: this()
	{
		playerId_ = other.playerId_;
		refuseTimestamp_ = other.refuseTimestamp_;
		playerName_ = other.playerName_;
		headId_ = other.headId_;
		level_ = other.level_;
		psnUserId_ = other.psnUserId_;
		psnOnlineId_ = other.psnOnlineId_;
		psnAccountId_ = other.psnAccountId_;
		xboxUserId_ = other.xboxUserId_;
		xboxOnlineId_ = other.xboxOnlineId_;
		xboxAccountId_ = other.xboxAccountId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ApplyJoinWorldNotify Clone()
	{
		return new ApplyJoinWorldNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as ApplyJoinWorldNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(ApplyJoinWorldNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (PlayerId != other.PlayerId)
		{
			return false;
		}
		if (RefuseTimestamp != other.RefuseTimestamp)
		{
			return false;
		}
		if (PlayerName != other.PlayerName)
		{
			return false;
		}
		if (HeadId != other.HeadId)
		{
			return false;
		}
		if (Level != other.Level)
		{
			return false;
		}
		if (PsnUserId != other.PsnUserId)
		{
			return false;
		}
		if (PsnOnlineId != other.PsnOnlineId)
		{
			return false;
		}
		if (PsnAccountId != other.PsnAccountId)
		{
			return false;
		}
		if (XboxUserId != other.XboxUserId)
		{
			return false;
		}
		if (XboxOnlineId != other.XboxOnlineId)
		{
			return false;
		}
		if (XboxAccountId != other.XboxAccountId)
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
		if (PlayerId != 0)
		{
			num ^= PlayerId.GetHashCode();
		}
		if (RefuseTimestamp != 0L)
		{
			num ^= RefuseTimestamp.GetHashCode();
		}
		if (PlayerName.Length != 0)
		{
			num ^= PlayerName.GetHashCode();
		}
		if (HeadId != 0)
		{
			num ^= HeadId.GetHashCode();
		}
		if (Level != 0)
		{
			num ^= Level.GetHashCode();
		}
		if (PsnUserId.Length != 0)
		{
			num ^= PsnUserId.GetHashCode();
		}
		if (PsnOnlineId.Length != 0)
		{
			num ^= PsnOnlineId.GetHashCode();
		}
		if (PsnAccountId.Length != 0)
		{
			num ^= PsnAccountId.GetHashCode();
		}
		if (XboxUserId.Length != 0)
		{
			num ^= XboxUserId.GetHashCode();
		}
		if (XboxOnlineId.Length != 0)
		{
			num ^= XboxOnlineId.GetHashCode();
		}
		if (XboxAccountId.Length != 0)
		{
			num ^= XboxAccountId.GetHashCode();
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
		if (XboxOnlineId.Length != 0)
		{
			output.WriteRawTag((byte)10);
			output.WriteString(XboxOnlineId);
		}
		if (HeadId != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(HeadId);
		}
		if (PlayerId != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(PlayerId);
		}
		if (Level != 0)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt32(Level);
		}
		if (PsnAccountId.Length != 0)
		{
			output.WriteRawTag((byte)50);
			output.WriteString(PsnAccountId);
		}
		if (PsnOnlineId.Length != 0)
		{
			output.WriteRawTag((byte)58);
			output.WriteString(PsnOnlineId);
		}
		if (PlayerName.Length != 0)
		{
			output.WriteRawTag((byte)66);
			output.WriteString(PlayerName);
		}
		if (PsnUserId.Length != 0)
		{
			output.WriteRawTag((byte)74);
			output.WriteString(PsnUserId);
		}
		if (XboxAccountId.Length != 0)
		{
			output.WriteRawTag((byte)82);
			output.WriteString(XboxAccountId);
		}
		if (RefuseTimestamp != 0L)
		{
			output.WriteRawTag((byte)112);
			output.WriteInt64(RefuseTimestamp);
		}
		if (XboxUserId.Length != 0)
		{
			output.WriteRawTag((byte)122);
			output.WriteString(XboxUserId);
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
		if (PlayerId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PlayerId);
		}
		if (RefuseTimestamp != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(RefuseTimestamp);
		}
		if (PlayerName.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(PlayerName);
		}
		if (HeadId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(HeadId);
		}
		if (Level != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Level);
		}
		if (PsnUserId.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(PsnUserId);
		}
		if (PsnOnlineId.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(PsnOnlineId);
		}
		if (PsnAccountId.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(PsnAccountId);
		}
		if (XboxUserId.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(XboxUserId);
		}
		if (XboxOnlineId.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(XboxOnlineId);
		}
		if (XboxAccountId.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(XboxAccountId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(ApplyJoinWorldNotify other)
	{
		if (other != null)
		{
			if (other.PlayerId != 0)
			{
				PlayerId = other.PlayerId;
			}
			if (other.RefuseTimestamp != 0L)
			{
				RefuseTimestamp = other.RefuseTimestamp;
			}
			if (other.PlayerName.Length != 0)
			{
				PlayerName = other.PlayerName;
			}
			if (other.HeadId != 0)
			{
				HeadId = other.HeadId;
			}
			if (other.Level != 0)
			{
				Level = other.Level;
			}
			if (other.PsnUserId.Length != 0)
			{
				PsnUserId = other.PsnUserId;
			}
			if (other.PsnOnlineId.Length != 0)
			{
				PsnOnlineId = other.PsnOnlineId;
			}
			if (other.PsnAccountId.Length != 0)
			{
				PsnAccountId = other.PsnAccountId;
			}
			if (other.XboxUserId.Length != 0)
			{
				XboxUserId = other.XboxUserId;
			}
			if (other.XboxOnlineId.Length != 0)
			{
				XboxOnlineId = other.XboxOnlineId;
			}
			if (other.XboxAccountId.Length != 0)
			{
				XboxAccountId = other.XboxAccountId;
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
			case 10u:
				XboxOnlineId = input.ReadString();
				break;
			case 16u:
				HeadId = input.ReadInt32();
				break;
			case 32u:
				PlayerId = input.ReadInt32();
				break;
			case 40u:
				Level = input.ReadInt32();
				break;
			case 50u:
				PsnAccountId = input.ReadString();
				break;
			case 58u:
				PsnOnlineId = input.ReadString();
				break;
			case 66u:
				PlayerName = input.ReadString();
				break;
			case 74u:
				PsnUserId = input.ReadString();
				break;
			case 82u:
				XboxAccountId = input.ReadString();
				break;
			case 112u:
				RefuseTimestamp = input.ReadInt64();
				break;
			case 122u:
				XboxUserId = input.ReadString();
				break;
			}
		}
	}
}
